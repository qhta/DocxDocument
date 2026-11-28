namespace DocumentModel;

/// <summary>
/// Specifies that the decorated model property is mapped to the Open XML child element with one of the given type.
/// </summary>
/// <remarks>This attribute can be applied to model property to indicate the order of the corresponding element in the Open Xml schema.
/// It can be also applied to classes to indicate the order of the corresponding element in the Open Xml schema.</remarks>
/// <param name="openXmlTypes">Array if types of Open XML elements to be associated with the decorated property.
/// If it is empty, the default element type has the same name as the decorated property name.</param>
[AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
public class OpenXmlElementsAttribute(params Type[] openXmlTypes) : Attribute
{
  /// <summary>
  /// The Open XML element type name associated with the decorated member.
  /// </summary>
  public Type[] OpenXmlTypes { [DebuggerStepThrough] get; } = openXmlTypes;

  /// <summary>
  /// The order of the Open XML element in the schema.
  /// </summary>
  public int Order { [DebuggerStepThrough] get; [DebuggerStepThrough] set; } = -1;
}
