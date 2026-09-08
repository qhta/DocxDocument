namespace DocumentModel.Drawings;
/// <summary>
///   Represents data for a graphic object, including its Uniform Resource Identifier.
/// </summary>
[OpenXmlType(typeof(DXD.GraphicData))]
[DataContract]
[XmlRoot("GraphicData", Namespace = "DocumentModel.Drawings")]
public partial class GraphicData : ModelElementWithItems<DXD.GraphicData>
{
  public GraphicData() { }

  /// <summary>
  ///   Uniform Resource Identifier for the graphic object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicData.Uri))]
  public string? UriString
  {
    get => GetProperty(ref _UriString, GetBackstageElement()?.Uri);
    set => UpdateField(ref _UriString, value);
  }
  private string? _UriString;
}