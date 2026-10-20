namespace DocumentModel.OpenXml;

/// <summary>
/// Provides conversion methods for HexInt value to/from Open XML.
/// </summary>
public static class HexIntConverter
{
  private static readonly ConversionMethodInfo[] supportedConversions =
  [
    new(typeof(HexInt), typeof(DX.SByteValue), nameof(ConvertFromSByteValue), nameof(ConvertToSByteValue)),
    new(typeof(HexInt), typeof(DX.Int16Value), nameof(ConvertFromInt16Value), nameof(ConvertToInt16Value)),
    new(typeof(HexInt), typeof(DX.Int32Value), nameof(ConvertFromInt32Value), nameof(ConvertToInt32Value)),
    new(typeof(HexInt), typeof(DX.Int64Value), nameof(ConvertFromInt64Value), nameof(ConvertToInt64Value)),
    new(typeof(HexInt), typeof(DX.IntegerValue), nameof(ConvertFromIntegerValue), nameof(ConvertToIntegerValue)),
    new(typeof(HexInt), typeof(DX.ByteValue), nameof(ConvertFromByteValue), nameof(ConvertToByteValue)),
    new(typeof(HexInt), typeof(DX.UInt16Value), nameof(ConvertFromUInt16Value), nameof(ConvertToUInt16Value)),
    new(typeof(HexInt), typeof(DX.UInt32Value), nameof(ConvertFromUInt32Value), nameof(ConvertToUInt32Value)),
    new(typeof(HexInt), typeof(DX.UInt64Value), nameof(ConvertFromUInt64Value), nameof(ConvertToUInt64Value)),
    new(typeof(HexInt), typeof(DX.StringValue), nameof(ConvertFromStringValue), nameof(ConvertToStringValue)),
    new(typeof(HexInt), typeof(DX.HexBinaryValue), nameof(ConvertFromHexBinaryValue), nameof(ConvertToHexBinaryValue)),
    new(typeof(HexInt), typeof(DX.OpenXmlLeafTextElement), nameof(ConvertFromOpenXmlLeafTextElement), nameof(ConvertToOpenXmlLeafTextElement)),
    new(typeof(HexInt), typeof(DX.OpenXmlLeafElement), nameof(ConvertFromOpenXmlLeafElement), nameof(ConvertToOpenXmlLeafElement)),
    new(typeof(HexInt), typeof(string), nameof(ConvertFromString), nameof(ConvertToString)),
  ];

  internal static readonly ConversionToMap ConversionToMap = new();
  internal static readonly ConversionFromMap ConversionFromMap = new();

  /// <summary>
  /// Initializes the conversion maps for <see cref="HexIntConverter"/>.
  /// </summary>
  static HexIntConverter()
  {
    BaseConverter.RegisterConversionMethods(typeof(HexIntConverter), supportedConversions, ConversionToMap, ConversionFromMap);
  }


  #region SByteValue conversion.

  /// <summary>
  /// Converts an OpenXml SByteValue to HexInt.
  /// </summary>
  /// <param name="SByteValue">The SByteValue to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromSByteValue(DX.SByteValue? SByteValue)
  {
    if (SByteValue == null) return null;
    if (SByteValue.Value < 0)
      throw new OverflowException($"Value {SByteValue.Value} is out of range for HexInt");

    return (HexInt)SByteValue.Value;
  }

  /// <summary>
  /// Creates an OpenXml SByteValue from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <returns>A new SByteValue, or null if the input is null.</returns>
  public static DX.SByteValue? ConvertToSByteValue(HexInt? value)
  {
    if (value == null) return null;
    if (value > SByte.MaxValue)
      throw new OverflowException($"Value {value} is out of range for SByte");

    return new DX.SByteValue { Value = (SByte)value };
  }

  #endregion

  #region Int16Value conversion.

  /// <summary>
  /// Converts an OpenXml Int16Value to HexInt.
  /// </summary>
  /// <param name="int16Value">The Int16Value to convert.</param>
  /// <returns>The HexInt int16Value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromInt16Value(DX.Int16Value? int16Value)
  {
    if (int16Value == null) return null;
    if (int16Value < 0)
      throw new OverflowException($"Value {int16Value} is out of range for HexInt");

    return (HexInt)int16Value.Value;
  }

  /// <summary>
  /// Creates an OpenXml Int16Value from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <returns>A new Int16Value, or null if the input is null.</returns>
  public static DX.Int16Value? ConvertToInt16Value(HexInt? value)
  {
    if (value == null) return null;
    if (value > Int16.MaxValue)
      throw new OverflowException($"Value {value} is out of range for Int16");

    return new DX.Int16Value { Value = (Int16)value };
  }

  #endregion

  #region Int32Value conversion.

  /// <summary>
  /// Converts an OpenXml Int32Value to HexInt.
  /// </summary>
  /// <param name="Int32Value">The Int32Value to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromInt32Value(DX.Int32Value? Int32Value)
  {
    if (Int32Value == null) return null;
    //if (Int32Value.Value < 0)
    //  throw new OverflowException($"Value {Int32Value.Value} is out of range for HexInt");

    return (HexInt)Int32Value.Value;
  }

  /// <summary>
  /// Creates an OpenXml Int32Value from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <returns>A new Int32Value, or null if the input is null.</returns>
  public static DX.Int32Value? ConvertToInt32Value(HexInt? value)
  {
    if (value == null) return null;
    if (value > Int32.MaxValue)
      throw new OverflowException($"Value {value} is out of range for Int32");

    var intVal = (Int32)value;
    return new DX.Int32Value { Value = intVal };
  }

  #endregion

  #region Int64Value conversion.

  /// <summary>
  /// Converts an OpenXml Int64Value to HexInt.
  /// </summary>
  /// <param name="Int64Value">The Int64Value to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromInt64Value(DX.Int64Value? Int64Value)
  {
    if (Int64Value == null) return null;
    if (Int64Value.Value < 0 || Int64Value.Value > UInt32.MaxValue)
      throw new OverflowException($"Value {Int64Value.Value} is out of range for HexInt");

    return (HexInt)(UInt32)Int64Value.Value;
  }

  /// <summary>
  /// Creates an OpenXml Int64Value from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <returns>A new Int64Value, or null if the input is null.</returns>
  public static DX.Int64Value? ConvertToInt64Value(HexInt? value)
  {
    if (value == null) return null;

    return new DX.Int64Value { Value = (UInt32)value };
  }

  #endregion

  #region IntegerValue conversion.

  /// <summary>
  /// Converts an OpenXml IntegerValue to HexInt.
  /// </summary>
  /// <param name="IntegerValue">The IntegerValue to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromIntegerValue(DX.IntegerValue? IntegerValue)
  {
    if (IntegerValue == null) return null;
    if (IntegerValue.Value < 0 || IntegerValue.Value > UInt32.MaxValue)
      throw new OverflowException($"Value {IntegerValue.Value} is out of range for HexInt");

    return (UInt32)IntegerValue.Value;
  }

  /// <summary>
  /// Creates an OpenXml IntegerValue from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <returns>A new IntegerValue, or null if the input is null.</returns>
  public static DX.IntegerValue? ConvertToIntegerValue(HexInt? value)
  {
    if (value == null) return null;

    return new DX.IntegerValue { Value = (UInt32)value };
  }

  #endregion

  #region ByteValue conversion.

  /// <summary>
  /// Converts an OpenXml ByteValue to HexInt.
  /// </summary>
  /// <param name="ByteValue">The ByteValue to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromByteValue(DX.ByteValue? ByteValue)
  {
    if (ByteValue == null) return null;

    return (HexInt)ByteValue.Value;
  }

  /// <summary>
  /// Creates an OpenXml ByteValue from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <returns>A new ByteValue, or null if the input is null.</returns>
  public static DX.ByteValue? ConvertToByteValue(HexInt? value)
  {
    if (value == null) return null;
    if (value < 0 || value > Byte.MaxValue)
      throw new OverflowException($"Value {value} is out of range for Byte");

    return new DX.ByteValue { Value = (Byte)value };
  }

  #endregion

  #region UInt16Value conversion.

  /// <summary>
  /// Converts an OpenXml UInt16Value to HexInt.
  /// </summary>
  /// <param name="UInt16Value">The UInt16Value to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromUInt16Value(DX.UInt16Value? UInt16Value)
  {
    if (UInt16Value == null) return null;

    return (HexInt)UInt16Value.Value;
  }

  /// <summary>
  /// Creates an OpenXml UInt16Value from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <returns>A new UInt16Value, or null if the input is null.</returns>
  public static DX.UInt16Value? ConvertToUInt16Value(HexInt? value)
  {
    if (value == null) return null;
    if (value > UInt16.MaxValue)
      throw new OverflowException($"Value {value} is out of range for UInt16");

    return new DX.UInt16Value { Value = (UInt16)value };
  }

  #endregion

  #region HexIntValue conversion.

  /// <summary>
  /// Converts an OpenXml HexIntValue to HexInt.
  /// </summary>
  /// <param name="HexIntValue">The HexIntValue to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromUInt32Value(DX.UInt32Value? HexIntValue)
  {
    if (HexIntValue == null) return null;

    return (HexInt)HexIntValue.Value;
  }

  /// <summary>
  /// Creates an OpenXml HexIntValue from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <returns>A new HexIntValue, or null if the input is null.</returns>
  public static DX.UInt32Value? ConvertToUInt32Value(HexInt? value)
  {
    if (value == null) return null;
    if (value < 0)
      throw new OverflowException($"Value {value} is out of range for HexInt");
    return new DX.UInt32Value { Value = (UInt32)value };
  }

  #endregion

  #region UInt64Value conversion.

  /// <summary>
  /// Converts an OpenXml UInt64Value to HexInt.
  /// </summary>
  /// <param name="UInt64Value">The UInt64Value to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromUInt64Value(DX.UInt64Value? UInt64Value)
  {
    if (UInt64Value == null) return null;
    if (UInt64Value.Value > UInt32.MaxValue)
      throw new OverflowException($"Value {UInt64Value.Value} is out of range for HexInt");

    return (HexInt)UInt64Value.Value;
  }

  /// <summary>
  /// Creates an OpenXml UInt64Value from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <returns>A new UInt64Value, or null if the input is null.</returns>
  public static DX.UInt64Value? ConvertToUInt64Value(HexInt? value)
  {
    if (value == null) return null;
    if (value < 0)
      throw new OverflowException($"Value {value} is out of range for UInt64");
    return new DX.UInt64Value { Value = (UInt64)value };
  }

  #endregion

  #region StringValue conversion.

  /// <summary>
  /// Converts an OpenXml StringValue to HexInt.
  /// </summary>
  /// <param name="StringValue">The StringValue to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromStringValue(DX.StringValue? StringValue)
  {
    if (StringValue == null) return null;
    var text = StringValue.Value;

    if (text == null)
      throw new InvalidOperationException("StringValue has no content.");

    return new HexInt(text);
  }

  /// <summary>
  /// Creates an OpenXml StringValue from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <param name="targetType">The target type for the created StringValue instance. Must be a subclass of StringValue.</param>
  /// <returns>A new StringValue, or null if the input is null.</returns>
  public static DX.StringValue? ConvertToStringValue(HexInt? value, Type targetType)
  {
    if (value == null) return null;

    var text = value.ToString()!;
    var element = (DX.StringValue)Activator.CreateInstance(targetType)!;
    element.Value = text;
    return element;
  }

  #endregion

  #region OpenXmlLeafTextElement conversion.

  /// <summary>
  /// Converts an OpenXml OpenXmlLeafTextElement to HexInt.
  /// </summary>
  /// <param name="OpenXmlLeafTextElement">The OpenXmlLeafTextElement to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromOpenXmlLeafTextElement(DX.OpenXmlLeafTextElement? OpenXmlLeafTextElement)
  {
    if (OpenXmlLeafTextElement == null) return null;
    var text = OpenXmlLeafTextElement.Text;

    if (!HexInt.TryParse(text, out var result))
      return null;

    return result;
  }

  /// <summary>
  /// Creates an OpenXml OpenXmlLeafTextElement from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <param name="targetType">The target type for the created OpenXmlLeafTextElement instance. Must be a subclass of OpenXmlLeafTextElement.</param>
  /// <returns>A new OpenXmlLeafTextElement, or null if the input is null.</returns>
  public static DX.OpenXmlLeafTextElement? ConvertToOpenXmlLeafTextElement(HexInt? value, Type targetType)
  {
    if (value == null) return null;

    // ReSharper disable once SpecifyACultureInStringConversionExplicitly
    var text = ((HexInt)value).ToString()!;
    var element = (DX.OpenXmlLeafTextElement)Activator.CreateInstance(targetType)!;
    element.Text = text;
    return element;
  }

  #endregion

  #region HexBinaryValue conversion.

  /// <summary>
  /// Converts an OpenXml HexBinaryValue to HexInt.
  /// </summary>
  /// <param name="HexBinaryValue">The HexBinaryValue to convert.</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromHexBinaryValue(DX.HexBinaryValue? HexBinaryValue)
  {
    if (HexBinaryValue == null) return null;
    var text = HexBinaryValue.Value;
    if (text == null)
      throw new InvalidOperationException("HexBinaryValue has no content.");

    if (!HexInt.TryParse(text, out var result))
      throw new InvalidOperationException($"Conversion of {text} to HexInt failed.");

    return result;
  }

  /// <summary>
  /// Creates an OpenXml HexBinaryValue from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <param name="targetType">The target type for the created HexBinaryValue instance. Must be a subclass of HexBinaryValue.</param>
  /// <returns>A new HexBinaryValue, or null if the input is null.</returns>
  public static DX.HexBinaryValue? ConvertToHexBinaryValue(HexInt? value, Type targetType)
  {
    if (value == null) return null;

    // ReSharper disable once SpecifyACultureInStringConversionExplicitly
    var text = ((HexInt)value).ToString()!;
    var element = (DX.HexBinaryValue)Activator.CreateInstance(targetType)!;
    element.Value = text;
    return element;
  }

  #endregion

  #region OpenXmlLeafElement conversion.

  /// <summary>
  /// Converts an OpenXml OpenXmlLeafElement to HexInt.
  /// </summary>
  /// <param name="OpenXmlLeafElement">The OpenXmlLeafElement to convert.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>The HexInt value, or null if the element has no content.</returns>
  public static HexInt? ConvertFromOpenXmlLeafElement(DX.OpenXmlLeafElement? OpenXmlLeafElement, string? openXmlDefaultValue)
  {
    if (OpenXmlLeafElement == null) return null;

    var sourceType = OpenXmlLeafElement.GetType();
    var valProp = OpenXmlLeafElement.GetType().GetProperty("Val");
    if (valProp == null)
    {
      var allProps = sourceType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
      if (allProps.Length == 1)
        valProp = allProps[0];
      else
        throw new InvalidOperationException($"OpenXmlLeafElement of type {sourceType} does not have a string Val property");
    }

    var value = valProp.GetValue(OpenXmlLeafElement);
    var convertedValue = ConvertFrom(value, openXmlDefaultValue);
    return (HexInt)convertedValue!;
  }

  /// <summary>
  /// Creates an OpenXml OpenXmlLeafElement from an HexInt value.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <param name="targetType">The target type for the created OpenXmlLeafElement instance. Must be a subclass of OpenXmlLeafElement.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>A new OpenXmlLeafElement, or null if the input is null.</returns>
  public static DX.OpenXmlLeafElement? ConvertToOpenXmlLeafElement(HexInt? value, Type targetType, string? openXmlDefaultValue)
  {
    if (value == null) return null;

    var element = (DX.OpenXmlLeafElement)Activator.CreateInstance(targetType)!;
    var valProp = element.GetType().GetProperty("Val");
    if (valProp == null)
    {
      var allProps = targetType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
      if (allProps.Length == 1)
        valProp = allProps[0];
      else
        throw new InvalidOperationException($"OpenXmlLeafElement of type {element.GetType()} does not have a string Val property");
    }
    var convertedValue = ConvertTo(value, valProp.PropertyType, openXmlDefaultValue);
    valProp.SetValue(element, convertedValue);
    return element;
  }

  #endregion

  #region String conversion.

  /// <summary>
  /// Converts the specified string representation of a number to its HexInt equivalent.
  /// </summary>
  /// <param name="value">The string to convert. The string may be null or contain a valid integer representation.</param>
  /// <returns>A HexInt integer equivalent to the number contained in the input string, or null if the input is null or
  /// not a valid integer.</returns>
  private static HexInt? ConvertFromString(string? value)
  {
    if (value == null) return null;
    if (!HexInt.TryParse(value, out var result))
      return null;

    return result;
  }

  /// <summary>
  /// Converts a nullable HexInt value to its string representation.
  /// </summary>
  /// <param name="value">The nullable HexInt value to convert. If null, the method returns null.</param>
  /// <returns>A string representation of the specified value, or null if the value is null.</returns>
  private static String? ConvertToString(HexInt? value)
  {
    if (value == null) return null;

    var text = value.ToString()!;
    return text;
  }

  #endregion

  #region Generic OpenXml conversion methods

  /// <summary>
  /// Converts an HexInt value to the specified target type using standard type conversion.
  /// </summary>
  /// <param name="value">The HexInt value to convert.</param>
  /// <param name="targetType">The target type to convert to.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string suppressed in the target element</param>
  /// <returns>The converted value, or null if the input is null.</returns>
  public static object? ConvertTo(HexInt? value, Type targetType, string? openXmlDefaultValue = null)
  {
    return BaseConverter.ConvertTo(value, targetType, ConversionToMap, openXmlDefaultValue);
  }

  /// <summary>
  /// Converts the specified value to a nullable 32-bit integer, if a supported conversion exists.
  /// </summary>
  /// <param name="value">The value to convert to an <see cref="HexInt"/>. Can be <see langword="null"/>.</param>
  /// <param name="openXmlDefaultValue">Default OpenXmlValue string used when no value is supported</param>
  /// <returns>A nullable 32-bit integer representing the converted value, or <see langword="null"/> if <paramref name="value"/>
  /// is <see langword="null"/>.</returns>
  public static HexInt? ConvertFrom(object? value, string? openXmlDefaultValue = null)
  {
    return (HexInt?)BaseConverter.ConvertFrom(value, typeof(HexInt), ConversionFromMap, openXmlDefaultValue);
  }

  #endregion
}
