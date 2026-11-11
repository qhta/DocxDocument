namespace DocumentModel.Wordprocessing;
/// <summary>
/// Converter class responsible for registering Open XML conversion delegates for table measurement properties,
/// specifically for the TableWidth property in WordprocessingML documents.
/// This class ensures that the conversion logic for TableWidth is properly integrated into the OpenXmlModelConverter framework,
/// allowing seamless translation between the DocumentModel representation and the Open XML SDK representation of table width properties.
/// </summary>
public static class TableMeasureOpenXmlConverter
{
  /// <summary>
  /// Registers the conversion delegates that enable conversion between the TableWidth type and its Open XML
  /// representation.
  /// </summary>
  /// <remarks>Call this method to ensure that TableWidth objects can be correctly converted to and from their
  /// Open XML equivalents when working with OpenXmlModelConverter. This registration is required before performing
  /// conversions involving TableWidth in Open XML documents.</remarks>
  public static void RegisterOpenXmlConversion()
  {
    OpenXmlModelConverter.ConvertFromOpenXmlDelegates[(typeof(TableMeasure), typeof(DXW.TableIndentation))] = ConvertFromOpenXmlTableWidth;
    OpenXmlModelConverter.ConvertToOpenXmlDelegates[(typeof(TableMeasure), typeof(DXW.TableIndentation))] = ConvertToOpenXmlTableWidth;
    OpenXmlModelConverter.ConvertFromOpenXmlDelegates[(typeof(TableMeasure), typeof(DXW.TableWidth))] = ConvertFromOpenXmlTableWidth;
    OpenXmlModelConverter.ConvertToOpenXmlDelegates[(typeof(TableMeasure), typeof(DXW.TableWidth))] = ConvertToOpenXmlTableWidth;
    OpenXmlModelConverter.ConvertFromOpenXmlDelegates[(typeof(TableMeasure), typeof(DXW.TableCellWidth))] = ConvertFromOpenXmlTableWidth;
    OpenXmlModelConverter.ConvertToOpenXmlDelegates[(typeof(TableMeasure), typeof(DXW.TableCellWidth))] = ConvertToOpenXmlTableWidth;
    OpenXmlModelConverter.ConvertFromOpenXmlDelegates[(typeof(TableMeasure), typeof(DXW.TableCellSpacing))] = ConvertFromOpenXmlTableWidth;
    OpenXmlModelConverter.ConvertToOpenXmlDelegates[(typeof(TableMeasure), typeof(DXW.TableCellSpacing))] = ConvertToOpenXmlTableWidth;

  }

  /// <summary>
  /// Converts an Open XML TableWidth element to its corresponding domain model representation.
  /// </summary>
  /// <param name = "openXmlElement">The Open XML element to convert. Must be an instance of DXW.TableWidth to perform the conversion;
  /// otherwise, the method returns null.</param>
  /// <param name = "modelType">The target model type. Conversion is performed only if this is typeof(TableMeasure).</param>
  /// <returns>A TableMeasure object if the conversion is successful; otherwise, null.</returns>
  private static TableMeasure? ConvertFromOpenXmlTableWidth(object? openXmlElement, Type modelType)
  {
    if (openXmlElement == null)
      return null;

    var openXmlElementType = openXmlElement.GetType();
    var widthProperty = openXmlElementType.GetProperty("Width");
    var typeProperty = openXmlElementType.GetProperty("Type");
    if (widthProperty != null && typeProperty != null)
    {
      var widthPropertyValue = widthProperty.GetValue(openXmlElement);
      long? width = null;
      if (widthPropertyValue is DX.StringValue stringValue && stringValue.Value != null)
      {
        if (long.TryParse(stringValue.Value, out long parsedWidth))
          width = parsedWidth;
      }
      else if (widthPropertyValue is DX.Int32Value intValue)
        width = intValue.Value;
      else if (widthPropertyValue is DX.Int16Value shortValue)
        width = shortValue.Value;
      else
        throw new InvalidOperationException($"Unexpected type for Width property: {widthPropertyValue?.GetType().FullName}");

      var typePropertyValue = typeProperty.GetValue(openXmlElement);
      TableMeasureType? type = null;
      if (typePropertyValue is DX.EnumValue<DXW.TableWidthUnitValues> enumValue)
      {
        type = (TableMeasureType?)EnumTypeConverter.ConvertFrom(enumValue.Value, typeof(TableMeasureType));
        if (type == null)
          throw new InvalidOperationException($"Unexpected value for TableWidthUnitValues: {enumValue.Value}");
      }
      else
      if (typePropertyValue is DX.EnumValue<DXW.TableWidthValues> widthValue)
      {
        type = (TableMeasureType?)EnumTypeConverter.ConvertFrom(widthValue.Value, typeof(TableMeasureType));
        if (type == null)
          throw new InvalidOperationException($"Unexpected value for TableWidthValues: {widthValue.Value}");
      }
      else
        throw new InvalidOperationException($"Unexpected type for TableMeasureType: {typePropertyValue?.GetType().FullName}");
      
      return new TableMeasure(width ?? 0, type.Value);
    }
    return null;
  }

  /// <summary>
  /// Converts a table measurement model object to an OpenXml TableWidth object if the specified type matches.
  /// </summary>
  /// <param name = "modelObject">The model object representing the table measurement to convert. This should be an instance of TableMeasure or
  /// null.</param>
  /// <param name = "openXmlType">The target OpenXml type for conversion. Must be typeof(DXW.TableWidth) to perform the conversion.</param>
  /// <returns>A new DXW.TableWidth object representing the converted table measurement if the parameters are valid; otherwise,
  /// null.</returns>
  private static object? ConvertToOpenXmlTableWidth(object? modelObject, Type openXmlType)
  {
    if (modelObject is TableMeasure tableMeasure)
    {
      var result = Activator.CreateInstance(openXmlType);
      var widthProperty = openXmlType.GetProperty("Width");
      var typeProperty = openXmlType.GetProperty("Type");
      if (result != null)
      {
        if (widthProperty != null)
        {
          if (widthProperty.PropertyType == typeof(DX.StringValue))
            widthProperty.SetValue(result, new DX.StringValue(tableMeasure.Value.ToString()));
          else if (widthProperty.PropertyType == typeof(DX.Int32Value))
            widthProperty.SetValue(result, new DX.Int32Value((int)tableMeasure.Value!));
          else if (widthProperty.PropertyType == typeof(DX.Int16Value))
            widthProperty.SetValue(result, new DX.Int16Value((short)tableMeasure.Value!));
          else
            widthProperty.SetValue(result, tableMeasure.Value);
        }
        if (typeProperty != null)
        {
          if (typeProperty.PropertyType == typeof(DX.EnumValue<DXW.TableWidthUnitValues>))
          {
            var enumValue = EnumTypeConverter.ConvertTo(tableMeasure.Type, typeof(DXW.TableWidthUnitValues));
            if (enumValue is DXW.TableWidthUnitValues unitValue)
              typeProperty.SetValue(result, new DX.EnumValue<DXW.TableWidthUnitValues>(unitValue));
          }
          else if (typeProperty.PropertyType == typeof(DX.EnumValue<DXW.TableWidthValues>))
          {
            var enumValue = EnumTypeConverter.ConvertTo(tableMeasure.Type, typeof(DXW.TableWidthValues));
            if (enumValue is DXW.TableWidthValues widthValue)
              typeProperty.SetValue(result, new DX.EnumValue<DXW.TableWidthValues>(widthValue));
          }
          else
            typeProperty.SetValue(result, tableMeasure.Type);
        }
      }
      return result;
    }

    return null;
  }
}