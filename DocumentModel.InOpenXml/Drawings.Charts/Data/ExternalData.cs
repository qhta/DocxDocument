namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents external data referenced by a chart.
///   This class defines the relationship to the external data source and whether it should update automatically.
/// </summary>
[OpenXmlType(typeof(DXDC.ExternalData))]
[DataContract]
[XmlRoot("ExternalData", Namespace = "DocumentModel.Drawings.Charts")]
public partial class ExternalData: ModelElement<DXDC.ExternalData>
{
  /// <summary>
  ///   Relationship reference identifier to the external data part.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ExternalData.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Indicates whether the data source updates automatically when the chart is refreshed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ExternalData.AutoUpdate))]
  public bool? AutoUpdate
  {
    get => GetValueProperty<bool>(ref _AutoUpdate, GetBackstageElement()?.AutoUpdate);
    set => UpdateField(ref _AutoUpdate, value);
  }

  private bool? _AutoUpdate;
}