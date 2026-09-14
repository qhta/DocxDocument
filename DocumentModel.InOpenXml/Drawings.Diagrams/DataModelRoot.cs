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
[OpenXmlType(typeof(DXDD.DataModelRoot))]
[DataContract]
[XmlRoot("DataModelRoot", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class DataModelRoot: ModelElement<DXDD.DataModelRoot>
{
  /// <summary>
  ///   Point List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.PointList))]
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
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.ConnectionList))]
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
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.Background))]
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
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.Whole))]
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
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.DataModelExtensionList))]
  public DataModelExtensionList? DataModelExtensionList
  {
    get => GetProperty<DataModelExtensionList>(ref _DataModelExtensionList, GetBackstageObject()?.DataModelExtensionList);
    set => SetProperty(ref _DataModelExtensionList, value);
  }
  private DataModelExtensionList? _DataModelExtensionList;
}
