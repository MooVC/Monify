namespace Monify.Snippets.Declarations.Records;

internal static partial class Nested
{
    public static partial class InRecordStruct
    {
        public static partial class Expected
        {
            public static class Nullable
            {
                public static readonly Generated ConstructorForEncapsulatedValue = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public Inner(int value)
                                {
                                    _value = value;
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasConstructorForEncapsulatedValue,
                    "Monify.Testing.Records.Outter.Inner.ctor");

                public static readonly Generated JsonConverter = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Monify.Testing.Records.Outter_1_InnerJsonConverterFactory))]
                            sealed partial record Inner
                            {
                                public sealed class Converter
                                    : global::System.Text.Json.Serialization.JsonConverter<global::Monify.Testing.Records.Outter<T>.Inner>
                                {
                                    public override global::Monify.Testing.Records.Outter<T>.Inner Read(ref global::System.Text.Json.Utf8JsonReader reader, global::System.Type typeToConvert, global::System.Text.Json.JsonSerializerOptions options)
                                    {
                                        return new global::Monify.Testing.Records.Outter<T>.Inner(global::System.Text.Json.JsonSerializer.Deserialize<int>(ref reader, options));
                                    }

                                    public override void Write(global::System.Text.Json.Utf8JsonWriter writer, global::Monify.Testing.Records.Outter<T>.Inner value, global::System.Text.Json.JsonSerializerOptions options)
                                    {
                                        if (global::System.Object.ReferenceEquals(writer, null))
                                        {
                                            throw new global::System.ArgumentNullException("writer", "The JSON writer cannot be null.");
                                        }

                                        if (global::System.Object.ReferenceEquals(value, null))
                                        {
                                            throw new global::System.ArgumentNullException("value", "The value to serialize cannot be null.");
                                        }

                                        global::System.Text.Json.JsonSerializer.Serialize<int>(writer, value._value, options);
                                    }
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.JsonConverter",
                    RequiresJsonSerialization: true);

                public static readonly Generated JsonConverterFactory = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        internal sealed class Outter_1_InnerJsonConverterFactory
                            : global::System.Text.Json.Serialization.JsonConverterFactory
                        {
                            public override bool CanConvert(global::System.Type typeToConvert)
                            {
                                if (global::System.Object.ReferenceEquals(typeToConvert, null))
                                {
                                    throw new global::System.ArgumentNullException("typeToConvert", "The type to convert cannot be null.");
                                }

                                return typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition().FullName == "Monify.Testing.Records.Outter`1+Inner";
                            }

                            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(global::System.Type typeToConvert, global::System.Text.Json.JsonSerializerOptions options)
                            {
                                if (global::System.Object.ReferenceEquals(typeToConvert, null))
                                {
                                    throw new global::System.ArgumentNullException("typeToConvert", "The type to convert cannot be null.");
                                }

                                global::System.Type converter = typeToConvert.GetNestedType("Converter");
                                converter = converter.MakeGenericType(typeToConvert.GetGenericArguments());

                                return (global::System.Text.Json.Serialization.JsonConverter)global::System.Activator.CreateInstance(converter);
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.JsonConverterFactory",
                    RequiresJsonSerialization: true);

                public static readonly Generated ConversionFromValue = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static implicit operator int(global::Monify.Testing.Records.Outter<T>.Inner subject)
                                {
                                    if (global::System.Object.ReferenceEquals(subject, null))
                                    {
                                        throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    return subject._value;
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasConversionFrom,
                    "Monify.Testing.Records.Outter.Inner.ConvertFrom");

                public static readonly Generated ConversionToValue = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static implicit operator global::Monify.Testing.Records.Outter<T>.Inner(int value)
                                {
                                    return new global::Monify.Testing.Records.Outter<T>.Inner(value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasConversionTo,
                    "Monify.Testing.Records.Outter.Inner.ConvertTo");

                public static readonly Generated EquatableForSelf = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        using System;
                        using System.Collections.Generic;

                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner : IEquatable<Inner>
                            {
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasEquatableForSelf,
                    "Monify.Testing.Records.Outter.Inner.IEquatable.Self");

                public static readonly Generated EquatableForValue = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                                : global::System.IEquatable<int>
                            {
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasEquatableForValue,
                    "Monify.Testing.Records.Outter.Inner.IEquatable.Value");

                public static readonly Generated ComparableInterface = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Generated interface forwarding preserves the annotated type name.")]
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1036:Override methods on comparable types", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S1210:Comparable types should implement comparison operators", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                            sealed partial record Inner
                                : global::System.IComparable
                            {
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Interfaces.globalSystemIComparable");

                public static readonly Generated ComparableGenericInterface = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Generated interface forwarding preserves the annotated type name.")]
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1036:Override methods on comparable types", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S1210:Comparable types should implement comparison operators", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                            sealed partial record Inner
                                : global::System.IComparable<int>
                            {
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Interfaces.globalSystemIComparableint");

                public static readonly Generated EqualityOperatorForSelf = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        using System;
                        using System.Collections.Generic;

                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static bool operator ==(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, right))
                                    {
                                        return true;
                                    }

                                    if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
                                    {
                                        return false;
                                    }

                                    return left.Equals(right);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasEqualityOperatorForSelf,
                    "Monify.Testing.Records.Outter.Inner.Equality.Self");

                public static readonly Generated EqualityOperatorForValue = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static bool operator ==(global::Monify.Testing.Records.Outter<T>.Inner left, int right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, right))
                                    {
                                        return true;
                                    }

                                    if (global::System.Object.ReferenceEquals(left, null) || global::System.Object.ReferenceEquals(right, null))
                                    {
                                        return false;
                                    }

                                    return left.Equals(right);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasEqualityOperatorForValue,
                    "Monify.Testing.Records.Outter.Inner.Equality.Value");

                public static new readonly Generated Equals = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        using System;
                        using System.Collections.Generic;

                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public override bool Equals(object other)
                                {
                                    if (other is Inner)
                                    {
                                        return Equals((Inner)other);
                                    }

                                    return false;
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasEqualsOverride,
                    "Monify.Testing.Records.Outter.Inner.Equals");

                public static readonly Generated FieldForEncapsulatedValue = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                private readonly int _value;
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasFieldForEncapsulatedValue,
                    "Monify.Testing.Records.Outter.Inner._value");

                public static readonly Generated DebuggerDisplay = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            [global::System.Diagnostics.DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
                            sealed partial record Inner
                            {
                                private string GetDebuggerDisplay()
                                {
                                    return string.Format("Inner {{ {0} }}", _value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.DebuggerDisplay");

                public static new readonly Generated GetHashCode = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        using System;
                        using System.Collections.Generic;

                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public override int GetHashCode()
                                {
                                    return global::Monify.Internal.HashCode.Combine(_value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasGetHashCodeOverride,
                    "Monify.Testing.Records.Outter.Inner.GetHashCode");

                public static readonly Generated InequalityOperatorForSelf = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        using System;
                        using System.Collections.Generic;

                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static bool operator !=(Inner left, Inner right)
                                {
                                    return !(left == right);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasInequalityOperatorForSelf,
                    "Monify.Testing.Records.Outter.Inner.Inequality.Self");

                public static readonly Generated InequalityOperatorForValue = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static bool operator !=(global::Monify.Testing.Records.Outter<T>.Inner left, int right)
                                {
                                    return !(left == right);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasInequalityOperatorForValue,
                    "Monify.Testing.Records.Outter.Inner.Inequality.Value");

                public static new readonly Generated ToString = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        using System;
                        using System.Collections.Generic;

                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public override string ToString()
                                {
                                    return string.Format("Inner {{ {0} }}", _value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.HasToStringOverride,
                    "Monify.Testing.Records.Outter.Inner.ToString");

                public static readonly Generated BinaryAdditionOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator +(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value + right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_Addition.Inner-Inner");

                public static readonly Generated BinaryBitwiseAndOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator &(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value & right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_BitwiseAnd.Inner-Inner");

                public static readonly Generated BinaryBitwiseOrOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator |(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value | right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_BitwiseOr.Inner-Inner");

                public static readonly Generated BinaryDivisionOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator /(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value / right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_Division.Inner-Inner");

                public static readonly Generated BinaryExclusiveOrOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator ^(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value ^ right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_ExclusiveOr.Inner-Inner");

                public static readonly Generated BinaryGreaterThanOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static bool operator >(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return (bool)(left._value > right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_GreaterThan.Inner-Inner");

                public static readonly Generated BinaryGreaterThanOrEqualOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static bool operator >=(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return (bool)(left._value >= right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_GreaterThanOrEqual.Inner-Inner");

                public static readonly Generated BinaryLeftShiftOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator <<(global::Monify.Testing.Records.Outter<T>.Inner left, int right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value << right);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_LeftShift.Inner-int");

                public static readonly Generated BinaryLessThanOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static bool operator <(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return (bool)(left._value < right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_LessThan.Inner-Inner");

                public static readonly Generated BinaryLessThanOrEqualOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static bool operator <=(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return (bool)(left._value <= right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_LessThanOrEqual.Inner-Inner");

                public static readonly Generated BinaryModulusOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator %(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value % right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_Modulus.Inner-Inner");

                public static readonly Generated BinaryMultiplyOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator *(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value * right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_Multiply.Inner-Inner");

                public static readonly Generated BinaryRightShiftOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator >>(global::Monify.Testing.Records.Outter<T>.Inner left, int right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value >> right);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_RightShift.Inner-int");

                public static readonly Generated BinarySubtractionOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator -(global::Monify.Testing.Records.Outter<T>.Inner left, global::Monify.Testing.Records.Outter<T>.Inner right)
                                {
                                    if (global::System.Object.ReferenceEquals(left, null))
                                    {
                                        throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (global::System.Object.ReferenceEquals(right, null))
                                    {
                                        throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(left._value - right._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Binary.op_Subtraction.Inner-Inner");

                public static readonly Generated UnaryDecrementOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator --(global::Monify.Testing.Records.Outter<T>.Inner subject)
                                {
                                    if (global::System.Object.ReferenceEquals(subject, null))
                                    {
                                        throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    int value = subject._value;

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(--value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Unary.op_Decrement.Inner");

                public static readonly Generated UnaryIncrementOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator ++(global::Monify.Testing.Records.Outter<T>.Inner subject)
                                {
                                    if (global::System.Object.ReferenceEquals(subject, null))
                                    {
                                        throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    int value = subject._value;

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(++value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Unary.op_Increment.Inner");

                public static readonly Generated UnaryOnesComplementOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator ~(global::Monify.Testing.Records.Outter<T>.Inner subject)
                                {
                                    if (global::System.Object.ReferenceEquals(subject, null))
                                    {
                                        throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(~subject._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Unary.op_OnesComplement.Inner");

                public static readonly Generated UnaryNegationOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator -(global::Monify.Testing.Records.Outter<T>.Inner subject)
                                {
                                    if (global::System.Object.ReferenceEquals(subject, null))
                                    {
                                        throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(-subject._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Unary.op_UnaryNegation.Inner");

                public static readonly Generated UnaryPlusOperator = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public static global::Monify.Testing.Records.Outter<T>.Inner operator +(global::Monify.Testing.Records.Outter<T>.Inner subject)
                                {
                                    if (global::System.Object.ReferenceEquals(subject, null))
                                    {
                                        throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    return new global::Monify.Testing.Records.Outter<T>.Inner(+subject._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Unary.op_UnaryPlus.Inner");

                public static readonly Generated EquatableToSelf = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        using System;
                        using System.Collections.Generic;

                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public bool Equals(Inner other)
                                {
                                    if (ReferenceEquals(this, other))
                                    {
                                        return true;
                                    }

                                    if (ReferenceEquals(other, null))
                                    {
                                        return false;
                                    }

                                    return Equals(other._value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.IsEquatableToSelf,
                    "Monify.Testing.Records.Outter.Inner.IEquatable.Self.Equals");

                public static readonly Generated EquatableToValue = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public bool Equals(int other)
                                {
                                    if (global::System.Object.ReferenceEquals(this, other))
                                    {
                                        return true;
                                    }

                                    if (global::System.Object.ReferenceEquals(other, null))
                                    {
                                        return false;
                                    }

                                    return other.Equals(_value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.IsEquatableToValue,
                    "Monify.Testing.Records.Outter.Inner.IEquatable.Value.Equals");

                public static readonly Generated CompareToInt = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public int CompareTo(int value)
                                {
                                    return _value.CompareTo(value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Methods.CompareTo.int");

                public static readonly Generated CompareToObject = new(
                    """
                    namespace Monify.Testing.Records
                    {
                        #nullable disable
                        #pragma warning disable CS8625

                        readonly partial record struct Outter<T>
                        {
                            sealed partial record Inner
                            {
                                public int CompareTo(object value)
                                {
                                    if (value is global::Monify.Testing.Records.Outter<T>.Inner)
                                    {
                                        value = ((global::Monify.Testing.Records.Outter<T>.Inner)value)._value;
                                    }

                                    return _value.CompareTo(value);
                                }
                            }
                        }

                        #pragma warning restore CS8625
                        #nullable restore
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Records.Outter.Inner.Methods.CompareTo.object");
            }
        }
    }
}