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
    set => UpdateField(ref _ChartText, value, nameof(ChartText));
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
    set => UpdateField(ref _Layout, value, nameof(Layout));
  }

  private Layout? _Layout;

  /// <summary>
  ///   Overlay.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Title.Overlay))]
  public bool? Overlay
  {
    get => _Overlay ??= GetValueProperty<bool>(GetBackstageElement()?.Overlay);
    set => UpdateField(ref _Overlay, value, nameof(Overlay));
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
    set => UpdateField(ref _ChartShapeProperties, value, nameof(ChartShapeProperties));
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
    set => UpdateField(ref _TextProperties, value, nameof(TextProperties));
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
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}