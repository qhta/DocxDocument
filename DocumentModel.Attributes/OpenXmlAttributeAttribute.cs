namespace DocumentModel;

/// <summary>
/// Specifies the Open XML EnumValues attribute name to associate with a class or attribute for serialization or mapping purposes.
/// </summary>
/// <remarks>Apply this attribute to a class or attribute to indicate its corresponding attribute name in an Open XML type
/// that is mapped to the decorated member declaring class.
/// This is typically used for custom serialization, mapping, or tooling scenarios where explicit attribute
/// naming is required.</remarks>
[AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
public class OpenXmlAttributeAttribute : Attribute
{
  /// <summary>
  /// Specifies the Open XML attribute name to associate with a class or attribute for serialization or mapping purposes.
  /// </summary>
  /// <remarks>Apply this attribute to a class or attribute to indicate its corresponding attribute name in an Open XML type
  /// that is mapped to the decorated member declaring class.
  /// This is typically used for custom serialization, mapping, or tooling scenarios where explicit attribute
  /// naming is required.</remarks>
  /// <param name="localName">The name of the Open XML attribute to be associated with the target class or attribute. Cannot be null or empty.</param>
  public OpenXmlAttributeAttribute(string localName)
  {
    LocalName = localName;
  }

  /// <summary>
  /// Specifies the Open XML type and attribute name to associate with a class or attribute
  /// </summary>
  /// <param name="openXmlType">The Open XML type to associate with the target class or attribute. Cannot be null.</param>
  /// <param name="localName">The name of the Open XML attribute to be associated with the target class or attribute. Cannot be null or empty.</param>
  public OpenXmlAttributeAttribute(Type openXmlType, string localName)
  {
    Type = openXmlType;
    LocalName = localName;
  }

  /// <summary>
  /// The Open XML attribute name associated with the decorated member.
  /// </summary>
  public string LocalName { [DebuggerStepThrough] get; }

  /// <summary>
  /// The type associated with the Open XML attribute.
  /// </summary>
  public Type? Type { [DebuggerStepThrough] get; }

  /// <summary>
  /// The Open XML attribute name associated with the decorated member.
  /// </summary>
  public bool DirectAccess { [DebuggerStepThrough] get; set; }
}
