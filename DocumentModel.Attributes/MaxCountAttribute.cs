using System.Dynamic;

namespace DocumentModel.Attributes;

/// <summary>
/// Limits the count of collection.
/// </summary>
/// <param name="Count"></param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class MaxCountAttribute(int count) : Attribute
{
  public int Count { get; } = count;
}