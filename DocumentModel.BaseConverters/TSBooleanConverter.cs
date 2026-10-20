namespace DocumentModel.OpenXml;

/// <summary>
/// Translates between the tri-state <see cref="TSBoolean"/> model value and supported Open XML representations.
/// </summary>
public static class TSBooleanConverter
{
  private static readonly ConversionMethodInfo[] supportedConversions =
  [
    new(typeof(TSBoolean), typeof(DX.TrueFalseBlankValue), nameof(ConvertFromTrueFalseBlankValue), nameof(ConvertToTrueFalseBlankValue)),
    new(typeof(TSBoolean), typeof(string), nameof(TSBooleanFromString), nameof(TSBooleanToString))
  ];

  internal static readonly ConversionToMap ConversionToMap = new();
  internal static readonly ConversionFromMap ConversionFromMap = new();

  /// <summary>
  /// Initializes the conversion maps for <see cref="TSBooleanConverter"/>.
  /// </summary>
  static TSBooleanConverter()
  {
    BaseConverter.RegisterConversionMethods(typeof(TSBooleanConverter), supportedConversions, ConversionToMap, ConversionFromMap);
  }

  #region TrueFalseBlankValue conversion.

  /// <summary>
  /// Converts a <see cref="DX.TrueFalseBlankValue"/> into its <see cref="TSBoolean"/> counterpart, preserving the blank state.
  /// </summary>
  /// <param name="value">The Open XML three-state value to interpret.</param>
  /// <returns>The equivalent <see cref="TSBoolean"/> value.</returns>
  public static TSBoolean ConvertFromTrueFalseBlankValue(DX.TrueFalseBlankValue value)
  {
    if (!value.HasValue || value=="") return TSBoolean.Undefined;

    return DX.TrueFalseBlankValue.ToBoolean(value) ? TSBoolean.True : TSBoolean.False;
  }

  /// <summary>
  /// Creates a <see cref="DX.TrueFalseBlankValue"/> that mirrors the supplied <see cref="TSBoolean"/> state.
  /// </summary>
  /// <param name="value">The tri-state value to serialize.</param>
  /// <returns>A new <see cref="DX.TrueFalseBlankValue"/> instance representing the same logical state.</returns>
  public static DX.TrueFalseBlankValue? ConvertToTrueFalseBlankValue(TSBoolean value)
  {
    if (value == TSBoolean.Undefined)
      return new DX.TrueFalseBlankValue();

    return DX.TrueFalseBlankValue.FromBoolean(value == TSBoolean.True);
  }

  #endregion

  #region string conversion.

  /// <summary>
  /// Parses textual representations of a tri-state boolean (true/false/blank) into <see cref="TSBoolean"/>.
  /// </summary>
  /// <param name="value">The string to interpret. Null or unrecognized text yields <see cref="TSBoolean.Undefined"/>.</param>
  /// <returns>The parsed <see cref="TSBoolean"/> value.</returns>
  public static TSBoolean TSBooleanFromString(string? value)
  {
    if (value == null)
      return TSBoolean.Undefined;

    value = value.ToLower();
    if (value == "true" || value == "1")
      return TSBoolean.True;
    if (value == "false" || value == "0")
      return TSBoolean.False;

    return TSBoolean.Undefined;
  }

  /// <summary>
  /// Serializes a <see cref="TSBoolean"/> into a human-readable token.
  /// </summary>
  /// <param name="value">The tri-state value to serialize.</param>
  /// <returns>"true", "false", or "blank" according to <paramref name="value"/>.</returns>
  public static string TSBooleanToString(TSBoolean value)
  {
    if (value == TSBoolean.True)
      return "true";
    if (value == TSBoolean.False)
      return "false";

    return "blank";
  }

  #endregion

  #region Generic OpenXml three-state boolean converter

  /// <summary>
  /// Converts the specified <see cref="TSBoolean"/> value to the specified target type, if a supported conversion exists.
  /// </summary>
  /// <param name="value">The tri-state source value.</param>
  /// <param name="targetType">The desired Open XML target type.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string suppressed in the target element</param>
  /// <returns>The converted object suitable for the specified target type.</returns>
  public static object? ConvertTo(TSBoolean? value, Type targetType, string? openXmlDefaultValue = null)
  {
    return BaseConverter.ConvertTo(value, targetType, ConversionToMap, openXmlDefaultValue);
  }

  /// <summary>
  /// Converts the specified value to a <see cref="TSBoolean"/> instance, if a supported conversion exists. 
  /// </summary>
  /// <param name="value">The value to convert to <see cref="TSBoolean"/>. Can be <see langword="null"/>.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>A <see cref="TSBoolean"/> representation of the specified value, or <see langword="null"/> if <paramref
  /// name="value"/> is <see langword="null"/>.</returns>
  public static TSBoolean? ConvertFrom(object? value, string? openXmlDefaultValue = null)
  {
    return (TSBoolean?)BaseConverter.ConvertFrom(value, typeof(TSBoolean), ConversionFromMap, openXmlDefaultValue);
  }

  #endregion
}
