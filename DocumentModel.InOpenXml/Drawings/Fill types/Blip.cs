namespace DocumentModel.Drawings;
/// <summary>
/// Represents a blip (binary large image or picture), providing references and effects for embedded or linked images in a drawing.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.AlphaBiLevel</description></item>
/// <item><description>DocumentModel.Drawings.AlphaInverse</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulationEffect</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulationFixed</description></item>
/// <item><description>DocumentModel.Drawings.AlphaReplace</description></item>
/// <item><description>DocumentModel.Drawings.BiLevel</description></item>
/// <item><description>DocumentModel.Drawings.BlipExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Blur</description></item>
/// <item><description>DocumentModel.Drawings.ColorChange</description></item>
/// <item><description>DocumentModel.Drawings.ColorReplacement</description></item>
/// <item><description>DocumentModel.Drawings.Duotone</description></item>
/// <item><description>DocumentModel.Drawings.FillOverlay</description></item>
/// <item><description>DocumentModel.Drawings.Grayscale</description></item>
/// <item><description>DocumentModel.Drawings.Hsl</description></item>
/// <item><description>DocumentModel.Drawings.LuminanceEffect</description></item>
/// <item><description>DocumentModel.Drawings.TintEffect</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Blip))]
[DataContract]
[XmlRoot("Blip", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BlipFill))]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(PictureBullet))]
[ChildOf(typeof(DMD.Pictures.BlipFill))]
public partial class Blip : ModelElement<DXD.Blip>
{
  /// <summary>
  /// Gets or sets the reference to an embedded picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blip.Embed))]
  public string? Embed { get => GetProperty(ref _Embed); set => SetProperty(ref _Embed, value); }
  private string? _Embed;

  /// <summary>
  /// Gets or sets the reference to a linked picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blip.Link))]
  public string? Link { get => GetProperty(ref _Link); set => SetProperty(ref _Link, value); }
  private string? _Link;

  /// <summary>
  /// Gets or sets the compression state for the blip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Blip.CompressionState))]
  public BlipCompression? CompressionState
  {
    get => GetProperty(ref _CompressionState); set => SetProperty(ref _CompressionState, value);
  }
  private BlipCompression? _CompressionState;

  /// <summary>
  /// Collection of image transformation operations that can be applied to the base image.
  /// </summary>
  public BlipEffects BlipEffects =>
    _BlipEffects ??= new BlipEffects(this, GetBackstageObject(true)!);
  private BlipEffects? _BlipEffects;

  /// <summary>
  /// Adds an effect definition to the <see cref="BlipEffects"/> collection.
  /// This method is needed by XmlSerialization
  /// </summary>
  /// <param name="effect">The effect to add.</param>
  public void Add(Effect effect)
  {
    BlipEffects.Add(effect);
  }

  /// <summary>
  /// List of extensions for the blip.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipExtensionList), Order = Int32.MaxValue)]
  public BlipExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList); 
    set => SetProperty(ref _ExtensionList, value);
  }
  private BlipExtensionList? _ExtensionList;

}