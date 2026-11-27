namespace DocumentModel.OpenXml;

/// <summary>
/// Provides conversion methods for complex types between model objects and Open XML types.
/// </summary>
public static partial class OpenXmlModelConverter
{
  /// <summary>
  /// Initializes the OpenXmlModelConverter by setting up necessary mappings and delegates for type conversions.
  /// </summary>
  public static void Init()
  {
    SimpleValueConverter.Init();
  }

  /// <summary>
  /// Represents a collection of delegates to convert a type pair from openXmlType to ModelType.
  /// </summary>
  public static readonly Dictionary<(Type modelType, Type openXmlType), ConvertFromOpenXmlDelegate> ConvertFromOpenXmlDelegates = new();

  /// <summary>
  /// Represents a collection of delegates to convert a type pair from ModelType to openXmlType.
  /// </summary>
  public static readonly Dictionary<(Type modelType, Type openXmlType), ConvertToOpenXmlDelegate> ConvertToOpenXmlDelegates = new();
  
  /// <summary>
  /// Converts an OpenXML element to an instance of the specified model type.
  /// </summary>
  /// <remarks>The returned object is created using the default constructor of the specified model type. Ensure
  /// that <paramref name="modelType"/> has a public parameterless constructor and is compatible with the data in
  /// <paramref name="openXmlObject"/>.</remarks>
  /// <param name="openXmlObject">The OpenXML element to convert. Can be null.</param>
  /// <param name="modelType">The type of the model object to create and populate from the OpenXML element. Must not be null.</param>
  /// <returns>The created model object, or null if <paramref name="openXmlObject"/> is null.</returns>
  public static object? ConvertFrom(object? openXmlObject, Type modelType)
  {
    if (openXmlObject == null)
      return null;

    modelType = modelType.GetNotNullableType();

    var openXmlType = openXmlObject.GetType().GetNotNullableType();
    if (modelType == openXmlType)
      return openXmlObject;

    if (modelType.IsAssignableFrom(openXmlObject.GetType()!))
      return openXmlObject;

    if (ConvertFromOpenXmlDelegates.TryGetValue((modelType, openXmlType), out var convertFromOpenXml) ||
        ConvertFromOpenXmlDelegates.TryGetValue((modelType, openXmlType), out convertFromOpenXml))
      return convertFromOpenXml(openXmlObject, modelType);

    if (SimpleValueConverter.TryConvertFrom(openXmlObject, modelType, out var result))
      return result;

    Type? currentModelType = modelType;
    if (modelType.IsAbstract)
      currentModelType = OpenXmlElementMapper.GetModelElementType(openXmlType);
    if (currentModelType == null)
      throw new InvalidOperationException("currentModelType should not be null");
    if (currentModelType == null)
      throw new InvalidOperationException($"Cannot find a concrete model type for {modelType} and OpenXml type {openXmlType}");

    object modelObject = Activator.CreateInstance(currentModelType)!;

    if (modelObject is ILoadable loadable)
    {
      if (loadable.HasDirectAccess || loadable.IsLazyLoadEnabled)
        loadable.SetBackstageObject(openXmlObject);
      else
        loadable.LoadData(openXmlObject, null);
    }
    return modelObject;
  }

  /// <summary>
  /// Converts a model object to an Open XML element of the specified type.
  /// </summary>
  /// <param name="modelObject">The model object to convert.</param>
  /// <param name="openXmlType">The target Open XML property type.</param>
  /// <remarks>This method creates a new instance of the specified Open XML type and populates it with data from the model object.</remarks>
  /// <returns>The created Open XML element or value, or null if the input is null.</returns>
  public static object? ConvertTo(object? modelObject, Type openXmlType)
  {
    if (modelObject == null)
      return null;

    var modelType = modelObject.GetType().GetNotNullableType();
    openXmlType = openXmlType.GetNotNullableType();
    if (modelType == openXmlType)
      return modelObject;

    if (ConvertToOpenXmlDelegates.TryGetValue((modelType, openXmlType), out var convertToOpenXml) ||
        ConvertToOpenXmlDelegates.TryGetValue((modelType, openXmlType), out convertToOpenXml))
      return convertToOpenXml(modelObject, openXmlType);

    if (openXmlType.IsEqualOrSubclassOf(typeof(DX.OpenXmlElement)))
      return OpenXmlElementConverter.ConvertTo(modelObject, openXmlType);

    if (SimpleValueConverter.TryConvertTo(modelObject, openXmlType, out var result))
      return result;

    var openXmlElement = Activator.CreateInstance(openXmlType)!;
    TryUpdateData(modelObject, openXmlElement, openXmlType);
    return openXmlElement;
  }


  /// <param name="modelType">The model type to search for properties</param>
  extension(Type modelType)
  {
    /// <summary>
    /// Gets the writable OpenXML properties of the specified OpenXML type.
    /// </summary>
    /// <returns>Array of writable OpenXML properties</returns>
    /// <remarks>Properties declared in DX.OpenXmlElement are ignored</remarks>
    public PropertyInfo[] GetOpenXmlProperties()
    {
      return modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(prop =>
        prop.GetIndexParameters().Length == 0 && prop.CanWrite &&
        prop.DeclaringType != typeof(DX.OpenXmlElement)).ToArray();
    }
  }

}


