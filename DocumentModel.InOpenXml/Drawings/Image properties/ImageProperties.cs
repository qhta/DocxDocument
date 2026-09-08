namespace DocumentModel.Drawings;

/// <summary>
/// Represents image properties for a drawing element, including image layers, adjustments, effects, and extensions.
/// </summary>
[OpenXmlType(typeof(DXO10D.ImageProperties))]
[DataContract]
[XmlRoot("ImageProperties", Namespace = "DocumentModel.Drawings")]
public partial class ImageProperties: ModelElement<DXO10D.ImageProperties>, IExtendableElement
{
  /// <summary>
  /// Image layer, which defines the base image and its properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ImageProperties.ImageLayer))]
  public ImageLayer? ImageLayer
  {
    get => GetProperty<ImageLayer>(ref _ImageLayer, GetBackstageElement()?.ImageLayer);
    set => UpdateField(ref _ImageLayer, value);
  }
  private ImageLayer? _ImageLayer;

  /// <summary>
  /// Brightness and contrast adjustment for the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.BrightnessContrast))]
  public BrightnessContrast? BrightnessContrast
  {
    get => GetElement<BrightnessContrast?, DXO10D.BrightnessContrast>(ref _BrightnessContrast, GetBackstageElement());
    set => UpdateField(ref _BrightnessContrast, value);
  }
  private BrightnessContrast? _BrightnessContrast;

  /// <summary>
  /// Image effect applied to the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.ImageEffect))]
  public ImageEffect? ImageEffect
  {
    get => GetElement<ImageEffect?, DXO10D.ImageEffect>(ref _ImageEffect, GetBackstageElement());
    set => UpdateField(ref _ImageEffect, value);
  }
  private ImageEffect? _ImageEffect;

  /// <summary>
  /// List of visual effects applied to the image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}