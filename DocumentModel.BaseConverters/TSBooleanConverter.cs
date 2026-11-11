namespace DocumentModel.OpenXml;

/// <summary>
/// Translates between the tri-state <see cref="TSBoolean"/> model value and supported Open XML representations.
/// </summary>
public static class TSBooleanConverter
{
  private static readonly ConversionMethodInfo[] supportedConversions =
  [
    new(typeof(TSBoolean), typeof(DX.TrueFalseBlankValue), nameof(ConvertFromTrueFalseBlankValue), nameof(ConvertToTrueFalseBlankValue)),
    new(typeof(TSBoolean), typeof(DXW.OnOffType), nameof(ConvertFromOnOffType), nameof(ConvertToOnOffType)),
    new(typeof(TSBoolean), typeof(DXM.OnOffType), nameof(ConvertFromMathOnOffType), nameof(ConvertToMathOnOffType)),
    new(typeof(TSBoolean), typeof(string), nameof(TSBooleanFromString), nameof(TSBooleanToString))
  ];

  
  

  /// <summary>
  /// Initializes the conversion maps for <see cref="TSBooleanConverter"/>.
  /// </summary>
  static TSBooleanConverter()
  {
    BaseConverter.RegisterConversionMethods(typeof(TSBooleanConverter), supportedConversions);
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
    if (value.Equals(TSBoolean.Undefined))
      return new DX.TrueFalseBlankValue();

    return DX.TrueFalseBlankValue.FromBoolean(value.Equals(TSBoolean.True));
  }

  #endregion

  #region DXW.OnOffType conversion.

  /// <summary>
  /// Retrieves a boolean value from the specified DXW.OnOffType element.
  /// </summary>
  /// <param name="openXmlElement">The OnOffType element to check.</param>
  /// <returns>The boolean value, true if element exists but value is null.</returns>
  private static TSBoolean? ConvertFromOnOffType(DXW.OnOffType? openXmlElement)
  {
    if (openXmlElement == null) return null;

    if (openXmlElement.Val?.HasValue == true)
      return openXmlElement.Val!.Value ? TSBoolean.True : TSBoolean.False;
    return TSBoolean.Undefined;
  }

  /// <summary>
  /// Creates a new instance of the specified DXW.OnOffType and sets its value to the provided Boolean value.
  /// </summary>
  /// <param name="value">The Boolean value to create the OnOffType element. If <see langword="null"/>, the method returns <see
  /// langword="null"/>.</param>
  /// <param name="targetType">The type of OnOffType to instantiate. Must be a type derived from DXW.OnOffType.</param>
  /// <returns>A new instance of the specified OnOffType with its value set to <paramref name="value"/>; or <see
  /// langword="null"/> if <paramref name="value"/> is <see langword="null"/>.</returns>
  private static DXW.OnOffType? ConvertToOnOffType(TSBoolean? value, Type targetType)
  {
    if (value == null) return null;
    if (targetType.GetConstructor([typeof(Boolean)]) != null)
      return (DXW.OnOffType)Activator.CreateInstance(targetType, value)!;

    var element = (DXW.OnOffType)Activator.CreateInstance(targetType)!;
    if (value.Equals(TSBoolean.False))
      element.SetAttribute(new DX.OpenXmlAttribute("w", "val", "http://schemas.openxmlformats.org/wordprocessingml/2006/main", "0"));
    else
    if (value.Equals(TSBoolean.True))
      element.SetAttribute(new DX.OpenXmlAttribute("w", "val", "http://schemas.openxmlformats.org/wordprocessingml/2006/main", "1"));
    return element;
  }

  #endregion

  #region DXM.OnOffType conversion.

  /// <summary>
  /// Converts a <see cref="DXM.OnOffType"/> into its <see cref="TSBoolean"/> counterpart, preserving the blank state.
  /// </summary>
  /// <param name="openXmlElement">The DXM.OnOffType element to interpret.</param>
  /// <returns>The equivalent <see cref="TSBoolean"/> value.</returns>
  public static TSBoolean? ConvertFromMathOnOffType(DXM.OnOffType? openXmlElement)
  {
    if (openXmlElement == null) return null;

    var enumVal = openXmlElement.Val?.Value;
    if (enumVal == null)
      return TSBoolean.Undefined;
    if (enumVal == DXM.BooleanValues.True || enumVal == DXM.BooleanValues.One || enumVal == DXM.BooleanValues.On)
      return TSBoolean.True;
    if (enumVal == DXM.BooleanValues.False || enumVal == DXM.BooleanValues.Zero || enumVal == DXM.BooleanValues.Off)
      return TSBoolean.False;

    throw new InvalidOperationException("Unknown OnOffType value.");
  }

  /// <summary>
  /// Creates a <see cref="DXM.OnOffType"/> that mirrors the supplied <see cref="TSBoolean"/> state.
  /// </summary>
  /// <param name="value">The tri-state value to serialize.</param>
  /// <param name="targetType">The type of OnOffType to instantiate. Must be a type derived from DXM.OnOffType.</param>
  /// <returns>A new instance of the specified OnOffType with its value set to <paramref name="value"/>.</returns>
  private static DXM.OnOffType? ConvertToMathOnOffType(TSBoolean? value, Type targetType)
  {
    if (value == null) return null;
    if (targetType.GetConstructor([typeof(Boolean)]) != null)
      return (DXM.OnOffType)Activator.CreateInstance(targetType, value)!;

    var element = (DXM.OnOffType)Activator.CreateInstance(targetType)!;
    if (value.Equals(TSBoolean.False))
      element.Val = DXM.BooleanValues.Zero;
    else if (value.Equals(TSBoolean.True))
      element.Val = DXM.BooleanValues.One;
    return element;
  }

  #endregion

  #region String conversion.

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
    if (value.Equals(TSBoolean.True))
      return "true";
    if (value.Equals(TSBoolean.False))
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
  /// <returns>The converted object suitable for the specified target type.</returns>
  public static object? ConvertTo(TSBoolean? value, Type targetType)
  {
    return BaseConverter.ConvertTo(value, targetType);
  }

  /// <summary>
  /// Converts the specified value to a <see cref="TSBoolean"/> instance, if a supported conversion exists. 
  /// </summary>
  /// <param name="value">The value to convert to <see cref="TSBoolean"/>. Can be <see langword="null"/>.</param>
  /// <returns>A <see cref="TSBoolean"/> representation of the specified value, or <see langword="null"/> if <paramref
  /// name="value"/> is <see langword="null"/>.</returns>
  public static TSBoolean? ConvertFrom(object? value)
  {
    return (TSBoolean?)BaseConverter.ConvertFrom(value, typeof(TSBoolean));
  }

  #endregion
}
