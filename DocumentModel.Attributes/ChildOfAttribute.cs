namespace DocumentModel.Attributes;

/// <summary>
/// Declares that a class is a child of a parent type, allowing for hierarchical relationships between classes in the document model.
/// </summary>
/// <param name="parentType">The parent type that the class is a child of.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public class ChildOfAttribute(Type parentType) : Attribute
{
  public Type ParentType { get; } = parentType;
}