namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a collection of data labels.
///   This extension allows adding new properties or behaviors to data labels, such as advanced formatting or layout options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabelFieldTable</description></item>
/// <item><description>DocumentModel.Drawings.ChartsStyle.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DLblExtension))]
[DataContract]
[XmlRoot("DataLabelsExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DataLabelsExtension : Extension<DXDC.DLblExtension>
{
  /// <summary>
  ///   Chart Text, specifying the text content for the data labels extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.Layout))]
  public ChartText? ChartText
  {
    get => GetElement<ChartText?, DXO13DC.Layout>(ref _ChartText, GetBackstageObject());
    set => SetProperty(ref _ChartText, value);
  }
  private ChartText? _ChartText;

  /// <summary>
  ///   Data Label Field Table, defining custom fields for the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.DataLabelFieldTable))]
  public DataLabelFieldTable? DataLabelFieldTable
  {
    get => GetElement<DataLabelFieldTable?, DXO13DC.DataLabelFieldTable>(ref _DataLabelFieldTable, GetBackstageObject());
    set => SetProperty(ref _DataLabelFieldTable, value);
  }
  private DataLabelFieldTable? _DataLabelFieldTable;

  /// <summary>
  ///   Indicates whether the data labels range is shown.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.ShowDataLabelsRange))]
  public bool? ShowDataLabelsRange
  {
    get => GetElement<bool?, DXO13DC.ShowDataLabelsRange>(ref _ShowDataLabelsRange, GetBackstageObject());
    set => SetProperty(ref _ShowDataLabelsRange, value);
  }
  private bool? _ShowDataLabelsRange;

  /// <summary>
  ///   Shape properties for the data labels extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.ShapeProperties))]
  [OpenXmlType(typeof(DXO13DC.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties?, DXO13DC.ShapeProperties>(ref _ShapeProperties, GetBackstageObject());
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Layout configuration for the data labels extension.
  /// </summary>
  [DataMember]
  [OpenXmlType(typeof(DXO13DC.Layout))]
  [OpenXmlElement(typeof(DXO13DC.Layout))]
  public Layout? Layout
  {
    get => GetElement<Layout?, DXO13DC.Layout>(ref _Layout, GetBackstageObject());
    set => SetProperty(ref _Layout, value);
  }
  private Layout? _Layout;

  /// <summary>
  ///   Indicates whether leader lines are shown.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.ShapeProperties))]
  public bool? ShowLeaderLines
  {
    get => GetElement<bool?, DXO13DC.ShapeProperties>(ref _ShowLeaderLines, GetBackstageObject());
    set => SetProperty(ref _ShowLeaderLines, value);
  }
  private bool? _ShowLeaderLines;

  /// <summary>
  ///   Leader lines configuration for the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlIndirectElement(typeof(DXO13DC.LeaderLines), typeof(DXDC.ChartShapeProperties))]
  [OpenXmlElement(typeof(DXO13DC.LeaderLines))]
  public ChartShapeProperties? LeaderLines
  {
    get => GetElement<ChartShapeProperties?, DXO13DC.LeaderLines>(ref _LeaderLines, GetBackstageObject());
    set => SetProperty(ref _LeaderLines, value);
  }
  private ChartShapeProperties? _LeaderLines;
}
