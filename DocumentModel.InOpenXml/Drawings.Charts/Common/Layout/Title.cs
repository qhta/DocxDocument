namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Title.
/// </summary>
[OpenXmlType(typeof(DXDC.Title))]
[DataContract]
[XmlRoot("Title", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Title: ModelElement<DXDC.Title>
{
  /// <summary>
  ///   Chart Text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Title.ChartText))]
  public ChartText? ChartText
  {
    get => GetProperty<ChartText>(ref _ChartText, GetBackstageElement()?.ChartText);
    set => SetProperty(ref _ChartText, value);
  }
  private ChartText? _ChartText;

  /// <summary>
  ///   Layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Title.Layout))]
  public Layout? Layout
  {
    get => GetProperty<Layout>(ref _Layout, GetBackstageElement()?.Layout);
    set => SetProperty(ref _Layout, value);
  }
  private Layout? _Layout;

  /// <summary>
  ///   Overlay.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Title.Overlay))]
  public bool? Overlay
  {
    get => GetProperty<bool>(ref _Overlay, GetBackstageElement()?.Overlay);
    set => SetProperty(ref _Overlay, value);
  }
  private bool? _Overlay;

  /// <summary>
  ///   ChartShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Title.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageElement()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   TextProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Title.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetProperty<TextProperties>(ref _TextProperties, GetBackstageElement()?.TextProperties);
    set => SetProperty(ref _TextProperties, value);
  }
  private TextProperties? _TextProperties;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Title.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}