namespace DocumentModel.OpenXml;

/// <summary>
/// Provides helper methods for converting Single values to and from OpenXml.
/// </summary>
public static class SingleConverter
{
  private static readonly ConversionMethodInfo[] supportedConversions =
  [
    new(typeof(Single), typeof(DX.SingleValue), nameof(ConvertFromSingleValue), nameof(ConvertToSingleValue)),
    new(typeof(Single), typeof(DX.StringValue), nameof(ConvertFromStringValue), nameof(ConvertToStringValue)),
    new(typeof(Single), typeof(DX.OpenXmlLeafTextElement), nameof(ConvertFromOpenXmlLeafTextElement), nameof(ConvertToOpenXmlLeafTextElement)),
    new(typeof(Single), typeof(DX.OpenXmlLeafElement), nameof(ConvertFromOpenXmlLeafElement), nameof(ConvertToOpenXmlLeafElement)),
    new(typeof(Single), typeof(String), nameof(ConvertFromString), nameof(ConvertToString)),
  ];

  
  

  static SingleConverter()
  {
    BaseConverter.RegisterConversionMethods(typeof(SingleConverter), supportedConversions);
  }

  #region SingleValue conversion methods

  /// <summary>
  /// Retrieves the value of a SingleValue as a nullable Single.
  /// </summary>
  /// <param name="element">The SingleValue to convert.</param>
  /// <returns>The Single value or null if the element is null.</returns>
  public static Single? ConvertFromSingleValue(DX.SingleValue element)
  {
    return element.Value;
  }

  /// <summary>
  /// Creates a SingleValue from a nullable Single.
  /// </summary>
  /// <param name="value">The Single value.</param>
  /// <returns>A new SingleValue containing the Single, or null if the input Single is null.</returns>
  public static DX.SingleValue? ConvertToSingleValue(Single? value)
  {
    if (value == null) return null;

    return new DX.SingleValue { Value = (Single)value };
  }

  #endregion

  #region StringValue conversion methods

  /// <summary>
  /// Retrieves the value of a SingleValue as a nullable Single.
  /// </summary>
  /// <param name="element">The SingleValue to convert.</param>
  /// <returns>The Single value or null if the element is null.</returns>
  public static Single? ConvertFromStringValue(DX.StringValue? element)
  {
    if (element == null) return null;
    if (element.Value == null) return null;

    return Single.Parse(element.Value, CultureInfo.InvariantCulture);
  }

  /// <summary>
  /// Creates a SingleValue from a nullable Single.
  /// </summary>
  /// <param name="value">The Single value.</param>
  /// <returns>A new SingleValue containing the Single, or null if the input Single is null.</returns>
  public static DX.StringValue? ConvertToStringValue(Single? value)
  {
    if (value == null) return null;

    return new DX.StringValue { Value = ((Single)value).ToString(CultureInfo.InvariantCulture) };
  }

  #endregion

  #region String conversion.

  /// <summary>
  /// Converts the specified string representation of a number to its single equivalent.
  /// </summary>
  /// <param name="value">The string to convert. The string may be null or contain a valid single representation.</param>
  /// <returns>A single equivalent to the number contained in the input string, or null if the input is null or
  /// not a valid single.</returns>
  private static Single? ConvertFromString(string? value)
  {
    if (value == null) return null;
    if (!Single.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var result))
      return null;

    return result;
  }

  /// <summary>
  /// Converts a nullable single value to its string representation.
  /// </summary>
  /// <param name="value">The nullable single value to convert. If null, the method returns null.</param>
  /// <returns>A string representation of the specified value, or null if the value is null.</returns>
  private static String? ConvertToString(Single? value)
  {
    if (value == null) return null;

    var text = ((Single)value).ToString(CultureInfo.InvariantCulture);
    return text;
  }

  #endregion

  #region OpenXmlLeafTextElement conversion methods

  /// <summary>
  /// Retrieves the text content from an OpenXmlLeafTextElement.
  /// </summary>
  /// <param name="element">The OpenXmlLeafTextElement.</param>
  /// <returns>The text content of the element, or null if the element is null.</returns>
  public static Single? ConvertFromOpenXmlLeafTextElement(DX.OpenXmlLeafTextElement? element)
  {
    if (element == null) return null;
    if (element.Text == "") return null;

    return Single.Parse(element.Text, CultureInfo.InvariantCulture);
  }

  /// <summary>
  /// Creates an OpenXmlLeafTextElement and sets its value or text property.
  /// </summary>
  /// <param name="value">The Single value to set.</param>
  /// <param name="targetType">The target type for the created target instance. Must be a subclass of OpenXmlLeafTextElement.</param>
  /// <returns>A new instance of the specified OpenXml element type with the value set.</returns>
  public static DX.OpenXmlLeafTextElement? ConvertToOpenXmlLeafTextElement(Single? value, Type targetType)
  {
    if (value == null) return null;

    var element = (DX.OpenXmlLeafTextElement)Activator.CreateInstance(targetType)!;
    element.Text = ((Single)value).ToString(CultureInfo.InvariantCulture);
    return element;
  }

  #endregion

  #region OpenXmlLeafElement conversion methods

  /// <summary>
  /// Retrieves the text content from an OpenXmlLeafElement.
  /// </summary>
  /// <param name="element">The OpenXmlLeafElement.</param>
  /// <param name="defaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>The text content of the element, or null if the element is null.</returns>
  public static Single? ConvertFromOpenXmlLeafElement(DX.OpenXmlLeafElement? element, string? defaultValue)
  {
    if (element == null) return null;

    var valProperty = element.GetType().GetProperty("Val");
    if (valProperty == null)
      throw new InvalidOperationException($"Property 'Val' not found on {element.GetType().Name}");

    var value = valProperty.GetValue(element);
    if (value == null) return null;

    if (value is DX.SingleValue singleValue)
      return singleValue.Value;

    return ConvertFrom(value, defaultValue);
  }

  /// <summary>
  /// Creates an OpenXmlLeafElement and sets its value or text property.
  /// </summary>
  /// <param name="value">The Single value to set.</param>
  /// <param name="targetType">The target type for the created target instance. Must be a subclass of OpenXmlLeafElement.</param>
  /// <param name="defaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>A new instance of the specified OpenXml element type with the value set.</returns>
  public static DX.OpenXmlLeafElement? ConvertToOpenXmlLeafElement(Single? value, Type targetType, string? defaultValue)
  {
    if (value == null) return null;

    var element = (DX.OpenXmlLeafElement)Activator.CreateInstance(targetType)!;
    var valProperty = element.GetType().GetProperty("Val");
    if (valProperty == null)
      throw new InvalidOperationException($"Property 'Val' not found on {element.GetType().Name}");

    valProperty.SetValue(element, new DX.SingleValue(value));
    return element;
  }

  #endregion

  #region Generic OpenXml conversion methods

  /// <summary>
  /// Converts a CLR Single into the requested Open XML type using the registered converter map.
  /// </summary>
  /// <param name="value">ISource Single to translate.</param>
  /// <param name="targetType">Destination Open XML type.</param>
  /// <param name="defaultValue">Default OpenXmlValue string suppressed in the target element</param>
  /// <returns>The converted object instance.</returns>
  public static object? ConvertTo(Single? value, Type targetType, string? defaultValue = null)
  {
    return BaseConverter.ConvertTo(value, targetType, defaultValue);
  }

  /// <summary>
  /// Converts any registered Open XML instance back to a CLR Single.
  /// </summary>
  /// <param name="value">ISource Open XML object to convert.</param>
  /// <param name="defaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>The extracted Single representation.</returns>
  public static Single? ConvertFrom(object? value, string? defaultValue = null)
  {
    return (Single?)BaseConverter.ConvertFrom(value, typeof(Single), defaultValue);
  }

  #endregion
}
