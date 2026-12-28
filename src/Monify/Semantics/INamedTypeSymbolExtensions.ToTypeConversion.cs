namespace Monify.Semantics
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;
    using Light.GuardClauses;
    using Microsoft.CodeAnalysis;
    using Monify.Model;

    using static Monify.Semantics.INamedTypeSymbolExtensions_Resources;

    internal static partial class INamedTypeSymbolExtensions
    {
        private const string TypeConverterAttributeMetadataName = "System.ComponentModel.TypeConverterAttribute";

        /// <summary>
        /// Maps component model conversion metadata from the subject and its encapsulated value.
        /// </summary>
        /// <param name="subject">The subject whose conversion metadata is identified.</param>
        /// <param name="compilation">The compilation used to find component model types.</param>
        /// <param name="value">The type encapsulated by the subject.</param>
        /// <param name="generateTypeConverter">Whether component model converter generation is enabled.</param>
        /// <returns>The component model conversion metadata associated with the subject.</returns>
        public static TypeConversion ToTypeConversion(
            this INamedTypeSymbol subject,
            Compilation compilation,
            ITypeSymbol value,
            bool generateTypeConverter = false)
        {
            _ = subject.MustNotBeNull(message: ToTypeConversionSubjectRequired);
            _ = compilation.MustNotBeNull(message: ToTypeConversionCompilationRequired);
            _ = value.MustNotBeNull(message: ToTypeConversionValueRequired);

            ImmutableArray<ITypeSymbol> values = generateTypeConverter
                ? GetTypeConversionValues(subject, value, compilation)
                : ImmutableArray<ITypeSymbol>.Empty;

            bool supportsConversion = generateTypeConverter
                && !subject.IsRefLikeType
                && compilation.GetTypeByMetadataName(TypeConverterAttributeMetadataName) is object
                && compilation.GetTypeByMetadataName("System.ComponentModel.TypeConverter") is object
                && compilation.GetTypeByMetadataName("System.ComponentModel.TypeDescriptor") is object
                && compilation.GetTypeByMetadataName("System.ComponentModel.ITypeDescriptorContext") is object
                && !values.IsDefaultOrEmpty;

            string converterName = GetTypeConverterName(subject);
            INamedTypeSymbol scalar = values.IsDefaultOrEmpty ? default : values[values.Length - 1] as INamedTypeSymbol;
            bool isNullableScalar = scalar?.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;
            ITypeSymbol temporal = isNullableScalar ? scalar.TypeArguments[0] : scalar;

            string[] valueTypes = values
                .Select(encapsulated => encapsulated.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))
                .ToArray();

            return new TypeConversion()
                .HasTypeConverter(HasComponentTypeConverter(subject))
                .IsNullableScalar(isNullableScalar)
                .WithScalarType(scalar?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) ?? string.Empty)
                .SupportsTypeConversion(supportsConversion)
                .WithTemporalType(GetTemporalConversionType(temporal))
                .WithTypeConverterAdapterName(supportsConversion && subject.IsGenericType ? GetTypeConverterAdapterName(subject) : string.Empty)
                .WithTypeConverterName(converterName)
                .WithValueTypes(valueTypes);
        }

        private static string GetAvailableTypeName(string name, Func<string, bool> isTaken)
        {
            var candidate = new StringBuilder(name);
            bool nameInUse = isTaken(name);

            while (nameInUse)
            {
                _ = candidate.Append('_');
                name = candidate.ToString();
                nameInUse = isTaken(name);
            }

            return name;
        }

        private static string GetTypeConverterAdapterName(INamedTypeSymbol subject)
        {
            INamespaceSymbol container = subject.ContainingNamespace;
            var names = new Stack<string>();

            for (INamedTypeSymbol current = subject; current is object; current = current.ContainingType)
            {
                names.Push(current.MetadataName);
            }

            string identity = container.IsGlobalNamespace
                ? string.Join("+", names)
                : container.ToDisplayString() + "." + string.Join("+", names);

            byte[] digest;

            using (var algorithm = SHA256.Create())
            {
                digest = algorithm.ComputeHash(Encoding.UTF8.GetBytes(identity));
            }

            string suffix = BitConverter
                .ToString(digest)
                .Replace("-", string.Empty);

            return GetAvailableTypeName(
                subject.Name + "TypeConverterAdapter_" + suffix,
                name => container
                    .GetMembers(name)
                    .Any());
        }

        private static string GetTypeConverterName(INamedTypeSymbol subject)
        {
            var typeParameters = new HashSet<string>(StringComparer.Ordinal);

            for (INamedTypeSymbol container = subject; container is object; container = container.ContainingType)
            {
                foreach (ITypeParameterSymbol parameter in container.TypeParameters)
                {
                    _ = typeParameters.Add(parameter.Name);
                }
            }

            return GetAvailableTypeName(
                "ComponentTypeConverter",
                name => subject.Name == name
                    || subject.GetMembers(name).Length > 0
                    || typeParameters.Contains(name));
        }

        private static string GetTemporalConversionType(ITypeSymbol value)
        {
            switch (value?.ToDisplayString())
            {
                case "System.DateOnly":
                    return "DateOnly";
                case "System.DateTime":
                    return "DateTime";
                case "System.DateTimeOffset":
                    return "DateTimeOffset";
                case "System.TimeOnly":
                    return "TimeOnly";
                case "System.TimeSpan":
                    return "TimeSpan";
                default:
                    return string.Empty;
            }
        }

        private static bool HasComponentTypeConverter(INamedTypeSymbol subject)
        {
            foreach (INamedTypeSymbol contract in subject.AllInterfaces)
            {
                if (contract.DeclaredAccessibility == Accessibility.Public && HasComponentTypeConverterAttribute(contract))
                {
                    return true;
                }
            }

            while (subject is object)
            {
                if (HasComponentTypeConverterAttribute(subject))
                {
                    return true;
                }

                subject = subject.BaseType;
            }

            return false;
        }

        private static bool HasComponentTypeConverterAttribute(INamedTypeSymbol subject)
        {
            foreach (INamedTypeSymbol attribute in subject
                .GetAttributes()
                .Select(candidate => candidate.AttributeClass))
            {
                INamedTypeSymbol type = attribute;

                while (type is object)
                {
                    if (type.ToDisplayString() == TypeConverterAttributeMetadataName)
                    {
                        return true;
                    }

                    type = type.BaseType;
                }
            }

            return false;
        }

        private static ImmutableArray<ITypeSymbol> GetTypeConversionValues(INamedTypeSymbol subject, ITypeSymbol value, Compilation compilation)
        {
            ImmutableArray<ITypeSymbol>.Builder values = ImmutableArray.CreateBuilder<ITypeSymbol>();

            var visited = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default)
            {
                subject,
            };

            while (value is INamedTypeSymbol named && visited.Add(value))
            {
                values.Add(value);

                if (named.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
                {
                    return GetNullableConversionValues(named, values);
                }

                if (IsSupportedConversionScalar(named))
                {
                    return values.ToImmutable();
                }

                value = GetConversionValue(named, compilation);
            }

            return ImmutableArray<ITypeSymbol>.Empty;
        }

        private static ImmutableArray<ITypeSymbol> GetNullableConversionValues(
            INamedTypeSymbol nullable,
            ImmutableArray<ITypeSymbol>.Builder values)
        {
            bool supported = nullable.TypeArguments[0] is INamedTypeSymbol underlying && IsSupportedConversionScalar(underlying);

            return supported ? values.ToImmutable() : ImmutableArray<ITypeSymbol>.Empty;
        }

        private static bool IsSupportedConversionScalar(INamedTypeSymbol value)
        {
            if (value.TypeKind == TypeKind.Enum)
            {
                return true;
            }

            switch (value.SpecialType)
            {
                case SpecialType.System_Boolean:
                case SpecialType.System_Byte:
                case SpecialType.System_Char:
                case SpecialType.System_DateTime:
                case SpecialType.System_Decimal:
                case SpecialType.System_Double:
                case SpecialType.System_Int16:
                case SpecialType.System_Int32:
                case SpecialType.System_Int64:
                case SpecialType.System_SByte:
                case SpecialType.System_Single:
                case SpecialType.System_String:
                case SpecialType.System_UInt16:
                case SpecialType.System_UInt32:
                case SpecialType.System_UInt64:
                    return true;
            }

            string name = value.ToDisplayString();

            return name == "System.Guid"
                || name == "System.DateTimeOffset"
                || name == "System.TimeSpan"
                || name == "System.DateOnly"
                || name == "System.TimeOnly";
        }

        private static ITypeSymbol GetConversionValue(INamedTypeSymbol subject, Compilation compilation)
        {
            if (TryGetEncapsulatedValue(subject, out ITypeSymbol value))
            {
                return value;
            }

            AttributeData attribute = subject
                .GetAttributes()
                .FirstOrDefault(candidate => candidate.AttributeClass is object && candidate.AttributeClass.IsMonify());

            if (attribute?.ApplicationSyntaxReference is object)
            {
                SemanticModel model = compilation.GetSemanticModel(attribute.ApplicationSyntaxReference.SyntaxTree);

                return subject.HasMonify(model, out value) ? value : default;
            }

            return default;
        }
    }
}