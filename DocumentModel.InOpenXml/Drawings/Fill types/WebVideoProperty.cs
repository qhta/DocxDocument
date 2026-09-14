namespace DocumentModel.Drawings;
/// <summary>
/// Represents properties for an embedded web video, including HTML markup and display dimensions.
/// </summary>
[OpenXmlType(typeof(DXO13WD.WebVideoProperty))]
[DataContract]
[XmlRoot("WebVideoProperty", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BlipExtension))]
[ChildOf(typeof(GraphicData))]
public partial class WebVideoProperty : ModelElement<DXO13WD.WebVideoProperty>
{
  /// <summary>
  /// Gets or sets the embedded HTML markup used to render the web video.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WD.WebVideoProperty.EmbeddedHtml))]
  public string? EmbeddedHtml
  {
    get => GetProperty(ref _EmbeddedHtml, GetBackstageObject()?.EmbeddedHtml);
    set => SetProperty(ref _EmbeddedHtml, value);
  }
  private string? _EmbeddedHtml;

  /// <summary>
  /// Gets or sets the height of the web video display area, in pixels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WD.WebVideoProperty.Height))]
  public UInt32? Height
  {
    get => GetProperty(ref _Height, GetBackstageObject()?.Height);
    set => SetProperty(ref _Height, value);
  }
  private UInt32? _Height;

  /// <summary>
  /// Gets or sets the width of the web video display area, in pixels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WD.WebVideoProperty.Width))]
  public UInt32? Width
  {
    get => GetProperty(ref _Width, GetBackstageObject()?.Width);
    set => SetProperty(ref _Width, value);
  }
  private UInt32? _Width;
}