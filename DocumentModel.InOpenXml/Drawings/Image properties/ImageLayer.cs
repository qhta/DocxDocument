namespace DocumentModel.Drawings;
/// <summary>
/// Represents an image layer, which includes an embedded image reference, a collection of image effects, and additional properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ImageEffect</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10D.ImageLayer))]
[DataContract]
[XmlRoot("ImageLayer", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageProperties))]
public partial class ImageLayer : ModelElementCollection<ImageEffect, DXO10D.ImageLayer, DXO10D.ImageEffect>
{
  /// <summary>
  /// Embedded image relationship ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageLayer.Embed))]
  public string? Embed
  {
    get => GetProperty(ref _Embed, GetBackstageObject(), "Embed");
    set => SetProperty(ref _Embed, value, "Embed");
  }
  private string? _Embed;

}
