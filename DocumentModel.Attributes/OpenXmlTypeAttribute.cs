namespace DocumentModel;

/// <summary>
/// Specifies the OpenXml type associated with a property or class for metadata or tooling purposes.
/// </summary>
/// <remarks>Apply this attribute to a property or class to indicate its corresponding OpenXml type, which can be
/// used by libraries or tools that process OpenXml documents. This attribute is intended for use in scenarios where
/// type information is required for reflection or code generation.</remarks>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Class | AttributeTargets.Enum, Inherited = true, AllowMultiple = false)]
public class OpenXmlTypeAttribute: Attribute
{
  /// <summary>
  /// Specifies the OpenXml type associated with a property or class for metadata or tooling purposes.
  /// </summary>
  /// <remarks>Apply this attribute to a property or class to indicate its corresponding OpenXml type, which can be
  /// used by libraries or tools that process OpenXml documents. This attribute is intended for use in scenarios where
  /// type information is required for reflection or code generation.</remarks>
  public OpenXmlTypeAttribute(Type type)
  {
    if (!type.FullName?.StartsWith("DocumentFormat.OpenXml") ?? false)
      throw new ArgumentException($"Type {type.FullName} must be an OpenXml type.");
    Type = type;
  }

  /// <summary>
  /// The OpenXml type associated with the decorated member.
  /// </summary>
  public Type Type { [DebuggerStepThrough] get; }

}
