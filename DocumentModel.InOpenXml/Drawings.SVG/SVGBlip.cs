namespace DocumentModel.Drawings.SVG;

/// <summary>
///   Defines the SVGBlip Class.
/// </summary>
[OpenXmlType(typeof(DXO19DS.SVGBlip))]
[DataContract]
[XmlRoot("SVGBlip", Namespace = "DocumentModel.Drawings.SVG")]
public partial class SVGBlip: ModelElement<DXO19DS.SVGBlip>
{
  /// <summary>
  ///   Embedded Picture Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DS.SVGBlip.Embed))]
  public string? Embed
  {
    get => GetStringProperty(ref _Embed, GetBackstageElement()?.Embed);
    set => UpdateStringField(ref _Embed, value);
  }

  private string? _Embed;

  /// <summary>
  ///   Linked Picture Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO19DS.SVGBlip.Link))]
  public string? Link
  {
    get => GetStringProperty(ref _Link, GetBackstageElement()?.Link);
    set => UpdateStringField(ref _Link, value);
  }

  private string? _Link;
}