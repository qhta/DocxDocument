namespace DocumentModel.Drawings;

/// <summary>
///   Represents a hyperlink action in DrawingML that is triggered when a drawing object is hovered over with the mouse, supporting optional embedded sound and extension data.
///   Enables interactive behaviors and multimedia feedback for shapes and images in Office documents.
/// </summary>
[OpenXmlType(typeof(DXD.HyperlinkOnMouseOver))]
[DataContract]
[XmlRoot("HyperlinkOnMouseOver", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartsStyle.TextCharacterPropertiesType))]
[ChildOf(typeof(DefaultRunProperties))]
[ChildOf(typeof(EndParagraphRunProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(TextCharacterPropertiesType))]
public partial class HyperlinkOnMouseOver: ModelElement<DXD.HyperlinkOnMouseOver>, IExtendableHyperlinkElement
{
  /// <summary>
  ///   Embedded sound to play when the hyperlink is activated on mouse over, providing audio feedback for interactive elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkOnMouseOver.HyperlinkSound))]
  public EmbeddedWavAudioFileType? HyperlinkSound
  {
    get => GetProperty<EmbeddedWavAudioFileType>(ref _HyperlinkSound, GetBackstageObject()?.HyperlinkSound);
    set => SetProperty(ref _HyperlinkSound, value);
  }
  private EmbeddedWavAudioFileType? _HyperlinkSound;

  /// <summary>
  ///   List of extension elements for the mouse-over hyperlink, supporting extensibility and application-specific hyperlink data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkOnMouseOver.HyperlinkExtensionList))]
  public HyperlinkExtensionList? HyperlinkExtensionList
  {
    get => GetProperty<HyperlinkExtensionList>(ref _HyperlinkExtensionList, GetBackstageObject()?.HyperlinkExtensionList);
    set => SetProperty(ref _HyperlinkExtensionList, value);
  }
  private HyperlinkExtensionList? _HyperlinkExtensionList;
}