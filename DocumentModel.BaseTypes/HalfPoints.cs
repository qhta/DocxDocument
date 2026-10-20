namespace DocumentModel;

/// <summary>
/// Represents a measure values in half-points (half of a typographic point).
/// A half-point is defined as 1/144 of an inch, commonly used for fine-grained typography adjustments.
/// Supports conversions to/from millimeters, centimeters, inches, and points.
/// </summary>
/// <remarks>
/// Half-points provide finer precision than points for typographic measurements in desktop publishing and word processing.
/// This supports implicit conversions to/from various integer types and string representations with unit suffixes.
/// Note: 1 half-point = 0.5 points = 1/144 inch.
/// </remarks>
[DataContract]
[JsonConverter(typeof(HalfPointsJsonConverter))]
public partial class HalfPoints : Points
{
  /// <summary>
  /// Override the scale factor for the HPS measurement. A scale of 2 means that the value is in half-points.
  /// </summary>
  protected override int Scale => 2;

  #region Constructors

  /// <summary>
  /// Default constructor. Creates an empty instance.
  /// </summary>
  public HalfPoints()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="HalfPoints"/> from a string value.
  /// </summary>
  /// <param name="str">The string value to parse. Can include optional unit suffixes: "mm" (millimeters), "cm" (centimeters), "pt" (points), or "in" (inches).</param>
  /// <remarks>
  /// <para>Supported formats:</para>
  /// <list type="bullet">
  /// <item><description>"100" - interpreted as half-points</description></item>
  /// <item><description>"10mm" - millimeters</description></item>
  /// <item><description>"1cm" - centimeters</description></item>
  /// <item><description>"12pt" - points</description></item>
  /// <item><description>"1in" - inches</description></item>
  /// </list>
  /// <para>Commas in the input string are replaced with periods before parsing to ensure decimal separator consistency.</para>
  /// </remarks>
  public HalfPoints(string str)
  {
    Init(str);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="HalfPoints"/> from an Int64 value.
  /// </summary>
  /// <param name="value">The value in HPS.</param>
  public HalfPoints(Int64 value)
  {
    Init(value);
  }
  /// <summary>
  /// Initializes a new instance of the <see cref="HalfPoints"/> from a UInt64 value.
  /// </summary>
  /// <param name="value">The value in HPS.</param>
  public HalfPoints(UInt64 value)
  {
    Init(value);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="HalfPoints"/> from a 64-bit floating-point value.
  /// </summary>
  /// <param name="value">The value in half-points.</param>
  public HalfPoints(Double value)
  {
    Init(value);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="HalfPoints"/> from a 128-bit decimal value.
  /// </summary>
  /// <param name="value">The value in half-points.</param>
  public HalfPoints(Decimal value)
  {
    Init(value);
  }
  #endregion

  #region Static Factory Methods

  /// <summary>
  /// Creates an instance of an <see cref="HalfPoints"/> that represents the specified value in twips.
  /// </summary>
  public new static HalfPoints FromTwips(double twips) => new HalfPoints($"{twips}tw");

  /// <summary>
  /// Creates an instance of an <see cref="HalfPoints"/> that represents the specified value in points.
  /// </summary>
  public new static HalfPoints FromPT(double points) => new HalfPoints($"{points}pt");

  /// <summary>
  /// Creates a new instance of an object that represents a length specified in millimeters.
  /// </summary>
  public new static HalfPoints FromMM(double millimeters) => new HalfPoints($"{millimeters}mm");

  /// <summary>
  /// Creates a new instance of an object that implements the ILengthMeasure interface from a specified length in
  /// centimeters.
  /// </summary>
  public new static HalfPoints FromCM(double centimeters) => new HalfPoints($"{centimeters}cm");

  /// <summary>
  /// Creates a new instance of an object that implements the ILengthMeasure interface from a specified length in inches.
  /// </summary>
  public new static HalfPoints FromInch(double inches) => new HalfPoints($"{inches}in");

  /// <summary>
  /// Parses a string representation of a length measure and returns the corresponding ILengthMeasure instance.
  /// </summary>
  /// <remarks>If the input string does not conform to a valid length measure format, an exception may be
  /// thrown.</remarks>
  /// <param name="str">The string that represents the length measure to parse. The value must be in a format recognized by the parser.</param>
  /// <returns>An instance of ILengthMeasure that represents the parsed length measure.</returns>
  public new static HalfPoints Parse(string str) => new HalfPoints(str);

  /// <summary>
  /// Converts a length value from the specified unit to an equivalent length measure.
  /// </summary>
  /// <remarks>Use this method to create an ILengthMeasure instance from a raw numeric value and its associated
  /// unit. Ensure that the provided unit is valid to avoid conversion errors.</remarks>
  /// <param name="value">The numeric value representing the length to convert.</param>
  /// <param name="unit">The unit of the input length value, specified as a member of the MeasureUnit enumeration.</param>
  /// <returns>An object that represents the converted length value as an ILengthMeasure.</returns>
  public new static HalfPoints ConvertFrom(double value, MeasureUnit unit) => unit switch
  {
    MeasureUnit.Twips => FromTwips(value),
    MeasureUnit.Points => FromPT(value),
    MeasureUnit.Millimeters => FromMM(value),
    MeasureUnit.Centimeters => FromCM(value),
    MeasureUnit.Inches => FromInch(value),
    _ => throw new ArgumentException($"Unsupported length unit: {unit}", nameof(unit))
  };

  #endregion

  #region Parsing Methods

  /// <summary>
  /// Attempts to parse the specified string representation of a length measure and returns a value that indicates
  /// whether the parsing succeeded.
  /// </summary>
  /// <remarks>This method does not throw an exception if parsing fails. Instead, it returns <see
  /// langword="false"/> and sets <paramref name="result"/> to <see langword="null"/>.</remarks>
  /// <param name="str">The string representation of the length measure to parse.</param>
  /// <param name="result">When this method returns, contains the parsed length measure if the parsing succeeded; otherwise, <see
  /// langword="null"/>.</param>
  /// <returns><see langword="true"/> if the string was parsed successfully; otherwise, <see langword="false"/>.</returns>
  public static bool TryParse(string str, out HalfPoints? result)
  {
    result = new HalfPoints();
    return result.TryInit(str);
  }

  #endregion

  #region Implicit Conversions

  /// <summary>
  /// Implicitly converts a string to a <see cref="HalfPoints"/> value.
  /// </summary>
  /// <param name="value">The string to convert.</param>
  /// <returns>A <see cref="HalfPoints"/> value parsed from the string.</returns>
  public static implicit operator HalfPoints(string value)
  {
    return new HalfPoints(value);
  }

  /// <summary>
  /// Implicitly converts a <see cref="HalfPoints"/> value to a string.
  /// </summary>
  /// <param name="value">The <see cref="HalfPoints"/> value to convert.</param>
  /// <returns>A string representation of the HPS value.</returns>
  public static implicit operator string?(HalfPoints value)
  {
    return value.ToString();
  }

  /// <summary>
  /// Implicitly converts a 32-bit signed integer to a <see cref="HalfPoints"/> value.
  /// </summary>
  /// <param name="value">The 32-bit signed integer to convert.</param>
  /// <returns>A <see cref="HalfPoints"/> value representing the integer.</returns>
  public static implicit operator HalfPoints(Int32 value)
  {
    return new HalfPoints(value);
  }

  /// <summary>
  /// Implicitly converts a 64-bit signed integer to a <see cref="HalfPoints"/> value.
  /// </summary>
  /// <param name="value">The 64-bit signed integer to convert.</param>
  /// <returns>A <see cref="HalfPoints"/> value representing the integer.</returns>
  public static implicit operator HalfPoints(Int64 value)
  {
    return new HalfPoints(value);
  }

  /// <summary>
  /// Implicitly converts a double-precision floating-point number to a HPS instance.
  /// </summary>
  /// <remarks>This conversion allows for seamless integration of double values into contexts where HPS are
  /// required, facilitating operations that involve measurements in HPS.</remarks>
  /// <param name="value">The value to convert, representing a measurement in HPS.</param>
  public static implicit operator HalfPoints(Double value)
  {
    return new HalfPoints(value);
  }

  #endregion
}
