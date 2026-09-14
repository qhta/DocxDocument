namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Title.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Layout</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Title))]
[DataContract]
[XmlRoot("Title", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(CategoryAxis))]
[ChildOf(typeof(Chart))]
[ChildOf(typeof(DateAxis))]
[ChildOf(typeof(SeriesAxis))]
[ChildOf(typeof(ValueAxis))]
public partial class Title: ModelElement<DXDC.Title>
{
  /// <summary>
  ///   Chart Text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Title.ChartText))]
  public ChartText? ChartText
  {
    get => GetProperty<ChartText>(ref _ChartText, GetBackstageObject()?.ChartText);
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
    get => GetProperty<Layout>(ref _Layout, GetBackstageObject()?.Layout);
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
    get => GetProperty<bool>(ref _Overlay, GetBackstageObject()?.Overlay);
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
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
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
    get => GetProperty<TextProperties>(ref _TextProperties, GetBackstageObject()?.TextProperties);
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
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
