namespace Monify.Snippets.Declarations.Structs;

internal static partial class Nested
{
    public static partial class InRecordStruct
    {
        public static partial class Expected
        {
            public static class NonNullable
            {
                public static readonly Generated ConstructorForEncapsulatedValue = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public Inner(int value)
                                {
                                    _value = value;
                                }
                            }
                        }
                    }
                    """,
                    Extensions.HasConstructorForEncapsulatedValue,
                    "Monify.Testing.Structs.Outter.Inner.ctor");

                public static readonly Generated JsonConverter = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Monify.Testing.Structs.Outter_1_InnerJsonConverterFactory))]
                            readonly partial struct Inner
                            {
                                public sealed class Converter
                                    : global::System.Text.Json.Serialization.JsonConverter<Inner>
                                {
                                    public override Inner Read(ref global::System.Text.Json.Utf8JsonReader reader, global::System.Type typeToConvert, global::System.Text.Json.JsonSerializerOptions options)
                                    {
                                        return new Inner(global::System.Text.Json.JsonSerializer.Deserialize<int>(ref reader, options));
                                    }

                                    public override void Write(global::System.Text.Json.Utf8JsonWriter writer, Inner value, global::System.Text.Json.JsonSerializerOptions options)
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
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.JsonConverter",
                    RequiresJsonSerialization: true);

                public static readonly Generated JsonConverterFactory = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        internal sealed class Outter_1_InnerJsonConverterFactory
                            : global::System.Text.Json.Serialization.JsonConverterFactory
                        {
                            public override bool CanConvert(global::System.Type typeToConvert)
                            {
                                if (global::System.Object.ReferenceEquals(typeToConvert, null))
                                {
                                    throw new global::System.ArgumentNullException("typeToConvert", "The type to convert cannot be null.");
                                }

                                return typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition().FullName == "Monify.Testing.Structs.Outter`1+Inner";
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
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.JsonConverterFactory",
                    RequiresJsonSerialization: true);

                public static readonly Generated ConversionFromValue = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static implicit operator int(Inner subject)
                                {
                                    if (ReferenceEquals(subject, null))
                                    {
                                        throw new ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    return subject._value;
                                }
                            }
                        }
                    }
                    """,
                    Extensions.HasConversionFrom,
                    "Monify.Testing.Structs.Outter.Inner.ConvertFrom");

                public static readonly Generated ConversionToValue = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static implicit operator Inner(int value)
                                {
                                    return new Inner(value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.HasConversionTo,
                    "Monify.Testing.Structs.Outter.Inner.ConvertTo");

                public static readonly Generated EquatableForSelf = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner : IEquatable<Inner>
                            {
                            }
                        }
                    }
                    """,
                    Extensions.HasEquatableForSelf,
                    "Monify.Testing.Structs.Outter.Inner.IEquatable.Self");

                public static readonly Generated EquatableForValue = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner : IEquatable<int>
                            {
                            }
                        }
                    }
                    """,
                    Extensions.HasEquatableForValue,
                    "Monify.Testing.Structs.Outter.Inner.IEquatable.Value");

                public static readonly Generated ComparableInterface = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Generated interface forwarding preserves the annotated type name.")]
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1036:Override methods on comparable types", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S1210:Comparable types should implement comparison operators", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                            readonly partial struct Inner
                                : global::System.IComparable
                            {
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Interfaces.globalSystemIComparable");

                public static readonly Generated ComparableGenericInterface = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Generated interface forwarding preserves the annotated type name.")]
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1036:Override methods on comparable types", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                            [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S1210:Comparable types should implement comparison operators", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                            readonly partial struct Inner
                                : global::System.IComparable<int>
                            {
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Interfaces.globalSystemIComparableint");

                public static readonly Generated EqualityOperatorForSelf = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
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
                    }
                    """,
                    Extensions.HasEqualityOperatorForSelf,
                    "Monify.Testing.Structs.Outter.Inner.Equality.Self");

                public static readonly Generated EqualityOperatorForValue = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static bool operator ==(Inner left, int right)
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
                    }
                    """,
                    Extensions.HasEqualityOperatorForValue,
                    "Monify.Testing.Structs.Outter.Inner.Equality.Value");

                public static new readonly Generated Equals = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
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
                    }
                    """,
                    Extensions.HasEqualsOverride,
                    "Monify.Testing.Structs.Outter.Inner.Equals");

                public static readonly Generated FieldForEncapsulatedValue = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                private readonly int _value;
                            }
                        }
                    }
                    """,
                    Extensions.HasFieldForEncapsulatedValue,
                    "Monify.Testing.Structs.Outter.Inner._value");

                public static readonly Generated DebuggerDisplay = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            [global::System.Diagnostics.DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
                            readonly partial struct Inner
                            {
                                private string GetDebuggerDisplay()
                                {
                                    return string.Format("Inner {{ {0} }}", _value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.DebuggerDisplay");

                public static new readonly Generated GetHashCode = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public override int GetHashCode()
                                {
                                    return global::Monify.Internal.HashCode.Combine(_value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.HasGetHashCodeOverride,
                    "Monify.Testing.Structs.Outter.Inner.GetHashCode");

                public static readonly Generated InequalityOperatorForSelf = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static bool operator !=(Inner left, Inner right)
                                {
                                    return !(left == right);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.HasInequalityOperatorForSelf,
                    "Monify.Testing.Structs.Outter.Inner.Inequality.Self");

                public static readonly Generated InequalityOperatorForValue = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static bool operator !=(Inner left, int right)
                                {
                                    return !(left == right);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.HasInequalityOperatorForValue,
                    "Monify.Testing.Structs.Outter.Inner.Inequality.Value");

                public static new readonly Generated ToString = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public override string ToString()
                                {
                                    if (ReferenceEquals(_value, null))
                                    {
                                        return string.Empty;
                                    }

                                    return _value.ToString();
                                }
                            }
                        }
                    }
                    """,
                    Extensions.HasToStringOverride,
                    "Monify.Testing.Structs.Outter.Inner.ToString");

                public static readonly Generated BinaryAdditionOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator +(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new Inner(left._value + right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_Addition.Inner-Inner");

                public static readonly Generated BinaryBitwiseAndOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator &(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new Inner(left._value & right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_BitwiseAnd.Inner-Inner");

                public static readonly Generated BinaryBitwiseOrOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator |(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new Inner(left._value | right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_BitwiseOr.Inner-Inner");

                public static readonly Generated BinaryDivisionOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator /(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new Inner(left._value / right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_Division.Inner-Inner");

                public static readonly Generated BinaryExclusiveOrOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator ^(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new Inner(left._value ^ right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_ExclusiveOr.Inner-Inner");

                public static readonly Generated BinaryGreaterThanOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static bool operator >(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return (bool)(left._value > right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_GreaterThan.Inner-Inner");

                public static readonly Generated BinaryGreaterThanOrEqualOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static bool operator >=(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return (bool)(left._value >= right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_GreaterThanOrEqual.Inner-Inner");

                public static readonly Generated BinaryLeftShiftOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator <<(Inner left, int right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    return new Inner(left._value << right);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_LeftShift.Inner-int");

                public static readonly Generated BinaryLessThanOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static bool operator <(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return (bool)(left._value < right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_LessThan.Inner-Inner");

                public static readonly Generated BinaryLessThanOrEqualOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static bool operator <=(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return (bool)(left._value <= right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_LessThanOrEqual.Inner-Inner");

                public static readonly Generated BinaryModulusOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator %(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new Inner(left._value % right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_Modulus.Inner-Inner");

                public static readonly Generated BinaryMultiplyOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator *(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new Inner(left._value * right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_Multiply.Inner-Inner");

                public static readonly Generated BinaryRightShiftOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator >>(Inner left, int right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    return new Inner(left._value >> right);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_RightShift.Inner-int");

                public static readonly Generated BinarySubtractionOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator -(Inner left, Inner right)
                                {
                                    if (ReferenceEquals(left, null))
                                    {
                                        throw new ArgumentNullException("left", "The left operand cannot be null.");
                                    }

                                    if (ReferenceEquals(right, null))
                                    {
                                        throw new ArgumentNullException("right", "The right operand cannot be null.");
                                    }

                                    return new Inner(left._value - right._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Binary.op_Subtraction.Inner-Inner");

                public static readonly Generated UnaryDecrementOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator --(Inner subject)
                                {
                                    if (ReferenceEquals(subject, null))
                                    {
                                        throw new ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    int value = subject._value;

                                    return new Inner(--value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Unary.op_Decrement.Inner");

                public static readonly Generated UnaryIncrementOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator ++(Inner subject)
                                {
                                    if (ReferenceEquals(subject, null))
                                    {
                                        throw new ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    int value = subject._value;

                                    return new Inner(++value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Unary.op_Increment.Inner");

                public static readonly Generated UnaryOnesComplementOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator ~(Inner subject)
                                {
                                    if (ReferenceEquals(subject, null))
                                    {
                                        throw new ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    return new Inner(~subject._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Unary.op_OnesComplement.Inner");

                public static readonly Generated UnaryNegationOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator -(Inner subject)
                                {
                                    if (ReferenceEquals(subject, null))
                                    {
                                        throw new ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    return new Inner(-subject._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Unary.op_UnaryNegation.Inner");

                public static readonly Generated UnaryPlusOperator = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public static Inner operator +(Inner subject)
                                {
                                    if (ReferenceEquals(subject, null))
                                    {
                                        throw new ArgumentNullException("subject", "The subject cannot be null.");
                                    }

                                    return new Inner(+subject._value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Unary.op_UnaryPlus.Inner");

                public static readonly Generated EquatableToSelf = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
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
                    }
                    """,
                    Extensions.IsEquatableToSelf,
                    "Monify.Testing.Structs.Outter.Inner.IEquatable.Self.Equals");

                public static readonly Generated EquatableToValue = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public bool Equals(int other)
                                {
                                    if (ReferenceEquals(this, other))
                                    {
                                        return true;
                                    }

                                    if (ReferenceEquals(other, null))
                                    {
                                        return false;
                                    }

                                    return other.Equals(_value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.IsEquatableToValue,
                    "Monify.Testing.Structs.Outter.Inner.IEquatable.Value.Equals");

                public static readonly Generated CompareToInt = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public int CompareTo(int value)
                                {
                                    return _value.CompareTo(value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Methods.CompareTo.int");

                public static readonly Generated CompareToObject = new(
                    """
                    namespace Monify.Testing.Structs
                    {
                        using System;
                        using System.Collections.Generic;

                        readonly partial record struct Outter<T>
                        {
                            readonly partial struct Inner
                            {
                                public int CompareTo(object value)
                                {
                                    if (value is Inner)
                                    {
                                        value = ((Inner)value)._value;
                                    }

                                    return _value.CompareTo(value);
                                }
                            }
                        }
                    }
                    """,
                    Extensions.None,
                    "Monify.Testing.Structs.Outter.Inner.Methods.CompareTo.object");
            }
        }
    }
}