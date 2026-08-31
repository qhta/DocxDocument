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
    get => _ChartText ??= (ChartText?)GetProperty<ChartText?>(GetBackstageElement()?.ChartText);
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
    get => _Layout ??= (Layout?)GetProperty<Layout?>(GetBackstageElement()?.Layout);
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
    get => _Overlay ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Overlay);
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
    get => _ChartShapeProperties ??= (ChartShapeProperties?)GetProperty<ChartShapeProperties?>(GetBackstageElement()?.ChartShapeProperties);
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
    get => _TextProperties ??= (TextProperties?)GetProperty<TextProperties?>(GetBackstageElement()?.TextProperties);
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
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}