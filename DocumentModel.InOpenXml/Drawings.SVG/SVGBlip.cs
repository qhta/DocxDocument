namespace DocumentModel.Drawings.SVG;

/// <summary>
///   Defines the SVGBlip Class.
/// </summary>
[OpenXmlType(typeof(DXO19DS.SVGBlip))]
[DataContract]
[XmlRoot("SVGBlip", Namespace = "DocumentModel.Drawings.SVG")]
[ChildOf(typeof(DMD.BlipExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class SVGBlip: ModelElement<DXO19DS.SVGBlip>
{
  /// <summary>
  ///   Embedded Picture Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DS.SVGBlip.Embed))]
  public string? Embed
  {
    get => GetProperty(ref _Embed, GetBackstageObject()?.Embed);
    set => SetProperty(ref _Embed, value);
  }
  private string? _Embed;

  /// <summary>
  ///   Linked Picture Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DS.SVGBlip.Link))]
  public string? Link
  {
    get => GetProperty(ref _Link, GetBackstageObject()?.Link);
    set => SetProperty(ref _Link, value);
  }
  private string? _Link;
}