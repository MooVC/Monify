namespace Monify.Snippets.Declarations.Classes;

internal static partial class Simple
{
    public static partial class Expected
    {
        public static class Nullable
        {
            public static readonly Generated ConstructorForEncapsulatedValue = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public Simple(int value)
                        {
                            _value = value;
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasConstructorForEncapsulatedValue,
                "Monify.Testing.Classes.Simple.ctor");

            public static readonly Generated JsonConverter = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Monify.Testing.Classes.Simple.Converter))]
                    sealed partial class Simple
                    {
                        public sealed class Converter
                            : global::System.Text.Json.Serialization.JsonConverter<global::Monify.Testing.Classes.Simple>
                        {
                            public override global::Monify.Testing.Classes.Simple Read(ref global::System.Text.Json.Utf8JsonReader reader, global::System.Type typeToConvert, global::System.Text.Json.JsonSerializerOptions options)
                            {
                                return new global::Monify.Testing.Classes.Simple(global::System.Text.Json.JsonSerializer.Deserialize<int>(ref reader, options));
                            }

                            public override void Write(global::System.Text.Json.Utf8JsonWriter writer, global::Monify.Testing.Classes.Simple value, global::System.Text.Json.JsonSerializerOptions options)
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

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.JsonConverter",
                RequiresJsonSerialization: true);

            public static readonly Generated ConversionFromValue = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static implicit operator int(global::Monify.Testing.Classes.Simple subject)
                        {
                            if (global::System.Object.ReferenceEquals(subject, null))
                            {
                                throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            return subject._value;
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasConversionFrom,
                "Monify.Testing.Classes.Simple.ConvertFrom");

            public static readonly Generated ConversionToValue = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static implicit operator global::Monify.Testing.Classes.Simple(int value)
                        {
                            return new global::Monify.Testing.Classes.Simple(value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasConversionTo,
                "Monify.Testing.Classes.Simple.ConvertTo");

            public static readonly Generated EquatableForSelf = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                        : global::System.IEquatable<global::Monify.Testing.Classes.Simple>
                    {
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasEquatableForSelf,
                "Monify.Testing.Classes.Simple.IEquatable.Self");

            public static readonly Generated EquatableForValue = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                        : global::System.IEquatable<int>
                    {
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasEquatableForValue,
                "Monify.Testing.Classes.Simple.IEquatable.Value");

            public static readonly Generated ComparableInterface = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Generated interface forwarding preserves the annotated type name.")]
                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1036:Override methods on comparable types", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S1210:Comparable types should implement comparison operators", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                    sealed partial class Simple
                        : global::System.IComparable
                    {
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Interfaces.globalSystemIComparable");

            public static readonly Generated ComparableGenericInterface = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Generated interface forwarding preserves the annotated type name.")]
                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1036:Override methods on comparable types", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                    [global::System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S1210:Comparable types should implement comparison operators", Justification = "Generated interface forwarding preserves the encapsulated type contract.")]
                    sealed partial class Simple
                        : global::System.IComparable<int>
                    {
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Interfaces.globalSystemIComparableint");

            public static readonly Generated EqualityOperatorForSelf = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static bool operator ==(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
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

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasEqualityOperatorForSelf,
                "Monify.Testing.Classes.Simple.Equality.Self");

            public static readonly Generated EqualityOperatorForValue = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static bool operator ==(global::Monify.Testing.Classes.Simple left, int right)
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

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasEqualityOperatorForValue,
                "Monify.Testing.Classes.Simple.Equality.Value");

            public static new readonly Generated Equals = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public override bool Equals(object other)
                        {
                            if (other is global::Monify.Testing.Classes.Simple)
                            {
                                return Equals((global::Monify.Testing.Classes.Simple)other);
                            }

                            return false;
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasEqualsOverride,
                "Monify.Testing.Classes.Simple.Equals");

            public static readonly Generated FieldForEncapsulatedValue = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        private readonly int _value;
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasFieldForEncapsulatedValue,
                "Monify.Testing.Classes.Simple._value");

            public static readonly Generated DebuggerDisplay = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    [global::System.Diagnostics.DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
                    sealed partial class Simple
                    {
                        private string GetDebuggerDisplay()
                        {
                            return string.Format("Simple {{ {0} }}", _value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.DebuggerDisplay");

            public static new readonly Generated GetHashCode = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public override int GetHashCode()
                        {
                            return global::Monify.Internal.HashCode.Combine(_value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasGetHashCodeOverride,
                "Monify.Testing.Classes.Simple.GetHashCode");

            public static readonly Generated InequalityOperatorForSelf = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static bool operator !=(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
                        {
                            return !(left == right);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasInequalityOperatorForSelf,
                "Monify.Testing.Classes.Simple.Inequality.Self");

            public static readonly Generated InequalityOperatorForValue = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static bool operator !=(global::Monify.Testing.Classes.Simple left, int right)
                        {
                            return !(left == right);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasInequalityOperatorForValue,
                "Monify.Testing.Classes.Simple.Inequality.Value");

            public static new readonly Generated ToString = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public override string ToString()
                        {
                            if (global::System.Object.ReferenceEquals(_value, null))
                            {
                                return string.Empty;
                            }

                            return _value.ToString();
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.HasToStringOverride,
                "Monify.Testing.Classes.Simple.ToString");

            public static readonly Generated BinaryAdditionOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator +(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (global::System.Object.ReferenceEquals(right, null))
                            {
                                throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value + right._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_Addition.Simple-Simple");

            public static readonly Generated BinaryBitwiseAndOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator &(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (global::System.Object.ReferenceEquals(right, null))
                            {
                                throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value & right._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_BitwiseAnd.Simple-Simple");

            public static readonly Generated BinaryBitwiseOrOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator |(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (global::System.Object.ReferenceEquals(right, null))
                            {
                                throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value | right._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_BitwiseOr.Simple-Simple");

            public static readonly Generated BinaryDivisionOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator /(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (global::System.Object.ReferenceEquals(right, null))
                            {
                                throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value / right._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_Division.Simple-Simple");

            public static readonly Generated BinaryExclusiveOrOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator ^(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (global::System.Object.ReferenceEquals(right, null))
                            {
                                throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value ^ right._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_ExclusiveOr.Simple-Simple");

            public static readonly Generated BinaryGreaterThanOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static bool operator >(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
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

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_GreaterThan.Simple-Simple");

            public static readonly Generated BinaryGreaterThanOrEqualOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static bool operator >=(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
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

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_GreaterThanOrEqual.Simple-Simple");

            public static readonly Generated BinaryLeftShiftOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator <<(global::Monify.Testing.Classes.Simple left, int right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value << right);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_LeftShift.Simple-int");

            public static readonly Generated BinaryLessThanOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static bool operator <(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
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

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_LessThan.Simple-Simple");

            public static readonly Generated BinaryLessThanOrEqualOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static bool operator <=(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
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

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_LessThanOrEqual.Simple-Simple");

            public static readonly Generated BinaryModulusOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator %(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (global::System.Object.ReferenceEquals(right, null))
                            {
                                throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value % right._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_Modulus.Simple-Simple");

            public static readonly Generated BinaryMultiplyOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator *(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (global::System.Object.ReferenceEquals(right, null))
                            {
                                throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value * right._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_Multiply.Simple-Simple");

            public static readonly Generated BinaryRightShiftOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator >>(global::Monify.Testing.Classes.Simple left, int right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value >> right);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_RightShift.Simple-int");

            public static readonly Generated BinarySubtractionOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator -(global::Monify.Testing.Classes.Simple left, global::Monify.Testing.Classes.Simple right)
                        {
                            if (global::System.Object.ReferenceEquals(left, null))
                            {
                                throw new global::System.ArgumentNullException("left", "The left operand cannot be null.");
                            }

                            if (global::System.Object.ReferenceEquals(right, null))
                            {
                                throw new global::System.ArgumentNullException("right", "The right operand cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(left._value - right._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Binary.op_Subtraction.Simple-Simple");

            public static readonly Generated UnaryDecrementOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator --(global::Monify.Testing.Classes.Simple subject)
                        {
                            if (global::System.Object.ReferenceEquals(subject, null))
                            {
                                throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            int value = subject._value;

                            return new global::Monify.Testing.Classes.Simple(--value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Unary.op_Decrement.Simple");

            public static readonly Generated UnaryIncrementOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator ++(global::Monify.Testing.Classes.Simple subject)
                        {
                            if (global::System.Object.ReferenceEquals(subject, null))
                            {
                                throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            int value = subject._value;

                            return new global::Monify.Testing.Classes.Simple(++value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Unary.op_Increment.Simple");

            public static readonly Generated UnaryOnesComplementOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator ~(global::Monify.Testing.Classes.Simple subject)
                        {
                            if (global::System.Object.ReferenceEquals(subject, null))
                            {
                                throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(~subject._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Unary.op_OnesComplement.Simple");

            public static readonly Generated UnaryNegationOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator -(global::Monify.Testing.Classes.Simple subject)
                        {
                            if (global::System.Object.ReferenceEquals(subject, null))
                            {
                                throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(-subject._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Unary.op_UnaryNegation.Simple");

            public static readonly Generated UnaryPlusOperator = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public static global::Monify.Testing.Classes.Simple operator +(global::Monify.Testing.Classes.Simple subject)
                        {
                            if (global::System.Object.ReferenceEquals(subject, null))
                            {
                                throw new global::System.ArgumentNullException("subject", "The subject cannot be null.");
                            }

                            return new global::Monify.Testing.Classes.Simple(+subject._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Unary.op_UnaryPlus.Simple");

            public static readonly Generated EquatableToSelf = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public bool Equals(global::Monify.Testing.Classes.Simple other)
                        {
                            if (global::System.Object.ReferenceEquals(this, other))
                            {
                                return true;
                            }

                            if (global::System.Object.ReferenceEquals(other, null))
                            {
                                return false;
                            }

                            return Equals(other._value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.IsEquatableToSelf,
                "Monify.Testing.Classes.Simple.IEquatable.Self.Equals");

            public static readonly Generated EquatableToValue = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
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

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.IsEquatableToValue,
                "Monify.Testing.Classes.Simple.IEquatable.Value.Equals");

            public static readonly Generated CompareToInt = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public int CompareTo(int value)
                        {
                            return _value.CompareTo(value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Methods.CompareTo.int");

            public static readonly Generated CompareToObject = new(
                """
                namespace Monify.Testing.Classes
                {
                    #nullable disable
                    #pragma warning disable CS8625

                    sealed partial class Simple
                    {
                        public int CompareTo(object value)
                        {
                            if (value is global::Monify.Testing.Classes.Simple)
                            {
                                value = ((global::Monify.Testing.Classes.Simple)value)._value;
                            }

                            return _value.CompareTo(value);
                        }
                    }

                    #pragma warning restore CS8625
                    #nullable restore
                }
                """,
                Extensions.None,
                "Monify.Testing.Classes.Simple.Methods.CompareTo.object");
        }
    }
}