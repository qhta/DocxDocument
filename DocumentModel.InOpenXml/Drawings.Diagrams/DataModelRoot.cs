namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Data Model.
/// </summary>
[OpenXmlType(typeof(DXDD.DataModelRoot))]
[DataContract]
[XmlRoot("DataModelRoot", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class DataModelRoot: ModelElement<DXDD.DataModelRoot>
{
  /// <summary>
  ///   Point List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.PointList))]
  public PointList? PointList
  {
    get => _PointList ??= (PointList?)GetProperty<PointList?>(GetBackstageElement()?.PointList);
    set => UpdateField(ref _PointList, value, nameof(PointList));
  }

  private PointList? _PointList;

  /// <summary>
  ///   Connection List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.ConnectionList))]
  public ConnectionList? ConnectionList
  {
    get => _ConnectionList ??= (ConnectionList?)GetProperty<ConnectionList?>(GetBackstageElement()?.ConnectionList);
    set => UpdateField(ref _ConnectionList, value, nameof(ConnectionList));
  }

  private ConnectionList? _ConnectionList;

  /// <summary>
  ///   Background Formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.Background))]
  public Background? Background
  {
    get => _Background ??= (Background?)GetProperty<Background?>(GetBackstageElement()?.Background);
    set => UpdateField(ref _Background, value, nameof(Background));
  }

  private Background? _Background;

  /// <summary>
  ///   Whole E2O Formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.Whole))]
  public Whole? Whole
  {
    get => _Whole ??= (Whole?)GetProperty<Whole?>(GetBackstageElement()?.Whole);
    set => UpdateField(ref _Whole, value, nameof(Whole));
  }

  private Whole? _Whole;

  /// <summary>
  ///   DataModelExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.DataModelRoot.DataModelExtensionList))]
  public DataModelExtensionList? DataModelExtensionList
  {
    get => _DataModelExtensionList ??=
      (DataModelExtensionList?)GetProperty<DataModelExtensionList?>(GetBackstageElement()?.DataModelExtensionList);
    set => UpdateField(ref _DataModelExtensionList, value, nameof(DataModelExtensionList));
  }

  private DataModelExtensionList? _DataModelExtensionList;
}