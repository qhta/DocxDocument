namespace DocumentModel.OpenXml;

/// <summary>
/// Provides helper methods for converting Double values to and from OpenXml.
/// </summary>
public static class DoubleConverter
{
  private static readonly ConversionMethodInfo[] supportedConversions =
  [
    new(typeof(Double), typeof(DX.DoubleValue), nameof(ConvertFromDoubleValue), nameof(ConvertToDoubleValue)),
    new(typeof(Double), typeof(DX.StringValue), nameof(ConvertFromStringValue), nameof(ConvertToStringValue)),
    new(typeof(Double), typeof(DX.OpenXmlLeafTextElement), nameof(ConvertFromOpenXmlLeafTextElement), nameof(ConvertToOpenXmlLeafTextElement)),
    new(typeof(Double), typeof(DX.OpenXmlLeafElement), nameof(ConvertFromOpenXmlLeafElement), nameof(ConvertToOpenXmlLeafElement)),
    new(typeof(Double), typeof(String), nameof(ConvertFromString), nameof(ConvertToString)),
  ];

  
  

  static DoubleConverter()
  {
    BaseConverter.RegisterConversionMethods(typeof(DoubleConverter), supportedConversions);
  }

  #region DoubleValue conversion methods

  /// <summary>
  /// Retrieves the value of a DoubleValue as a nullable Double.
  /// </summary>
  /// <param name="element">The DoubleValue to convert.</param>
  /// <returns>The Double value or null if the element is null.</returns>
  public static Double? ConvertFromDoubleValue(DX.DoubleValue element)
  {
    return element.Value;
  }

  /// <summary>
  /// Creates a DoubleValue from a nullable Double.
  /// </summary>
  /// <param name="value">The Double value.</param>
  /// <returns>A new DoubleValue containing the Double, or null if the input Double is null.</returns>
  public static DX.DoubleValue? ConvertToDoubleValue(Double? value)
  {
    if (value == null) return null;

    return new DX.DoubleValue { Value = (Double)value };
  }

  #endregion

  #region StringValue conversion methods

  /// <summary>
  /// Retrieves the value of a DoubleValue as a nullable Double.
  /// </summary>
  /// <param name="element">The DoubleValue to convert.</param>
  /// <returns>The Double value or null if the element is null.</returns>
  public static Double? ConvertFromStringValue(DX.StringValue? element)
  {
    if (element == null) return null;
    if (element.Value == null) return null;

    return Double.Parse(element.Value, CultureInfo.InvariantCulture);
  }

  /// <summary>
  /// Creates a DoubleValue from a nullable Double.
  /// </summary>
  /// <param name="value">The Double value.</param>
  /// <returns>A new DoubleValue containing the Double, or null if the input Double is null.</returns>
  public static DX.StringValue? ConvertToStringValue(Double? value)
  {
    if (value == null) return null;

    return new DX.StringValue { Value = ((Double)value).ToString(CultureInfo.InvariantCulture) };
  }

  #endregion

  #region String conversion.

  /// <summary>
  /// Converts the specified string representation of a number to its double equivalent.
  /// </summary>
  /// <param name="value">The string to convert. The string may be null or contain a valid double representation.</param>
  /// <returns>A double equivalent to the number contained in the input string, or null if the input is null or
  /// not a valid double.</returns>
  private static Double? ConvertFromString(string? value)
  {
    if (value == null) return null;
    if (!Double.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var result))
      return null;

    return result;
  }

  /// <summary>
  /// Converts a nullable double value to its string representation.
  /// </summary>
  /// <param name="value">The nullable double value to convert. If null, the method returns null.</param>
  /// <returns>A string representation of the specified value, or null if the value is null.</returns>
  private static String? ConvertToString(Double? value)
  {
    if (value == null) return null;

    var text = ((Double)value).ToString(CultureInfo.InvariantCulture);
    return text;
  }

  #endregion

  #region OpenXmlLeafTextElement conversion methods

  /// <summary>
  /// Retrieves the text content from an OpenXmlLeafTextElement.
  /// </summary>
  /// <param name="element">The OpenXmlLeafTextElement.</param>
  /// <returns>The text content of the element, or null if the element is null.</returns>
  public static Double? ConvertFromOpenXmlLeafTextElement(DX.OpenXmlLeafTextElement? element)
  {
    if (element == null) return null;
    if (element.Text == "") return null;

    return Double.Parse(element.Text, CultureInfo.InvariantCulture);
  }

  /// <summary>
  /// Creates an OpenXmlLeafTextElement and sets its value or text property.
  /// </summary>
  /// <param name="value">The Double value to set.</param>
  /// <param name="targetType">The target type for the created target instance. Must be a subclass of OpenXmlLeafTextElement.</param>
  /// <returns>A new instance of the specified OpenXml element type with the value set.</returns>
  public static DX.OpenXmlLeafTextElement? ConvertToOpenXmlLeafTextElement(Double? value, Type targetType)
  {
    if (value == null) return null;

    var element = (DX.OpenXmlLeafTextElement)Activator.CreateInstance(targetType)!;
    element.Text = ((Double)value).ToString(CultureInfo.InvariantCulture);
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
  public static Double? ConvertFromOpenXmlLeafElement(DX.OpenXmlLeafElement? element, string? defaultValue)
  {
    if (element == null) return null;

    var valProperty = element.GetType().GetProperty("Val");
    if (valProperty == null)
      throw new InvalidOperationException($"Property 'Val' not found on {element.GetType().Name}");

    var value = valProperty.GetValue(element);
    if (value == null) return null;

    if (value is DX.DoubleValue DoubleValue)
      return DoubleValue.Value;

    return ConvertFrom(value, defaultValue);
  }

  /// <summary>
  /// Creates an OpenXmlLeafElement and sets its value or text property.
  /// </summary>
  /// <param name="value">The Double value to set.</param>
  /// <param name="targetType">The target type for the created target instance. Must be a subclass of OpenXmlLeafElement.</param>
  /// <param name="defaultValue">Default OpenXmlValue string suppressed in the target element</param>
  /// <returns>A new instance of the specified OpenXml element type with the value set.</returns>
  public static DX.OpenXmlLeafElement? ConvertToOpenXmlLeafElement(Double? value, Type targetType, string? defaultValue)
  {
    if (value == null) return null;

    var element = (DX.OpenXmlLeafElement)Activator.CreateInstance(targetType)!;
    var valProperty = element.GetType().GetProperty("Val");
    if (valProperty == null)
      throw new InvalidOperationException($"Property 'Val' not found on {element.GetType().Name}");

    valProperty.SetValue(element, new DX.DoubleValue(value));
    return element;
  }

  #endregion

  #region Generic OpenXml conversion methods

  /// <summary>
  /// Converts a CLR Double into the requested Open XML type using the registered converter map.
  /// </summary>
  /// <param name="value">ISource Double to translate.</param>
  /// <param name="targetType">Destination Open XML type.</param>
  /// <param name="defaultValue">Default OpenXmlValue string suppressed in the target element</param>
  /// <returns>The converted object instance.</returns>
  public static object? ConvertTo(Double? value, Type targetType, string? defaultValue = null)
  {
    return BaseConverter.ConvertTo(value, targetType, defaultValue);
  }

  /// <summary>
  /// Converts any registered Open XML instance back to a CLR Double.
  /// </summary>
  /// <param name="value">ISource Open XML object to convert.</param>
  /// <param name="defaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>The extracted Double representation.</returns>
  public static Double? ConvertFrom(object? value, string? defaultValue = null)
  {
    return (Double?)BaseConverter.ConvertFrom(value, typeof(Double), defaultValue);
  }

  #endregion
}
