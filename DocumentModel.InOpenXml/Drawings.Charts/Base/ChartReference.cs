namespace DocumentModel.Drawings.Charts;

/// <summary>
/// Represents a reference to a chart within a drawing, allowing for the inclusion of chart data and properties in the document.
/// </summary>
[OpenXmlType(typeof(DXDC.ChartReference))]
[DataContract]
[XmlRoot("ChartReference", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DMD.GraphicData))]
public class ChartReference: ModelElement<DXDC.ChartReference>
{
  /// <summary>
  /// Identifier of the chart being referenced. This ID is used to link the chart reference to the actual chart data and properties within the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartReference.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;
}