namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a text element within a document element in WordprocessingML documents.
/// This class is used for inline text content, enabling the representation and manipulation of textual data within runs, paragraphs, and other document structures.
/// </summary>

[OpenXmlType(typeof(DXW.Text))]
[DataContract]
[XmlRoot("Text", Namespace = "DocumentModel.Wordprocessing")]
[DirectAccess]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public partial class RunText : TextualElement<DXW.Text>
{
  /// <summary>
  /// Gets the text content of this Text element.
  /// </summary>
  /// <returns>The text content of this element.</returns>
  public override string? GetText()
  {
    return GetBackstageObject(true)?.Text;
  }

  /// <summary>
  /// Sets the text content of this Text element.
  /// </summary>
  /// <param name="text">The text content to set.</param>
  public override void SetText(string? text)
  {
    var updatableElement = GetBackstageObject(true);
    if (updatableElement != null)
    {
      var parent = updatableElement.Parent;
      if (text != null && text.Length > 0)
      {
        updatableElement.Text = text;
        UpdateXmlSpacePreserve(updatableElement, text);
      }
      else
      {
        updatableElement.Remove();
        SetBackstageObject(null, "SetText");
      }
    }
  }
}