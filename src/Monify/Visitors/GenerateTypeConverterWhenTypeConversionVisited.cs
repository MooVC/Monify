namespace Monify.Visitors
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.GuardClauses;
    using Monify.Model;
    using Monify.Syntax;
    using MooVC.Syntax;
    using MooVC.Syntax.CSharp;

    using static Monify.Visitors.GenerateTypeConverterWhenTypeConversionVisited_Resources;
    using Attribute = MooVC.Syntax.CSharp.Attribute;
    using Type = System.Type;

    /// <summary>
    /// Generates a component model converter for supported scalar values.
    /// </summary>
    internal sealed class GenerateTypeConverterWhenTypeConversionVisited
        : ISubjectVisitor<Subject.Graph.TypeConversion, Source>
    {
        /// <inheritdoc/>
        public IEnumerable<Source> Observe(Subject.Graph.TypeConversion instance)
        {
            _ = instance.MustNotBeNull(message: ObserveInstanceRequired);

            return Generate(instance);
        }

        private static IEnumerable<Source> Generate(Subject.Graph.TypeConversion instance)
        {
            Subject subject = instance._Root;
            TypeConversion conversion = instance._Value;

            if (conversion.HasTypeConverter || !conversion.SupportsTypeConversion)
            {
                yield break;
            }

            string converter = subject.GetSelfType() + "." + conversion.TypeConverterName;

            if (!string.IsNullOrEmpty(conversion.TypeConverterAdapterName))
            {
                converter = subject.IsGlobal
                    ? "global::" + conversion.TypeConverterAdapterName
                    : "global::" + subject.Namespace + "." + conversion.TypeConverterAdapterName;

                yield return new Source(CreateAdapter(conversion), "TypeConverterAdapter", isNested: false);
            }

            Attribute attribute = Attribute.Unspecified
                .Named((Name: "TypeConverterAttribute", Qualifier: "System.ComponentModel"))
                .WithArguments((Name: string.Empty, Value: $"typeof({converter})"));

            yield return subject.ToSource("TypeConverter", CreateConverter(subject, conversion), attribute);
        }

        private static Snippet CreateAdapter(TypeConversion conversion)
        {
            Symbol converter = (Name: "TypeConverter", Qualifier: "System.ComponentModel");

            Class adapter = Class.Undefined
                .Named(conversion.TypeConverterAdapterName)
                .WithScope(Scopes.Internal)
                .WithExtensibility(Modifiers.Sealed)
                .IsPartial(false)
                .DerivesFrom(converter)
                .WithFields(field => field
                    .Named("_converter")
                    .OfType(converter))
                .WithConstructors(constructor => constructor
                    .WithParameters(parameter => parameter
                        .Named("Type")
                        .OfType(TypeReferences.FromRoslyn("global::System.Type")))
                    .WithBody(string.Format(AdapterConstructorBody, conversion.TypeConverterName)));

            return WithConversionMethods(
                adapter,
                AdapterCanConvertFromBody,
                AdapterCanConvertToBody,
                AdapterConvertFromBody,
                AdapterConvertToBody)
                .ToSnippet(Configuration.Options);
        }

        private static Snippet CreateConverter(Subject subject, TypeConversion conversion)
        {
            Symbol converter = (Name: "TypeConverter", Qualifier: "System.ComponentModel");

            Class implementation = Class.Undefined
                .Named(conversion.TypeConverterName)
                .WithScope(Scopes.Public)
                .WithExtensibility(Modifiers.Sealed)
                .IsPartial(false)
                .DerivesFrom(converter);

            if (string.IsNullOrEmpty(conversion.TemporalType) && !IsStringScalar(conversion))
            {
                implementation = implementation.WithFields(value => value
                    .Named("_valueConverter")
                    .OfType(converter)
                    .IsStatic(true)
                    .WithDefault(Snippet.From(string.Format(ValueConverterSource, conversion.ScalarType))));
            }

            return WithConversionMethods(
                implementation,
                CreateCapabilityBody(conversion, "sourceType"),
                CreateCapabilityBody(conversion, "destinationType"),
                CreateConvertFromBody(subject, conversion),
                CreateConvertToBody(subject, conversion))
                .ToSnippet(Configuration.Options);
        }

        private static string CreateCapabilityBody(TypeConversion conversion, string parameter)
        {
            IEnumerable<string> types = new[] { "string" }
                .Concat(conversion.ValueTypes)
                .Distinct();

            IEnumerable<string> capabilities = types.Select(type => string.Format(CapabilityConditionSource, parameter, type));

            if (conversion.IsNullableScalar && parameter == "sourceType")
            {
                capabilities = capabilities.Concat(new[]
                {
                    string.Format(NullableScalarCapabilityConditionSource, parameter, conversion.ScalarType),
                });
            }

            string conditions = string.Join("\r\n    || ", capabilities);

            return string.Format(ReturnSource, conditions);
        }

        private static string CreateConvertFromBody(Subject subject, TypeConversion conversion)
        {
            string self = subject.GetSelfType();

            var branches = new List<string>
            {
                string.Format(
                    ConvertFromNullBody,
                    conversion.ValueTypes[0],
                    WrapValue("value", self, conversion, 0)),
            };

            for (int position = 0; position < conversion.ValueTypes.Length; ++position)
            {
                branches.Add(string.Format(
                    ConvertFromValueBody,
                    conversion.ValueTypes[position],
                    WrapValue("value", self, conversion, position)));
            }

            if (!IsStringScalar(conversion))
            {
                string body = string.IsNullOrEmpty(conversion.TemporalType)
                    ? string.Format(ReturnSource, WrapValue(ScalarParseSource, self, conversion, conversion.ValueTypes.Length - 1))
                    : CreateTemporalParseBody(self, conversion);

                branches.Add(string.Format(ConvertFromStringBody, Indent(body)));
            }

            branches.Add(ThrowConvertFromSource);

            return string.Join("\r\n\r\n", branches);
        }

        private static string CreateConvertToBody(Subject subject, TypeConversion conversion)
        {
            var branches = new List<string>();

            for (int position = 0; position < conversion.ValueTypes.Length; ++position)
            {
                string type = conversion.ValueTypes[position];

                if (!IsStringType(type))
                {
                    branches.Add(string.Format(ConvertToValueBody, type, UnwrapValue("subject", conversion, position)));
                }
            }

            string textBody = CreateFormatBody(conversion);
            string values = branches.Count == 0
                ? string.Empty
                : Indent(string.Join("\r\n\r\n", branches)) + "\r\n\r\n";

            return string.Format(ConvertToBody, subject.GetSelfType(), values, Indent(Indent(textBody)));
        }

        private static string CreateFormatBody(TypeConversion conversion)
        {
            string scalar = UnwrapValue("subject", conversion, conversion.ValueTypes.Length - 1);

            if (IsStringScalar(conversion))
            {
                return string.Format(StringFormatBody, scalar);
            }

            if (string.IsNullOrEmpty(conversion.TemporalType))
            {
                return string.Format(ScalarFormatBody, conversion.ScalarType, scalar);
            }

            string receiver = conversion.IsNullableScalar ? "scalar.Value" : "scalar";
            string format = conversion.TemporalType == "TimeSpan" ? "c" : "O";
            string expression = string.Format(TemporalFormatSource, receiver, format);

            var statements = new List<string>
            {
                string.Format(ScalarDeclarationSource, conversion.ScalarType, scalar),
            };

            if (conversion.IsNullableScalar)
            {
                statements.Add(NullableFormatBody);
            }

            statements.Add(string.Format(ReturnSource, expression));
            return string.Join("\r\n\r\n", statements);
        }

        private static string CreateTemporalParseBody(string self, TypeConversion conversion)
        {
            var statements = new List<string> { TextDeclarationSource };

            if (conversion.IsNullableScalar)
            {
                string empty = WrapValue(
                    string.Format(ScalarDefaultSource, conversion.ScalarType),
                    self,
                    conversion,
                    conversion.ValueTypes.Length - 1);

                statements.Add(string.Format(NullableParseBody, empty));
            }

            string styles = conversion.TemporalType == "DateTime" ? DateTimeParseStylesSource : string.Empty;
            string expression = string.Format(TemporalParseSource, conversion.TemporalType, styles);
            string wrapped = WrapValue(expression, self, conversion, conversion.ValueTypes.Length - 1);
            statements.Add(string.Format(ReturnSource, wrapped));

            return string.Join("\r\n\r\n", statements);
        }

        private static string Indent(string source)
        {
            return string.Join(
                "\r\n",
                source
                    .Replace("\r\n", "\n")
                    .Split('\n')
                    .Select(line => line.Length == 0 ? line : "    " + line));
        }

        private static bool IsStringScalar(TypeConversion conversion)
        {
            return IsStringType(conversion.ScalarType);
        }

        private static bool IsStringType(string type)
        {
            return type == "string" || type == "System.String" || type == "global::System.String";
        }

        private static string UnwrapValue(string expression, TypeConversion conversion, int position)
        {
            for (int current = 0; current <= position; ++current)
            {
                expression = string.Format(CastSource, conversion.ValueTypes[current], expression);
            }

            return expression;
        }

        private static string WrapValue(string expression, string self, TypeConversion conversion, int position)
        {
            for (int current = position; current >= 0; --current)
            {
                expression = string.Format(CastSource, conversion.ValueTypes[current], expression);
            }

            return string.Format(CastSource, self, expression);
        }

        private static Class WithConversionMethods(
            Class converter,
            string canConvertFrom,
            string canConvertTo,
            string convertFrom,
            string convertTo)
        {
            Symbol context = (Name: "ITypeDescriptorContext", Qualifier: "System.ComponentModel");
            Symbol culture = (Name: "CultureInfo", Qualifier: "System.Globalization");

            return converter
                .WithMethods(method => method
                    .Named("CanConvertFrom")
                    .WithExtensibility(Modifiers.Override)
                    .Returns(Result.Void.OfType(typeof(bool)))
                    .Accepts(parameter => parameter
                        .Named("Context")
                        .OfType(context))
                    .Accepts(parameter => parameter
                        .Named("SourceType")
                        .OfType(typeof(Type)))
                    .WithBody(canConvertFrom))
                .WithMethods(method => method
                    .Named("CanConvertTo")
                    .WithExtensibility(Modifiers.Override)
                    .Returns(Result.Void.OfType(typeof(bool)))
                    .Accepts(parameter => parameter
                        .Named("Context")
                        .OfType(context))
                    .Accepts(parameter => parameter
                        .Named("DestinationType")
                        .OfType(typeof(Type)))
                    .WithBody(canConvertTo))
                .WithMethods(method => method
                    .Named("ConvertFrom")
                    .WithExtensibility(Modifiers.Override)
                    .Returns(Result.Void.OfType(typeof(object)))
                    .Accepts(parameter => parameter
                        .Named("Context")
                        .OfType(context))
                    .Accepts(parameter => parameter
                        .Named("Culture")
                        .OfType(culture))
                    .Accepts(parameter => parameter
                        .Named("Value")
                        .OfType(typeof(object)))
                    .WithBody(convertFrom))
                .WithMethods(method => method
                    .Named("ConvertTo")
                    .WithExtensibility(Modifiers.Override)
                    .Returns(Result.Void.OfType(typeof(object)))
                    .Accepts(parameter => parameter
                        .Named("Context")
                        .OfType(context))
                    .Accepts(parameter => parameter
                        .Named("Culture")
                        .OfType(culture))
                    .Accepts(parameter => parameter
                        .Named("Value")
                        .OfType(typeof(object)))
                    .Accepts(parameter => parameter
                        .Named("DestinationType")
                        .OfType(typeof(Type)))
                    .WithBody(convertTo));
        }
    }
}