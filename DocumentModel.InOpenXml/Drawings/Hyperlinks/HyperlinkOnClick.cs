namespace DocumentModel.Drawings;

/// <summary>
///   Represents a hyperlink action in DrawingML that is triggered when a drawing object is clicked, supporting optional embedded sound and extension data.
///   Enables interactive behaviors and multimedia feedback for shapes and images in Office documents when the object is clicked.
/// </summary>
[OpenXmlType(typeof(DXD.HyperlinkOnClick))]
[DataContract]
[XmlRoot("HyperlinkOnClick", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualDrawingProperties))]
[ChildOf(typeof(DMD.ChartDrawings.NonVisualDrawingProperties))]
[ChildOf(typeof(DMD.ChartsStyle.TextCharacterPropertiesType))]
[ChildOf(typeof(DefaultRunProperties))]
[ChildOf(typeof(DMD.Diagrams.NonVisualDrawingProperties))]
[ChildOf(typeof(EndParagraphRunProperties))]
[ChildOf(typeof(NonVisualDrawingProperties))]
[ChildOf(typeof(DMDO.NonVisualDrawingProperties))]
[ChildOf(typeof(DMD.Pictures.NonVisualDrawingProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(TextCharacterPropertiesType))]
[ChildOf(typeof(DMWD.DocProperties))]
[ChildOf(typeof(DMWD.NonVisualDrawingProperties))]
public partial class HyperlinkOnClick: ModelElement<DXD.HyperlinkOnClick>, IExtendableHyperlinkElement
{
  /// <summary>
  ///   Embedded sound to play when the hyperlink is activated by a click, providing audio feedback for interactive elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkOnClick.HyperlinkSound))]
  public EmbeddedWavAudioFileType? HyperlinkSound
  {
    get => GetProperty<EmbeddedWavAudioFileType>(ref _HyperlinkSound, GetBackstageObject()?.HyperlinkSound);
    set => SetProperty(ref _HyperlinkSound, value);
  }
  private EmbeddedWavAudioFileType? _HyperlinkSound;

  /// <summary>
  ///   List of extension elements for the click hyperlink, supporting extensibility and application-specific hyperlink data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkOnClick.HyperlinkExtensionList))]
  public HyperlinkExtensionList? HyperlinkExtensionList
  {
    get => GetProperty<HyperlinkExtensionList>(ref _HyperlinkExtensionList, GetBackstageObject()?.HyperlinkExtensionList);
    set => SetProperty(ref _HyperlinkExtensionList, value);
  }
  private HyperlinkExtensionList? _HyperlinkExtensionList;
}