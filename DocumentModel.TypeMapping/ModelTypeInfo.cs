namespace DocumentModel;

/// <summary>
/// Information about a model type, including its serializable properties for XML serialization.
/// </summary>
public class ModelTypeInfo(TypeInfo typeInfo)
{
  /// <summary>
  /// Gets the <see cref="TypeInfo"/> of the model type.
  /// </summary>
  public TypeInfo TypeInfo { get; } = typeInfo;

  /// <summary>
  /// Information about the serializable properties of the model type, used for XML serialization.
  /// </summary>
  public ModelPropertiesInfo? ModelPropertiesInfo { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether the model type has <see cref="DirectAccessAttribute"/> specified.
  /// </summary>
  public bool HasDirectAccess { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether the model type has <see cref="LazyLoadAttribute"/> specified
  /// </summary>  
  public bool IsLazyLoad { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether the model type exposes any mapped model properties.
  /// </summary>
  public bool HasProperties { get; set; }

  /// <summary>
  /// Gets or sets whether the model type has a DataContract attribute.
  /// </summary>
  public bool IsDataContract { get; set; }

  /// <summary>
  /// Gets or sets the <see cref="MethodInfo"/> for the load method associated with the model type.
  /// </summary>
  public MethodInfo? LoadMethod { get; set; }

  /// <summary>
  /// Gets or sets the <see cref="MethodInfo"/> for the update method associated with the model type.
  /// </summary>
  public MethodInfo? UpdateMethod { get; set; }

  /// <summary>
  /// Gets or sets the number of <see cref="OpenXmlItemAttribute"/> instances defined for the model type.
  /// </summary>
  public int OpenXmlItemAttributeCount { get; set; }

  /// <summary>
  /// Gets or sets the mapped OpenXml item type from <see cref="OpenXmlItemAttribute"/>, if any.
  /// </summary>
  public Type? OpenXmlItemType { get; set; }

  /// <summary>
  /// Gets or sets the item type of the model's generic collection, if any.
  /// </summary>
  public Type? ModelItemType { get; set; }

  /// <summary>
  /// Gets or sets the mapped OpenXml type from <see cref="OpenXmlTypeAttribute"/>, if any.
  /// </summary>
  public Type? OpenXmlType { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether OpenXml item metadata has been initialized.
  /// </summary>
  public bool OpenXmlItemInfoInitialized { get; set; }

  /// <summary>
  /// Gets or sets derived model types declared via <see cref="System.Runtime.Serialization.KnownTypeAttribute"/>.
  /// </summary>
  public Type[] KnownTypes { get; set; } = Array.Empty<Type>();

  /// <summary>
  /// Gets or sets the XML root name for the model type, if specified via <see cref="XmlRootAttribute"/>.
  /// </summary>
  public string? XmlRootName { get; set; }

  /// <summary>
  /// Gets or sets the XML root namespace for the model type, if specified via <see cref="XmlRootAttribute"/>.
  /// </summary>
  public string? XmlRootNamespace { get; set; }

  /// <summary>
  /// Gets IsEnum from the backstage TypeInfo.
  /// </summary>
  public bool IsEnum => TypeInfo.IsEnum;

  /// <summary>
  /// Gets the name from the backstage TypeInfo.
  /// </summary>
  public string Name => TypeInfo.Name;
  
  /// <summary>
  /// Gets or sets the default value for the model type (especially enum type)
  /// </summary>
  public object? DefaultValue { get; set; }

  /// <summary>
  /// Gets or sets a value indicating whether the model type has <see cref="XmlRootAttribute"/> specified.
  /// </summary>
  /// <returns></returns>
  public override string? ToString() => TypeInfo.Name;
}