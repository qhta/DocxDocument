using DocumentModel.Attributes;

namespace DocumentModel.OpenXml;


/// <summary>
/// Provides conversion methods between model objects and Open XML element types.
/// </summary>
public static class OpenXmlElementConverter
{
  /// <summary>
  /// Converts a model modelValue to an Open XML element of the specified type.
  /// </summary>
  /// <param name="modelValue">The model modelValue to convert.</param>
  /// <param name="openXmlType">The target Open XML element type.</param>
  /// <returns>The converted Open XML element instance.</returns>
  public static object? ConvertTo(object? modelValue, Type openXmlType)
  {
    if (modelValue == null)
      return null;

    var modelType = modelValue.GetType().GetNotNullableType();
    if (modelType == openXmlType)
      return true;

    if (OpenXmlModelConverter.ConvertToOpenXmlDelegates.TryGetValue((modelType, openXmlType), out var convertDelegate))
    {
      return convertDelegate(modelValue, openXmlType)!;
    }
    if (openXmlType.IsEqualOrSubclassOf(typeof(DXW.EmptyType)))
    {
      if (modelValue is bool boolValue && boolValue)
      {
        return Activator.CreateInstance(modelType);
      }
      return null;
    }

    if (SimpleValueConverter.TryConvertTo(modelValue, openXmlType, out var result))
    {
      return result;
    }


    var openXmlElement = Activator.CreateInstance(openXmlType)!;
    OpenXmlModelConverter.UpdateData(modelValue, openXmlElement, openXmlType);
    return openXmlElement;
  }

  /// <summary>
  /// Converts an Open XML openXmlElement to a model object of the specified type.
  /// </summary>
  /// <param name="openXmlElement">The Open XML openXmlElement to convert from.</param>
  /// <param name="modelType">The target model type.</param>
  /// <returns>The converted model object.</returns>
  public static object? ConvertFrom(DX.OpenXmlElement? openXmlElement, Type modelType)
  {
    if (openXmlElement == null)
      return null;

    var openXmlType = openXmlElement.GetType().GetNotNullableType();
    if (openXmlType == modelType)
      return openXmlElement;

    Type? newModelType = modelType;
    if (newModelType.IsAbstract)
      newModelType = ModelTypeMapping.GetModelTypeForOpenXmlType(openXmlType);
    if (newModelType == null)
      throw new InvalidOperationException($"No corresponding model type found for OpenXML type {openXmlType}");
    if (OpenXmlModelConverter.ConvertFromOpenXmlDelegates.TryGetValue((newModelType, openXmlType), out var convertDelegate))
    {
      return convertDelegate(openXmlElement, newModelType)!;
    }

    if (openXmlType.IsEqualOrSubclassOf(typeof(DXW.EmptyType)) && newModelType == typeof(bool))
    {
      return true;
    }
    if (SimpleValueConverter.TryConvertFrom(openXmlElement, newModelType, out var result))
    {
      return result;
    }
    var modelObject = Activator.CreateInstance(newModelType)!;
    if (modelObject is ILoadable loadable)
    {
      if (ModelTypeMapping.HasDirectAccess(newModelType) || ModelTypeMapping.IsLazyLoad(newModelType))
        loadable.SetBackstageObject(openXmlElement);
      else
        loadable.LoadData(openXmlElement, null);
    }
    return modelObject;
  }


}
