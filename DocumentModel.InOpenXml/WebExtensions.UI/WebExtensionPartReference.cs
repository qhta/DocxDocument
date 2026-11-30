namespace DocumentModel.WebExtensions.UI;
/// <summary>
/// Represents a reference to a web extension part in a WordprocessingML document.
/// This class provides a property for the part identifier, enabling advanced linking and integration of web extension components within the document user class.
/// </summary>
[DataContract]
[XmlRoot("WebExtensionPartReference", Namespace = "DocumentModel.WebExtensions.UI")]
public partial class WebExtensionPartReference
{
 /// <summary>
 /// Identifier for the web extension part reference.
 /// </summary>
 public string? Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}