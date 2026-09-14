namespace DocumentModel.Drawings;

/// <summary>
///   Represents a hyperlink action in DrawingML that is triggered when a drawing object is hovered over, supporting optional embedded sound and extension data.
///   Enables interactive behaviors and multimedia feedback for shapes and images in Office documents when the mouse pointer is over the object.
/// </summary>
[OpenXmlType(typeof(DXD.HyperlinkOnHover))]
[DataContract]
[XmlRoot("HyperlinkOnHover", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualDrawingProperties))]
[ChildOf(typeof(DMD.ChartDrawings.NonVisualDrawingProperties))]
[ChildOf(typeof(DMD.Diagrams.NonVisualDrawingProperties))]
[ChildOf(typeof(NonVisualDrawingProperties))]
[ChildOf(typeof(DMDO.NonVisualDrawingProperties))]
[ChildOf(typeof(DMD.Pictures.NonVisualDrawingProperties))]
[ChildOf(typeof(DMWD.DocProperties))]
[ChildOf(typeof(DMWD.NonVisualDrawingProperties))]
public partial class HyperlinkOnHover : ModelElement<DXD.HyperlinkOnHover>, IExtendableHyperlinkElement
{
  /// <summary>
  ///   Embedded sound to play when the hyperlink is activated on hover, providing audio feedback for interactive elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkOnHover.HyperlinkSound))]
  public EmbeddedWavAudioFileType? HyperlinkSound
  {
    get => GetProperty<EmbeddedWavAudioFileType>(ref _HyperlinkSound, GetBackstageObject()?.HyperlinkSound);
    set => SetProperty(ref _HyperlinkSound, value);
  }
  private EmbeddedWavAudioFileType? _HyperlinkSound;

  /// <summary>
  ///   List of extension elements for the hover hyperlink, supporting extensibility and application-specific hyperlink data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkOnHover.HyperlinkExtensionList))]
  public HyperlinkExtensionList? HyperlinkExtensionList
  {
    get => GetProperty<HyperlinkExtensionList>(ref _HyperlinkExtensionList, GetBackstageObject()?.HyperlinkExtensionList);
    set => SetProperty(ref _HyperlinkExtensionList, value);
  }
  private HyperlinkExtensionList? _HyperlinkExtensionList;
}