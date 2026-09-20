namespace DocumentModel;

/// <summary>
/// The class that maps OpenXml elements to the corresponding model elements in the DocumentModel namespace.
/// </summary>
public static class OpenXmlElementMapper
{
  /// <summary>
  /// Initializes the OpenXml type mappings by scanning the provided assembly for model element types and populating the mapping dictionaries.
  /// </summary>
  /// <param name="assembly">The assembly to scan for model element types.</param>
  public static void InitializeOpenXmlTypeMappings(Assembly assembly)
  {
    if (initialized)
      return;
    ScanModelElements(assembly.GetTypes());
    initialized = true;
  }

  private static bool initialized;
  /// <summary>
  /// Scans the provided list of model element types and populates the mapping dictionaries for OpenXml element types to model element types and vice versa.
  /// This method uses reflection to find the OpenXmlTypeAttribute on each model type to determine the corresponding OpenXml type.
  /// </summary>
  /// <param name="typeList">List of model element types to scan.</param>
  public static void ScanModelElements(Type[] typeList)
  {
    foreach (var modelType in typeList)
    {
      if (modelType.IsAbstract)
        continue;
      if (ModelType2OpenXmlElementMapping.ContainsKey(modelType))
        continue;
      var openXmlTypeAttributes = modelType.GetCustomAttributes<OpenXmlTypeAttribute>().ToArray();
      if (openXmlTypeAttributes.Any())
      {
        var openXmlTypes = openXmlTypeAttributes.Select(attr => attr.Type).ToArray();
        foreach (var openXmlType in openXmlTypes)
        {
          if (!OpenXml2ModelElementTypeMapping.TryGetValue(openXmlType, out var existingModelTypes))
            OpenXml2ModelElementTypeMapping.Add(openXmlType, [modelType]);
          else if (!existingModelTypes.Contains(modelType))
          {
            var modelTypeList = existingModelTypes.ToList();
            modelTypeList.Add(modelType);
            OpenXml2ModelElementTypeMapping[openXmlType] = modelTypeList.ToArray();
          }
        }
        ModelType2OpenXmlElementMapping.Add(modelType, openXmlTypes);
      }
    }
  }

  /// <summary>
  /// Gets the corresponding model element type for the specified OpenXml type. If no mapping is found, an ApplicationException is thrown.
  /// </summary>
  /// <param name="openXmlType">The OpenXml type to get the corresponding model element type for.</param>
  /// <param name="throwIfMultiple">Indicates whether to throw an exception if multiple model element types are found for the specified OpenXml type.</param>
  /// <returns>The corresponding model element type, or null if multiple types are found and throwIfMultiple is false.</returns>
  /// <exception cref="ApplicationException"></exception>
  public static Type GetModelElementType(Type openXmlType, bool throwIfMultiple = true)
  {
    if (OpenXml2ModelElementTypeMapping.TryGetValue(openXmlType, out var modelTypes))
    {
      if (modelTypes.Length == 1)
        return modelTypes[0];
      if (throwIfMultiple)
        throw new ApplicationException($"Multiple model element types found for OpenXml type {openXmlType.FullName}: {string.Join(", ", modelTypes.Select(t => t.FullName))}");
      return modelTypes.First();
    }
    throw new ApplicationException($"No model element type found for OpenXml type {openXmlType.FullName}");
  }
  
  /// <summary>
  /// Gets the corresponding OpenXml element types for the specified model type. If no mapping is found, an ApplicationException is thrown.
  /// </summary>
  /// <param name="modelType">The model type to get the corresponding OpenXml element types for.</param>
  /// <returns>The corresponding OpenXml element types.</returns>
  /// <exception cref="ApplicationException"></exception>
  public static Type[] GetOpenXmlElementTypes(Type modelType)
  {
    if (ModelType2OpenXmlElementMapping.TryGetValue(modelType, out var openXmlTypes))
      return openXmlTypes;

    var derivedTypeOpenXmlMappings = new List<Type>();
    foreach (var knownTypeAttribute in modelType.GetCustomAttributes<KnownTypeAttribute>())
    {
      var derivedType = knownTypeAttribute.Type;
      if (ModelType2OpenXmlElementMapping.TryGetValue(derivedType, out var derivedOpenXmlTypes))
        derivedTypeOpenXmlMappings.AddRange(derivedOpenXmlTypes);
    }
    if (derivedTypeOpenXmlMappings.Count > 0)
    {
      var result = derivedTypeOpenXmlMappings.ToArray();
      ModelType2OpenXmlElementMapping[modelType] = result;
      return result;
    }
    throw new ApplicationException($"No OpenXml element type mapping found for model type {modelType.FullName}");
  }

  /// <summary>
  /// Static mapping from OpenXml element types to model element types. 
  /// </summary>
  private static readonly Dictionary<Type, Type[]> OpenXml2ModelElementTypeMapping = new()
  {
  };

  /// <summary>
  /// Static mapping from OpenXml element types to model element types. 
  /// </summary>
  private static readonly Dictionary<Type, Type[]> ModelType2OpenXmlElementMapping = new()
  {

  };
}