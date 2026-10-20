namespace DocumentModel;

/// <summary>
/// Represents a measure values in typographic points.
/// A point is defined as 1/72 of an inch, commonly used for typography adjustments.
/// Supports conversions to/from millimeters, centimeters, inches, and points.
/// </summary>
/// <remarks>
/// IPoints provide finer precision than inches for typographic measurements in desktop publishing and word processing.
/// This supports implicit conversions to/from various integer types and string representations with unit suffixes.
/// Note: 1 point = 1/72 inch.
/// </remarks>
[DataContract]
[JsonConverter(typeof(PointsJsonConverter))]
public partial class Points : UniversalMeasure
{
  /// <summary>
  /// The scale factor for the PTS measurement. A scale of 1 means that the value is in points, while a scale of 2 would mean that the value is in half-points, and so on.
  /// </summary>
  protected virtual int Scale => 1;

  /// <summary>
  /// Defines the number of points in one inch.
  /// </summary>
  protected override decimal UnitsPerInch => 72 * Scale;

  #region Constructors

  /// <summary>
  /// Default constructor. Creates an empty instance.
  /// </summary>
  public Points()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="Points"/> from a string value.
  /// </summary>
  /// <param name="str">The string value to parse. Can include optional unit suffixes: "mm" (millimeters), "cm" (centimeters), "pt" (points), or "in" (inches).</param>
  /// <remarks>
  /// <para>Supported formats:</para>
  /// <list type="bullet">
  /// <item><description>"100" - interpreted as points</description></item>
  /// <item><description>"10mm" - millimeters</description></item>
  /// <item><description>"1cm" - centimeters</description></item>
  /// <item><description>"12pt" - points</description></item>
  /// <item><description>"1in" - inches</description></item>
  /// </list>
  /// <para>Commas in the input string are replaced with periods before parsing to ensure decimal separator consistency.</para>
  /// </remarks>
  public Points(string str)
  {
    Init(str);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="Points"/> from an Int64 value.
  /// </summary>
  /// <param name="value">The value in PTS.</param>
  public Points(Int64 value)
  {
    Init(value);
  }
  /// <summary>
  /// Initializes a new instance of the <see cref="Points"/> from a UInt64 value.
  /// </summary>
  /// <param name="value">The value in PTS.</param>
  public Points(UInt64 value)
  {
    Init(value);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="Points"/> from a 64-bit floating-point value.
  /// </summary>
  /// <param name="value">The value in half-points.</param>
  public Points(Double value)
  {
    Init(value);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="Points"/> from a 128-bit decimal value.
  /// </summary>
  /// <param name="value">The value in half-points.</param>
  public Points(Decimal value)
  {
    Init(value);
  }
  #endregion

  #region Static Factory Methods

  /// <summary>
  /// Creates an instance of an <see cref="Points"/> that represents the specified value in twips.
  /// </summary>
  public static Points FromTwips(double twips) => new Points($"{twips}tw");

  /// <summary>
  /// Creates an instance of an <see cref="Points"/> that represents the specified value in points.
  /// </summary>
  public static Points FromPT(double points) => new Points($"{points}pt");

  /// <summary>
  /// Creates a new instance of an object that represents a length specified in millimeters.
  /// </summary>
  public static Points FromMM(double millimeters) => new Points($"{millimeters}mm");

  /// <summary>
  /// Creates a new instance of an object that implements the ILengthMeasure interface from a specified length in
  /// centimeters.
  /// </summary>
  public static Points FromCM(double centimeters) => new Points($"{centimeters}cm");

  /// <summary>
  /// Creates a new instance of an object that implements the ILengthMeasure interface from a specified length in inches.
  /// </summary>
  public static Points FromInch(double inches) => new Points($"{inches}in");

  /// <summary>
  /// Parses a string representation of a length measure and returns the corresponding ILengthMeasure instance.
  /// </summary>
  /// <remarks>If the input string does not conform to a valid length measure format, an exception may be
  /// thrown.</remarks>
  /// <param name="str">The string that represents the length measure to parse. The value must be in a format recognized by the parser.</param>
  /// <returns>An instance of ILengthMeasure that represents the parsed length measure.</returns>
  public static Points Parse(string str) => new Points(str);

  /// <summary>
  /// Converts a length value from the specified unit to an equivalent length measure.
  /// </summary>
  /// <remarks>Use this method to create an ILengthMeasure instance from a raw numeric value and its associated
  /// unit. Ensure that the provided unit is valid to avoid conversion errors.</remarks>
  /// <param name="value">The numeric value representing the length to convert.</param>
  /// <param name="unit">The unit of the input length value, specified as a member of the MeasureUnit enumeration.</param>
  /// <returns>An object that represents the converted length value as an ILengthMeasure.</returns>
  public static Points ConvertFrom(double value, MeasureUnit unit) => unit switch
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
  public static bool TryParse(string str, out Points? result)
  {
    result = new Points();
    return result.TryInit(str);
  }

  #endregion

  #region Implicit Conversions

  /// <summary>
  /// Implicitly converts a string to a <see cref="Points"/> value.
  /// </summary>
  /// <param name="value">The string to convert.</param>
  /// <returns>A <see cref="Points"/> value parsed from the string.</returns>
  public static implicit operator Points(string value)
  {
    return new Points(value);
  }

  /// <summary>
  /// Implicitly converts a <see cref="Points"/> value to a string.
  /// </summary>
  /// <param name="value">The <see cref="Points"/> value to convert.</param>
  /// <returns>A string representation of the PTS value.</returns>
  public static implicit operator string(Points value)
  {
    return value.ToString();
  }

  /// <summary>
  /// Implicitly converts a 32-bit signed integer to a <see cref="Points"/> value.
  /// </summary>
  /// <param name="value">The 32-bit signed integer to convert.</param>
  /// <returns>A <see cref="Points"/> value representing the integer.</returns>
  public static implicit operator Points(Int32 value)
  {
    return new Points(value);
  }

  /// <summary>
  /// Implicitly converts a 64-bit signed integer to a <see cref="Points"/> value.
  /// </summary>
  /// <param name="value">The 64-bit signed integer to convert.</param>
  /// <returns>A <see cref="Points"/> value representing the integer.</returns>
  public static implicit operator Points(Int64 value)
  {
    return new Points(value);
  }

  /// <summary>
  /// Implicitly converts a double-precision floating-point number to a PTS instance.
  /// </summary>
  /// <remarks>This conversion allows for seamless integration of double values into contexts where PTS are
  /// required, facilitating operations that involve measurements in PTS.</remarks>
  /// <param name="value">The value to convert, representing a measurement in PTS.</param>
  public static implicit operator Points(Double value)
  {
    return new Points(value);
  }

  #endregion
}
