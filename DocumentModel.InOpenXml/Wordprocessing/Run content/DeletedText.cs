namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a deleted text element in a WordprocessingML document.
/// </summary>
[DataContract]
[XmlRoot("DeletedText", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.DeletedText))]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public partial class DeletedText : TextualElement<DXW.DeletedText>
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