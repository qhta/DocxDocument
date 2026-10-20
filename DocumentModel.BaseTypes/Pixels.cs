// ReSharper disable SpecifyACultureInStringConversionExplicitly

namespace DocumentModel;
/// <summary>
/// Defines the PixelsType class. Its Value can be Exactly (in Pixels) or relative (in fiftieth of percent), or "auto" or "nil".
/// The type of the Value is determined with the Type property.
/// This class is used in multiple measures according to table horizontal dimension.
/// </summary>
[JsonConverter(typeof(PixelsJsonConverter))]
[SimpleType]
public partial class Pixels : IComparable<Pixels>, IEquatable<Pixels>
{
  /// <summary>
  /// Defines a converter class for converting between PixelsMeasure objects and their string representations.
  /// </summary>
  public class PixelsTypeToStringConverter : TypeToStringConverter
  {
    /// <summary>
    /// Converts a PixelsMeasure object to its string representation.
    /// </summary>
    /// <param name="val">The PixelsMeasure object to convert to a string.</param>
    /// <returns>The string representation of the PixelsMeasure object, or null if the val is null.</returns>
    public override string? ConvertToString(object? val) => val?.ToString();

    /// <summary>
    /// Converts a string to a PixelsMeasure object.
    /// </summary>
    /// <param name="str">The string to convert to a PixelsMeasure object.</param>
    /// <returns>The PixelsMeasure object represented by the string, or null if the string is null.</returns>
    public override object? ConvertFromString(string? str) => str != null ? new Pixels(str) : null;

  }

  static Pixels()
  {
    ObjectToStringConverter.RegisterConverter(typeof(Pixels), new PixelsTypeToStringConverter());
  }

  /// <summary>
  /// Gets or sets the value represented as a 32-bit unsigned integer.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public readonly UInt32 Value;

  #region Constructors
  /// <summary>
  /// Default constructor. Creates an empty instance.
  /// </summary>
  public Pixels()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref = "Pixels"/> from a string value.
  /// </summary>
  /// <param name = "str">The string value to parse.
  /// </param>
  public Pixels(string str)
  {
    Value = UInt32.Parse(str);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref = "Pixels"/> from a 64-bit signed integer value.
  /// </summary>
  /// <param name = "value">The value in Pixels.</param>
  public Pixels(Int64 value)
  {
    Value = (UInt32)System.Math.Max(value, 0); // Ensure non-negative value
  }

  /// <summary>
  /// Initializes a new instance of the <see cref = "Pixels"/> from a UInt32 value.
  /// </summary>
  /// <param name = "value">The value in Pixels.</param>
  public Pixels(UInt32 value)
  {
    Value = value;
  }


  /// <summary>
  /// Initializes a new instance of the <see cref = "Pixels"/> from a UInt64 value.
  /// </summary>
  /// <param name = "value">The value in Pixels.</param>
  public Pixels(UInt64 value)
  {
    Value = (UInt32)Math.Min(value, UInt32.MaxValue);
  }
  /// <summary>
  /// Initializes a new instance of the <see cref = "Pixels"/> from a Decimal value.
  /// </summary>
  /// <param name = "value">The value in Pixels.</param>
  public Pixels(Decimal value)
  {
    Value = (UInt32)value;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref = "Pixels"/> from a Double value.
  /// </summary>
  /// <param name = "value">The value in Pixels.</param>
  public Pixels(Double value)
  {
    Value = (UInt32)value;
  }

  #endregion

  #region string conversion

  /// <summary>
  /// Returns a string that represents the current table width unit in a human-readable format.
  /// </summary>
  public override string ToString()
  {
    return Value.ToString();
  }

  /// <summary>
  /// Converts the current length measure to its string representation using the specified format provider.
  /// This allows for culture-specific formatting of the output string, such as using different decimal separators
  /// based on the culture settings provided by the formatProvider.
  /// If the formatProvider is null, the method should use invariant culture's formatting conventions.
  /// </summary>
  /// <param name = "formatProvider">An object that supplies culture-specific formatting information. If null, invariant culture's formatting conventions are used.</param>
  /// <returns>A string representation of the current length measure, formatted according to the specified format provider.</returns>
  public string ToString(IFormatProvider? formatProvider)
  {
    return Value.ToString(formatProvider);
  }

  /// <summary>
  /// Converts the current length measure to its string representation using the specified format string and format provider.
  /// The format string can specify how the numeric value should be formatted (e.g., number of decimal places, unit symbols)
  /// while the format provider allows for culture-specific formatting.
  /// If the format string is null or empty, a default numeric format should be used.
  /// If the format provider is null, invariant culture's formatting conventions should be applied.
  /// </summary>
  /// <param name = "format">A standard or custom numeric format string. If null or empty, a default numeric format is used.</param>
  /// <param name = "formatProvider">An object that supplies culture-specific formatting information.
  /// If null, invariant culture's formatting conventions are used.</param>
  /// <returns>A string representation of the current length measure,
  /// formatted according to the specified format string and format provider.</returns>
  public string ToString(string? format, IFormatProvider? formatProvider)
  {
    return Value.ToString(format, formatProvider);
  }

  /// <summary>
  /// Converts the current instance to its string representation using the specified format string.
  /// </summary>
  /// <remarks>If the format string is not recognized or is invalid, a FormatException may be thrown. Supported
  /// format strings may include both standard and custom formats, depending on the implementation.</remarks>
  /// <param name = "format">A format string that defines how the value should be represented.
  /// If null, a default format is used.</param>
  /// <returns>A string representation of the current instance, formatted according to the specified format string.</returns>
  public string ToString(string? format)
  {
    return Value.ToString(format);
  }

  #endregion

  #region Parsing Methods
  /// <summary>
  /// Parses a string representation of a length measure and returns the corresponding ILengthMeasure instance.
  /// </summary>
  /// <remarks>If the input string does not conform to a valid length measure format, an exception may be
  /// thrown.</remarks>
  /// <param name = "value">The string that represents the length measure to parse. The value must be in a format recognized by the parser.</param>
  /// <returns>An instance of ILengthMeasure that represents the parsed length measure.</returns>
  public static Pixels Parse(string value) => new Pixels(value);
  /// <summary>
  /// Attempts to parse the specified string representation of a length measure and returns a value that indicates
  /// whether the parsing succeeded.
  /// </summary>
  /// <remarks>This method does not throw an exception if parsing fails. Instead, it returns <see 
  ///langword="false"/> and sets <paramref name = "result"/> to <see langword="null"/>.</remarks>
  /// <param name = "value">The string representation of the length measure to parse.</param>
  /// <param name = "result">When this method returns, contains the parsed length measure if the parsing succeeded; otherwise, <see 
  ///langword="null"/>.</param>
  /// <returns><see langword="true"/> if the string was parsed successfully; otherwise, <see langword="false"/>.</returns>
  public static bool TryParse(string value, out Pixels? result)
  {
    if (UInt32.TryParse(value, out var parsedValue))
    {
      result = new Pixels(parsedValue);
      return true;
    }
    result = null;
    return false;
  }

  #endregion

  #region Implicit Conversions
  /// <summary>
  /// Implicitly converts a string to a <see cref = "Pixels"/> value.
  /// </summary>
  /// <param name = "value">The string to convert.</param>
  /// <returns>A <see cref = "Pixels"/> value parsed from the string.</returns>
  public static implicit operator Pixels(string value)
  {
    return new Pixels(value);
  }

  /// <summary>
  /// Implicitly converts a <see cref = "Pixels"/> value to a string.
  /// </summary>
  /// <param name = "value">The <see cref = "Pixels"/> value to convert.</param>
  /// <returns>A string representation of the Pixels value.</returns>
  public static implicit operator string(Pixels value)
  {
    return value.ToString();
  }

  /// <summary>
  /// Implicitly converts a 32-bit signed integer to a <see cref = "Pixels"/> value.
  /// </summary>
  /// <param name = "value">The 32-bit signed integer to convert.</param>
  /// <returns>A <see cref = "Pixels"/> value representing the integer.</returns>
  public static implicit operator Pixels(Int32 value)
  {
    return new Pixels(value);
  }

  /// <summary>
  /// Implicitly converts a Pixels value to 32-bit nsigned value
  /// </summary>
  /// <param name="value">The Pixels value to convert.</param>
  public static implicit operator Int32(Pixels value)
  {
    return Convert.ToInt32(value.Value);
  }

  /// <summary>
  /// Implicitly converts a 32-bit unsigned integer to a <see cref = "Pixels"/> value.
  /// </summary>
  /// <param name = "value">The 32-bit unsigned integer to convert.</param>
  /// <returns>A <see cref = "Pixels"/> value representing the integer.</returns>
  public static implicit operator Pixels(UInt32 value)
  {
    return new Pixels(value);
  }

  /// <summary>
  /// Implicitly converts a Pixels value to 32-bit unsigned value
  /// </summary>
  /// <param name="value">The Pixels value to convert.</param>
  public static implicit operator UInt32(Pixels value)
  {
    return value.Value;
  }

  /// <summary>
  /// Implicitly converts a 64-bit signed integer to a <see cref = "Pixels"/> value.
  /// </summary>
  /// <param name = "value">The 64-bit signed integer to convert.</param>
  /// <returns>A <see cref = "Pixels"/> value representing the integer.</returns>
  public static implicit operator Pixels(Int64 value)
  {
    return new Pixels(value);
  }

  /// <summary>
  /// Implicitly converts a Pixels value to 64-bit unsigned value
  /// </summary>
  /// <param name="value">The Pixels value to convert.</param>
  public static implicit operator UInt64(Pixels value)
  {
    return value.Value;
  }

  /// <summary>
  /// Implicitly converts a double-precision floating-point number to a Pixels instance.
  /// </summary>
  /// <remarks>This conversion allows for seamless integration of double values into contexts where Pixels are
  /// required, facilitating operations that involve measurements in Pixels.</remarks>
  /// <param name = "value">The value to convert, representing a measurement in Pixels.</param>
  public static implicit operator Pixels(Double value)
  {
    return new Pixels(value);
  }

  #endregion

  #region IComparable and IEquatable Implementations
  /// <summary>
  /// Compares this instance to a specified <see cref = "Pixels"/> object and returns an indication of their relative values.
  /// </summary>
  /// <param name = "other">A <see cref = "Pixels"/> object to compare.</param>
  /// <returns>
  /// A signed number indicating the relative values of this instance and <paramref name = "other"/>.
  /// Less than zero if this instance is less than <paramref name = "other"/>;
  /// zero if this instance equals <paramref name = "other"/>;
  /// greater than zero if this instance is greater than <paramref name = "other"/>.
  /// </returns>
  public int CompareTo(Pixels? other)
  {
    if (other == null)
      throw new ArgumentNullException(nameof(other), "Cannot compare to null.");
    return Value.CompareTo(other.Value);
  }

  /// <summary>
  /// Returns the hash code for this instance.
  /// </summary>
  /// <returns>A 32-bit signed integer hash code.</returns>
  public override int GetHashCode()
  {
    // ReSharper disable once BaseObjectGetHashCodeCallInGetHashCode
    return Value.GetHashCode();
  }

  /// <summary>
  /// Indicates whether the current object is equal to another object of the same type.
  /// </summary>
  /// <param name = "other">An object to compare with this object.</param>
  /// <returns><see langword="true"/> if the current object is equal to the <paramref name = "other"/> parameter; otherwise, <see langword="false"/>.</returns>
  public bool Equals(Pixels? other)
  {
    if (other == null)
      return false;
    return Value.Equals(other.Value);
  }

  /// <summary>
  /// Determines whether the specified object is equal to the current Pixels instance.
  /// </summary>
  /// <remarks>This method supports value comparison for Pixels instances. It returns false if the provided
  /// object is not a Pixels instance.</remarks>
  /// <param name = "obj">The object to compare with the current instance. This parameter can be null.</param>
  /// <returns>true if the specified object is a Pixels instance equal to the current instance; otherwise, false.</returns>
  public override bool Equals(object? obj)
  {
    if (obj is Pixels Pixels)
      return Equals(Pixels);
    return false;
  }

  #endregion

}