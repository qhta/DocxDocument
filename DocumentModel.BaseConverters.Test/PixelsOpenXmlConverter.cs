namespace DocumentModel.OpenXml;
/// <summary>
/// Converter class responsible for registering Open XML conversion delegates for table measurement properties,
/// specifically for the Pixels property in WordprocessingML documents.
/// This class ensures that the conversion logic for Pixels is properly integrated into the OpenXmlModelConverter framework,
/// allowing seamless translation between the DocumentModel representation and the Open XML SDK representation of table height properties.
/// </summary>
public static class PixelsOpenXmlConverter
{
  private static readonly ConversionMethodInfo[] supportedConversions =
  [
    new(typeof(Pixels), typeof(DX.UInt32Value), nameof(ConvertFromUInt32Value), nameof(ConvertToUInt32Value)),
    new(typeof(Pixels), typeof(DXW.MarginHeight), nameof(ConvertFromOpenXmlPixelsMeasureType), nameof(ConvertToOpenXmlPixelsMeasureType)),
    new(typeof(Pixels), typeof(DXW.MarginWidth), nameof(ConvertFromOpenXmlPixelsMeasureType), nameof(ConvertToOpenXmlPixelsMeasureType)),
  ];

  internal static readonly ConversionToMap ConversionToMap = new();
  internal static readonly ConversionFromMap ConversionFromMap = new();

  /// <summary>
  /// Initializes the conversion maps for <see cref="PixelsOpenXmlConverter"/>.
  /// </summary>
  static PixelsOpenXmlConverter()
  {
    RegisterOpenXmlConversion();
  }
  /// <summary>
  /// Registers the conversion delegates that enable conversion between the Pixels type and its Open XML
  /// representation.
  /// </summary>
  /// <remarks>Call this method to ensure that Pixels objects can be correctly converted to and from their
  /// Open XML equivalents when working with OpenXmlModelConverter. This registration is required before performing
  /// conversions involving Pixels in Open XML documents.</remarks>
  public static void RegisterOpenXmlConversion()
  {
    BaseConverter.RegisterConversionMethods(typeof(PixelsOpenXmlConverter), supportedConversions, ConversionToMap, ConversionFromMap);
    SimpleValueConverter.RegisterConverterType(typeof(PixelsOpenXmlConverter));
  }

  #region UInt32Value conversion.

  /// <summary>
  /// Converts an OpenXml UInt32Value to Int32.
  /// </summary>
  /// <param name="UInt32Value">The UInt32Value to convert.</param>
  /// <returns>The Int32 value, or null if the element has no content.</returns>
  private static Pixels? ConvertFromUInt32Value(DX.UInt32Value? UInt32Value)
  {
    if (UInt32Value == null) return null;

    if (UInt32Value.Value > Int32.MaxValue)
      throw new OverflowException($"Value {UInt32Value.Value} is out of range for Int32");

    return new Pixels((Int32)UInt32Value.Value);
  }

  /// <summary>
  /// Creates an OpenXml UInt32Value from an UInt32 value.
  /// </summary>
  /// <param name="value">The UInt32 value to convert.</param>
  /// <returns>A new UInt32Value, or null if the input is null.</returns>
  private static DX.UInt32Value? ConvertToUInt32Value(Pixels? value)
  {
    if (value == null) return null;

    return new DX.UInt32Value { Value = (UInt32)value.Value };
  }

  #endregion

  /// <summary>
  /// Converts an Open XML PixelsMeasureType element to its corresponding domain model representation.
  /// </summary>
  /// <param name = "openXmlElement">The Open XML element to convert. Must be an instance of DXW.PixelsMeasureType to perform the conversion;
  /// otherwise, the method returns null.</param>
  /// <param name = "modelType">The target model type. Conversion is performed only if this is typeof(Pixels).</param>
  /// <returns>A <see cref="Pixels"/> object if the conversion is successful; otherwise, null.</returns>
  private static Pixels? ConvertFromOpenXmlPixelsMeasureType(DXW.PixelsMeasureType? openXmlElement, Type modelType)
  {
    if (openXmlElement == null) return null;
    return new Pixels(openXmlElement.Val!.Value);
  }

  /// <summary>
  /// Converts a model object representing Pixels to an Open XML PixelsMeasureType object if the specified type
  /// matches.
  /// </summary>
  /// <remarks>This method is intended for internal use when mapping model objects to Open XML types. If the
  /// provided model object is not compatible with the specified Open XML type, the method returns null without throwing
  /// an exception.</remarks>
  /// <param name = "modelObject">The model object to convert. Must be an instance of DocumentModel.Pixels to perform the conversion;
  /// otherwise, the method returns null.</param>
  /// <param name = "openXmlType">The target Open XML type. Conversion is performed only if this is typeof(DXW.PixelsMeasureType).</param>
  /// <returns>An Open XML PixelsMeasureType object if the conversion is successful; otherwise, null.</returns>
  private static object? ConvertToOpenXmlPixelsMeasureType(Pixels? modelObject, Type openXmlType)
  {
    if (modelObject == null) return null;
    if (openXmlType.IsAssignableTo(typeof(DXW.PixelsMeasureType)))
    {
      DXW.PixelsMeasureType pixelsMeasureType = (DXW.PixelsMeasureType)Activator.CreateInstance(openXmlType)!;
      pixelsMeasureType.Val = new DX.UInt32Value(modelObject.Value);
      return pixelsMeasureType;
    }
    throw new InvalidOperationException($"Unsupported OpenXML type: {openXmlType}");
  }
}