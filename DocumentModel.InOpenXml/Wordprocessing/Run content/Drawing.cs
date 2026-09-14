namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a drawing object in a WordprocessingML document, such as an image, chart, or diagram, that can be
/// anchored or positioned inline with text.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Drawings.Anchor</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.Inline</description></item>
/// </list>
/// </remarks>
/// <remarks>A Drawing element can contain either an anchor or an inline drawing, but not both. Anchored drawings
/// are positioned relative to the page or paragraph and can float, while inline drawings are placed directly within the
/// text flow. This class provides access to the underlying Open XML drawing structure and allows manipulation of
/// drawing properties within a WordprocessingML document.</remarks>
[DataContract]
[XmlRoot("Drawing", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.Drawing))]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(EmbeddedObject))]
[ChildOf(typeof(Run))]
public class Drawing : ModelElement<DXW.Drawing>, IChildItem<Run>
{
  /// <summary>
  /// Anchor of the drawing, which determines how the drawing is positioned relative to the text. 
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Drawing.Anchor))]
  public DMWD.Anchor? Anchor
  {
    get => GetProperty<DMWD.Anchor>(ref _Anchor, GetBackstageObject()?.Anchor);
    set => SetProperty(ref _Anchor, value);
  }
  private DMWD.Anchor? _Anchor;

  /// <summary>
  /// Inline drawing, which is positioned directly in the text flow and moves with the surrounding text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Drawing.Inline))]
  public DMWD.Inline? Inline
  {
    get => GetProperty<DMWD.Inline>(ref _Inline, GetBackstageObject()?.Inline);
    set => SetProperty(ref _Inline, value);
  }
  private DMWD.Inline? _Inline;
}
