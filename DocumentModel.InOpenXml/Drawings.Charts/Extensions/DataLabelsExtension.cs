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
    get => GetElement(ref _ChartText, GetBackstageObject(), typeof(DXO13DC.Layout));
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
    get => GetElement(ref _DataLabelFieldTable, GetBackstageObject(), typeof(DXO13DC.DataLabelFieldTable));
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
    get => GetElement(ref _ShowDataLabelsRange, GetBackstageObject(), typeof(DXO13DC.ShowDataLabelsRange));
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
    get => GetElement(ref _ShapeProperties, GetBackstageObject(), typeof(DXO13DC.ShapeProperties));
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
    get => GetElement(ref _Layout, GetBackstageObject(), typeof(DXO13DC.Layout));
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
    get => GetElement(ref _ShowLeaderLines, GetBackstageObject(), typeof(DXO13DC.ShapeProperties));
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
    get => GetElement(ref _LeaderLines, GetBackstageObject(), typeof(DXO13DC.LeaderLines));
    set => SetProperty(ref _LeaderLines, value);
  }
  private ChartShapeProperties? _LeaderLines;
}
