namespace DocumentModel.DocumentProperties;
/// <summary>
/// Model for an object property.
/// </summary>
public abstract partial class ObjectProperty
{
  /// <summary>
  /// Name of the property.
  /// </summary>
  public string? Name { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}