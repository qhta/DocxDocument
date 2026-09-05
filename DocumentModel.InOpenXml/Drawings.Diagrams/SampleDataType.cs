namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Defines the SampleDataType Class.
/// </summary>
[OpenXmlType(typeof(DXDD.SampleDataType))]
[DataContract]
[XmlRoot("SampleDataType", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class SampleDataType: ModelElement<DXDD.SampleDataType>
{
  /// <summary>
  ///   Use Default
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.SampleDataType.UseDefault))]
  public bool? UseDefault
  {
    get => GetValueProperty<bool>(ref _UseDefault, GetBackstageElement()?.UseDefault);
    set => UpdateField(ref _UseDefault, value);
  }

  private bool? _UseDefault;

  /// <summary>
  ///   Data Model.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.SampleDataType.DataModel))]
  public DataModel? DataModel
  {
    get => GetProperty<DataModel>(ref _DataModel, GetBackstageElement()?.DataModel);
    set => UpdateField(ref _DataModel, value);
  }

  private DataModel? _DataModel;
}