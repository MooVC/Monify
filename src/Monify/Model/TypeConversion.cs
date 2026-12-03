namespace Monify.Model
{
    using System.Collections.Immutable;
    using Fluentify;
    using Valuify;

    /// <summary>
    /// Represents the component model conversion metadata associated with a subject.
    /// </summary>
    [Fluentify]
    [Valuify]
    internal sealed partial class TypeConversion
    {
        /// <summary>
        /// Gets or sets a value indicating whether the subject already has a component model converter.
        /// </summary>
        public bool HasTypeConverter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the terminal scalar is nullable.
        /// </summary>
        public bool IsNullableScalar { get; set; }

        /// <summary>
        /// Gets or sets the terminal scalar type used to parse and format the subject.
        /// </summary>
        public string ScalarType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether component model conversion is supported.
        /// </summary>
        public bool SupportsTypeConversion { get; set; }

        /// <summary>
        /// Gets or sets the temporal scalar kind, or an empty string for other scalar types.
        /// </summary>
        public string TemporalType { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the non-generic adapter name required by a generic subject.
        /// </summary>
        public string TypeConverterAdapterName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the nested converter name.
        /// </summary>
        public string TypeConverterName { get; set; } = "ComponentTypeConverter";

        /// <summary>
        /// Gets or sets the direct encapsulated type names from the immediate value to the terminal scalar.
        /// </summary>
        public ImmutableArray<string> ValueTypes { get; set; } = ImmutableArray<string>.Empty;
    }
}