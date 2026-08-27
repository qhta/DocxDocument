namespace DocumentModel;

/// <summary>
/// Specifies that the decorated model type is mapped to the Open XML child element collection.
/// </summary>
/// /// <param name="openXmlType">The type of Open XML elements which are children of the collection.
/// This parameter is mandatory.</param>
/// <param name="order">Optional order of the Open XML element in the parent element.
/// Default is 0.</param>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
public class OpenXmlElementCollectionAttribute(Type openXmlType) : Attribute
{

  /// <summary>
  /// The Open XML element type name associated with the decorated member.
  /// </summary>
  public Type OpenXmlType { [DebuggerStepThrough] get; } = openXmlType;

  /// <summary>
  /// Optional order of the Open XML element in the parent element.
  /// </summary>
  public int Order { [DebuggerStepThrough] get; [DebuggerStepThrough] set; } = Int32.MaxValue;

}
