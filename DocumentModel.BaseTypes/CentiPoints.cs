namespace DocumentModel;

/// <summary>
/// Represents a measure values in hundredths of a point (CentiPoints).
/// A hundredth of a point is defined as 1/7200 of an inch, commonly used for fine-grained typography adjustments.
/// Supports conversions to/from millimeters, centimeters, inches, and points.
/// </summary>
/// <remarks>
/// Hundredths of a point provide finer precision than points for typographic measurements in desktop publishing and word processing.
/// This supports implicit conversions to/from various integer types and string representations with unit suffixes.
/// Note: 1 hundredth-point = 0.01 points = 1/7200 inch.
/// </remarks>
[DataContract]
[JsonConverter(typeof(CentiPointsJsonConverter))]
public partial class CentiPoints : Points
{
  /// <summary>
  /// Override the scale factor for the CentiPoints measurement. A scale of 100 means that the value is in hundredths of a point.
  /// </summary>
  protected override int Scale => 100;

  #region Constructors

  /// <summary>
  /// Default constructor. Creates an empty instance.
  /// </summary>
  public CentiPoints()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CentiPoints"/> from a string value.
  /// </summary>
  /// <param name="str">The string value to parse. Can include optional unit suffixes: "mm" (millimeters), "cm" (centimeters), "pt" (points), or "in" (inches).</param>
  /// <remarks>
  /// <para>Supported formats:</para>
  /// <list type="bullet">
  /// <item><description>"100" - interpreted as hundredths of a point</description></item>
  /// <item><description>"10mm" - millimeters</description></item>
  /// <item><description>"1cm" - centimeters</description></item>
  /// <item><description>"12pt" - points</description></item>
  /// <item><description>"1in" - inches</description></item>
  /// </list>
  /// <para>Commas in the input string are replaced with periods before parsing to ensure decimal separator consistency.</para>
  /// </remarks>
  public CentiPoints(string str)
  {
    Init(str);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CentiPoints"/> from an Int64 value.
  /// </summary>
  /// <param name="value">The value in CentiPoints.</param>
  public CentiPoints(Int64 value)
  {
    Init(value);
  }
  /// <summary>
  /// Initializes a new instance of the <see cref="CentiPoints"/> from a UInt64 value.
  /// </summary>
  /// <param name="value">The value in CentiPoints.</param>
  public CentiPoints(UInt64 value)
  {
    Init(value);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CentiPoints"/> from a 64-bit floating-point value.
  /// </summary>
  /// <param name="value">The value in half-points.</param>
  public CentiPoints(Double value)
  {
    Init(value);
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CentiPoints"/> from a 128-bit decimal value.
  /// </summary>
  /// <param name="value">The value in half-points.</param>
  public CentiPoints(Decimal value)
  {
    Init(value);
  }
  #endregion

  #region Static Factory Methods

  /// <summary>
  /// Creates an instance of an <see cref="CentiPoints"/> that represents the specified value in twips.
  /// </summary>
  public new static CentiPoints FromTwips(double twips) => new CentiPoints($"{twips}tw");

  /// <summary>
  /// Creates an instance of an <see cref="CentiPoints"/> that represents the specified value in points.
  /// </summary>
  public new static CentiPoints FromPT(double points) => new CentiPoints($"{points}pt");

  /// <summary>
  /// Creates a new instance of an object that represents a length specified in millimeters.
  /// </summary>
  public new static CentiPoints FromMM(double millimeters) => new CentiPoints($"{millimeters}mm");

  /// <summary>
  /// Creates a new instance of an object that implements the ILengthMeasure interface from a specified length in
  /// centimeters.
  /// </summary>
  public new static CentiPoints FromCM(double centimeters) => new CentiPoints($"{centimeters}cm");

  /// <summary>
  /// Creates a new instance of an object that implements the ILengthMeasure interface from a specified length in inches.
  /// </summary>
  public new static CentiPoints FromInch(double inches) => new CentiPoints($"{inches}in");

  /// <summary>
  /// Parses a string representation of a length measure and returns the corresponding ILengthMeasure instance.
  /// </summary>
  /// <remarks>If the input string does not conform to a valid length measure format, an exception may be
  /// thrown.</remarks>
  /// <param name="str">The string that represents the length measure to parse. The value must be in a format recognized by the parser.</param>
  /// <returns>An instance of ILengthMeasure that represents the parsed length measure.</returns>
  public new static CentiPoints Parse(string str) => new CentiPoints(str);

  /// <summary>
  /// Converts a length value from the specified unit to an equivalent length measure.
  /// </summary>
  /// <remarks>Use this method to create an ILengthMeasure instance from a raw numeric value and its associated
  /// unit. Ensure that the provided unit is valid to avoid conversion errors.</remarks>
  /// <param name="value">The numeric value representing the length to convert.</param>
  /// <param name="unit">The unit of the input length value, specified as a member of the MeasureUnit enumeration.</param>
  /// <returns>An object that represents the converted length value as an ILengthMeasure.</returns>
  public new static CentiPoints ConvertFrom(double value, MeasureUnit unit) => unit switch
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
  public static bool TryParse(string str, out CentiPoints? result)
  {
    result = new CentiPoints();
    return result.TryInit(str);
  }

  #endregion

  #region Implicit Conversions

  /// <summary>
  /// Implicitly converts a string to a <see cref="CentiPoints"/> value.
  /// </summary>
  /// <param name="value">The string to convert.</param>
  /// <returns>A <see cref="CentiPoints"/> value parsed from the string.</returns>
  public static implicit operator CentiPoints(string value)
  {
    return new CentiPoints(value);
  }

  /// <summary>
  /// Implicitly converts a <see cref="CentiPoints"/> value to a string.
  /// </summary>
  /// <param name="value">The <see cref="CentiPoints"/> value to convert.</param>
  /// <returns>A string representation of the CentiPoints value.</returns>
  public static implicit operator string?(CentiPoints value)
  {
    return value.ToString();
  }

  /// <summary>
  /// Implicitly converts a 32-bit signed integer to a <see cref="CentiPoints"/> value.
  /// </summary>
  /// <param name="value">The 32-bit signed integer to convert.</param>
  /// <returns>A <see cref="CentiPoints"/> value representing the integer.</returns>
  public static implicit operator CentiPoints(Int32 value)
  {
    return new CentiPoints(value);
  }

  /// <summary>
  /// Implicitly converts a 64-bit signed integer to a <see cref="CentiPoints"/> value.
  /// </summary>
  /// <param name="value">The 64-bit signed integer to convert.</param>
  /// <returns>A <see cref="CentiPoints"/> value representing the integer.</returns>
  public static implicit operator CentiPoints(Int64 value)
  {
    return new CentiPoints(value);
  }

  /// <summary>
  /// Implicitly converts a double-precision floating-point number to a CentiPoints instance.
  /// </summary>
  /// <remarks>This conversion allows for seamless integration of double values into contexts where CentiPoints are
  /// required, facilitating operations that involve measurements in CentiPoints.</remarks>
  /// <param name="value">The value to convert, representing a measurement in CentiPoints.</param>
  public static implicit operator CentiPoints(Double value)
  {
    return new CentiPoints(value);
  }

  #endregion
}
