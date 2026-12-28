namespace Monify.Snippets.Declarations.Records;

internal static partial class Simple
{
    public static partial class Expected
    {
        public static class NonNullable
        {
            public static readonly Generated ConstructorForEncapsulatedValue = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public Simple(int value)
                        {
                            _value = value;
                        }
                    }
                }
                """,
                Extensions.HasConstructorForEncapsulatedValue,
                "Monify.Testing.Records.Simple.ctor");

            public static readonly Generated JsonConverter = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    [global::System.Text.Json.Serialization.JsonConverter(typeof(Simple.Converter))]
                    sealed partial record Simple
                    {
                        public sealed class Converter
                            : global::System.Text.Json.Serialization.JsonConverter<Simple>
                        {
                            public override Simple Read(ref global::System.Text.Json.Utf8JsonReader reader, global::System.Type typeToConvert, global::System.Text.Json.JsonSerializerOptions options)
                            {
                                return new Simple(global::System.Text.Json.JsonSerializer.Deserialize<int>(ref reader, options));
                            }

                            public override void Write(global::System.Text.Json.Utf8JsonWriter writer, Simple value, global::System.Text.Json.JsonSerializerOptions options)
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
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.JsonConverter",
                RequiresJsonSerialization: true);

            public static readonly Generated ConversionFromValue = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static implicit operator int(Simple subject)
                        {
                            if (ReferenceEquals(subject, null))
                            {
                                throw new ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            return subject._value;
                        }
                    }
                }
                """,
                Extensions.HasConversionFrom,
                "Monify.Testing.Records.Simple.ConvertFrom");

            public static readonly Generated ConversionToValue = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static implicit operator Simple(int value)
                        {
                            return new Simple(value);
                        }
                    }
                }
                """,
                Extensions.HasConversionTo,
                "Monify.Testing.Records.Simple.ConvertTo");

            public static readonly Generated EquatableForValue = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple : IEquatable<int>
                    {
                    }
                }
                """,
                Extensions.HasEquatableForValue,
                "Monify.Testing.Records.Simple.IEquatable.Value");

            public static readonly Generated ComparableInterface = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Generated interface forwarding preserves the annotated type name.")]
                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1036:Override methods on comparable types", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S1210:Comparable types should implement comparison operators", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                    sealed partial record Simple
                        : global::System.IComparable
                    {
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Interfaces.globalSystemIComparable");

            public static readonly Generated ComparableGenericInterface = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Generated interface forwarding preserves the annotated type name.")]
                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1036:Override methods on comparable types", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S1210:Comparable types should implement comparison operators", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                    sealed partial record Simple
                        : global::System.IComparable<int>
                    {
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Interfaces.globalSystemIComparableint");

            public static readonly Generated EqualityOperatorForValue = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static bool operator ==(Simple left, int right)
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
                """,
                Extensions.HasEqualityOperatorForValue,
                "Monify.Testing.Records.Simple.Equality.Value");

            public static readonly Generated FieldForEncapsulatedValue = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        private readonly int _value;
                    }
                }
                """,
                Extensions.HasFieldForEncapsulatedValue,
                "Monify.Testing.Records.Simple._value");

            public static readonly Generated DebuggerDisplay = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    [global::System.Diagnostics.DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
                    sealed partial record Simple
                    {
                        private string GetDebuggerDisplay()
                        {
                            return string.Format("Simple {{ {0} }}", _value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.DebuggerDisplay");

            public static readonly Generated InequalityOperatorForValue = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static bool operator !=(Simple left, int right)
                        {
                            return !(left == right);
                        }
                    }
                }
                """,
                Extensions.HasInequalityOperatorForValue,
                "Monify.Testing.Records.Simple.Inequality.Value");

            public static readonly Generated BinaryAdditionOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator +(Simple left, Simple right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (ReferenceEquals(right, null))
                            {
                                throw new ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new Simple(left._value + right._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_Addition.Simple-Simple");

            public static readonly Generated BinaryBitwiseAndOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator &(Simple left, Simple right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (ReferenceEquals(right, null))
                            {
                                throw new ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new Simple(left._value & right._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_BitwiseAnd.Simple-Simple");

            public static readonly Generated BinaryBitwiseOrOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator |(Simple left, Simple right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (ReferenceEquals(right, null))
                            {
                                throw new ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new Simple(left._value | right._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_BitwiseOr.Simple-Simple");

            public static readonly Generated BinaryDivisionOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator /(Simple left, Simple right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (ReferenceEquals(right, null))
                            {
                                throw new ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new Simple(left._value / right._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_Division.Simple-Simple");

            public static readonly Generated BinaryExclusiveOrOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator ^(Simple left, Simple right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (ReferenceEquals(right, null))
                            {
                                throw new ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new Simple(left._value ^ right._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_ExclusiveOr.Simple-Simple");

            public static readonly Generated BinaryGreaterThanOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static bool operator >(Simple left, Simple right)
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
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_GreaterThan.Simple-Simple");

            public static readonly Generated BinaryGreaterThanOrEqualOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static bool operator >=(Simple left, Simple right)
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
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_GreaterThanOrEqual.Simple-Simple");

            public static readonly Generated BinaryLeftShiftOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator <<(Simple left, int right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            return new Simple(left._value << right);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_LeftShift.Simple-int");

            public static readonly Generated BinaryLessThanOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static bool operator <(Simple left, Simple right)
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
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_LessThan.Simple-Simple");

            public static readonly Generated BinaryLessThanOrEqualOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static bool operator <=(Simple left, Simple right)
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
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_LessThanOrEqual.Simple-Simple");

            public static readonly Generated BinaryModulusOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator %(Simple left, Simple right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (ReferenceEquals(right, null))
                            {
                                throw new ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new Simple(left._value % right._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_Modulus.Simple-Simple");

            public static readonly Generated BinaryMultiplyOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator *(Simple left, Simple right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (ReferenceEquals(right, null))
                            {
                                throw new ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new Simple(left._value * right._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_Multiply.Simple-Simple");

            public static readonly Generated BinaryRightShiftOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator >>(Simple left, int right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            return new Simple(left._value >> right);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_RightShift.Simple-int");

            public static readonly Generated BinarySubtractionOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator -(Simple left, Simple right)
                        {
                            if (ReferenceEquals(left, null))
                            {
                                throw new ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (ReferenceEquals(right, null))
                            {
                                throw new ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new Simple(left._value - right._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Binary.op_Subtraction.Simple-Simple");

            public static readonly Generated UnaryDecrementOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator --(Simple subject)
                        {
                            if (ReferenceEquals(subject, null))
                            {
                                throw new ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            int value = subject._value;

                            return new Simple(--value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Unary.op_Decrement.Simple");

            public static readonly Generated UnaryIncrementOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator ++(Simple subject)
                        {
                            if (ReferenceEquals(subject, null))
                            {
                                throw new ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            int value = subject._value;

                            return new Simple(++value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Unary.op_Increment.Simple");

            public static readonly Generated UnaryOnesComplementOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator ~(Simple subject)
                        {
                            if (ReferenceEquals(subject, null))
                            {
                                throw new ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            return new Simple(~subject._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Unary.op_OnesComplement.Simple");

            public static readonly Generated UnaryNegationOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator -(Simple subject)
                        {
                            if (ReferenceEquals(subject, null))
                            {
                                throw new ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            return new Simple(-subject._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Unary.op_UnaryNegation.Simple");

            public static readonly Generated UnaryPlusOperator = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public static Simple operator +(Simple subject)
                        {
                            if (ReferenceEquals(subject, null))
                            {
                                throw new ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            return new Simple(+subject._value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Unary.op_UnaryPlus.Simple");

            public static readonly Generated EquatableToValue = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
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
                """,
                Extensions.IsEquatableToValue,
                "Monify.Testing.Records.Simple.IEquatable.Value.Equals");

            public static readonly Generated CompareToInt = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public int CompareTo(int value)
                        {
                            return _value.CompareTo(value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Methods.CompareTo.int");

            public static readonly Generated CompareToObject = new(
                """
                namespace Monify.Testing.Records
                {
                    using System;
                    using System.Collections.Generic;

                    sealed partial record Simple
                    {
                        public int CompareTo(object value)
                        {
                            if (value is Simple)
                            {
                                value = ((Simple)value)._value;
                            }

                            return _value.CompareTo(value);
                        }
                    }
                }
                """,
                Extensions.None,
                "Monify.Testing.Records.Simple.Methods.CompareTo.object");
        }
    }
}