namespace DocumentModel.Drawings;

/// <summary>
/// Represents image properties for a drawing element, including image layers, adjustments, effects, and extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ImageLayer</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10D.ImageProperties))]
[DataContract]
[XmlRoot("ImageProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BlipExtension))]
[ChildOf(typeof(GraphicData))]
public partial class ImageProperties: ModelElement<DXO10D.ImageProperties>
{
  /// <summary>
  /// Image layer, which defines the base image and its properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageProperties.ImageLayer))]
  public ImageLayer? ImageLayer
  {
    get => GetProperty<ImageLayer>(ref _ImageLayer, GetBackstageObject()?.ImageLayer);
    set => SetProperty(ref _ImageLayer, value);
  }
  private ImageLayer? _ImageLayer;

  /// <summary>
  /// Brightness and contrast adjustment for the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.BrightnessContrast))]
  public BrightnessContrast? BrightnessContrast
  {
    get => GetElement<BrightnessContrast?, DXO10D.BrightnessContrast>(ref _BrightnessContrast, GetBackstageObject());
    set => SetProperty(ref _BrightnessContrast, value);
  }
  private BrightnessContrast? _BrightnessContrast;

  /// <summary>
  /// Image effect applied to the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.ImageEffect))]
  public ImageEffect? ImageEffect
  {
    get => GetElement<ImageEffect?, DXO10D.ImageEffect>(ref _ImageEffect, GetBackstageObject());
    set => SetProperty(ref _ImageEffect, value);
  }
  private ImageEffect? _ImageEffect;

  /// <summary>
  /// List of visual effects applied to the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
