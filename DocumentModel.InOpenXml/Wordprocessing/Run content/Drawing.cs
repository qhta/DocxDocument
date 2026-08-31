namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a drawing object in a WordprocessingML document, such as an image, chart, or diagram, that can be
/// anchored or positioned inline with text.
/// </summary>
/// <remarks>A Drawing element can contain either an anchor or an inline drawing, but not both. Anchored drawings
/// are positioned relative to the page or paragraph and can float, while inline drawings are placed directly within the
/// text flow. This class provides access to the underlying Open XML drawing structure and allows manipulation of
/// drawing properties within a WordprocessingML document.</remarks>
[DataContract]
[XmlRoot("Drawing", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.Drawing))]
public class Drawing : ModelElement<DXW.Drawing>
{
  /// <summary>
  /// Anchor of the drawing, which determines how the drawing is positioned relative to the text. 
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Drawing.Anchor))]
  public DMWD.Anchor? Anchor
  {
    get => _Anchor ??= (DMWD.Anchor?)GetProperty<DMWD.Anchor>(GetBackstageElement()?.Anchor);
    set => UpdateField(ref _Anchor, value, nameof(Anchor));
  }

  private DMWD.Anchor? _Anchor;

  /// <summary>
  /// Inline drawing, which is positioned directly in the text flow and moves with the surrounding text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Drawing.Inline))]
  public DMWD.Inline? Inline
  {
    get => _Inline ??= (DMWD.Inline?)GetProperty<DMWD.Inline>(GetBackstageElement()?.Inline);
    set => UpdateField(ref _Inline, value, nameof(Inline));
  }
  private DMWD.Inline? _Inline;
}