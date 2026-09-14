namespace DocumentModel.Drawings;

/// <summary>
///   Represents a graphic object, containing graphic data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.GraphicData</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Graphic))]
[DataContract]
[XmlRoot("Graphic", Namespace = "DocumentModel.Drawings")]
public partial class Graphic: ModelElement<DXD.Graphic>
{
  /// <summary>
  ///   Data associated with the graphic object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Graphic.GraphicData))]
  public GraphicData? GraphicData
  {
    get => GetProperty<GraphicData>(ref _GraphicData, GetBackstageObject()?.GraphicData);
    set => SetProperty(ref _GraphicData, value);
  }
  private GraphicData? _GraphicData;
}
