namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Data Model.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Background</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.ConnectionList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.DataModelExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.PointList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.Whole</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.DataModel))]
[DataContract]
[XmlRoot("DataModel", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(ColorData))]
[ChildOf(typeof(SampleData))]
[ChildOf(typeof(SampleDataType))]
[ChildOf(typeof(StyleData))]
public partial class DataModel: ModelElement<DXDD.DataModel>
{
  /// <summary>
  ///   Point List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModel.PointList))]
  public PointList? PointList
  {
    get => GetProperty<PointList>(ref _PointList, GetBackstageObject()?.PointList);
    set => SetProperty(ref _PointList, value);
  }
  private PointList? _PointList;

  /// <summary>
  ///   Connection List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModel.ConnectionList))]
  public ConnectionList? ConnectionList
  {
    get => GetProperty<ConnectionList>(ref _ConnectionList, GetBackstageObject()?.ConnectionList);
    set => SetProperty(ref _ConnectionList, value);
  }
  private ConnectionList? _ConnectionList;

  /// <summary>
  ///   Background Formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModel.Background))]
  public Background? Background
  {
    get => GetProperty<Background>(ref _Background, GetBackstageObject()?.Background);
    set => SetProperty(ref _Background, value);
  }
  private Background? _Background;

  /// <summary>
  ///   Whole E2O Formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModel.Whole))]
  public Whole? Whole
  {
    get => GetProperty<Whole>(ref _Whole, GetBackstageObject()?.Whole);
    set => SetProperty(ref _Whole, value);
  }
  private Whole? _Whole;

  /// <summary>
  ///   DataModelExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModel.DataModelExtensionList))]
  public DataModelExtensionList? DataModelExtensionList
  {
    get => GetProperty<DataModelExtensionList>(ref _DataModelExtensionList, GetBackstageObject()?.DataModelExtensionList);
    set => SetProperty(ref _DataModelExtensionList, value);
  }
  private DataModelExtensionList? _DataModelExtensionList;
}
