namespace DocumentModel;

/// <summary>
/// Determines that decorated type or property is not mapped to OpenXml type.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Field | AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
public class OpenXmlNotMappedAttribute : Attribute
{

}
