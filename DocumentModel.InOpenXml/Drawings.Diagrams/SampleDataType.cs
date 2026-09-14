namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Defines the SampleDataType Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.DataModel</description></item>
/// </list>
/// </remarks>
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
    get => GetProperty<bool>(ref _UseDefault, GetBackstageObject()?.UseDefault);
    set => SetProperty(ref _UseDefault, value);
  }
  private bool? _UseDefault;

  /// <summary>
  ///   Data Model.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.SampleDataType.DataModel))]
  public DataModel? DataModel
  {
    get => GetProperty<DataModel>(ref _DataModel, GetBackstageObject()?.DataModel);
    set => SetProperty(ref _DataModel, value);
  }
  private DataModel? _DataModel;
}
