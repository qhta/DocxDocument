namespace DocumentModel.Vml;
/// <summary>
///   Defines the ImageData Class.
/// </summary>
[OpenXmlType(typeof(DXV.ImageData))]
[DataContract]
[XmlRoot("ImageData", Namespace = "DocumentModel.Vml")]
public partial class ImageData : ModelElement<DXV.ImageData>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Id))]
  public string? Id { get => _Id; set => UpdateStringField(ref _Id, value); }
  private string? _Id;

  /// <summary>
  ///   Image Transparency Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.ChromAKey))]
  public string? ChromAKey { get => _ChromAKey; set => UpdateStringField(ref _ChromAKey, value); }
  private string? _ChromAKey;

  /// <summary>
  ///   Image Left Crop
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.CropLeft))]
  public string? CropLeft { get => _CropLeft; set => UpdateStringField(ref _CropLeft, value); }
  private string? _CropLeft;

  /// <summary>
  ///   Image Top Crop
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.CropTop))]
  public string? CropTop { get => _CropTop; set => UpdateStringField(ref _CropTop, value); }
  private string? _CropTop;

  /// <summary>
  ///   Image Right Crop
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.CropRight))]
  public string? CropRight { get => _CropRight; set => UpdateStringField(ref _CropRight, value); }
  private string? _CropRight;

  /// <summary>
  ///   Image Bottom Crop
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.CropBottom))]
  public string? CropBottom { get => _CropBottom; set => UpdateStringField(ref _CropBottom, value); }
  private string? _CropBottom;

  /// <summary>
  ///   Image Intensity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Gain))]
  public string? Gain { get => _Gain; set => UpdateStringField(ref _Gain, value); }
  private string? _Gain;

  /// <summary>
  ///   Image Brightness
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.BlackLevel))]
  public string? BlackLevel { get => _BlackLevel; set => UpdateStringField(ref _BlackLevel, value); }
  private string? _BlackLevel;

  /// <summary>
  ///   Image Gamma Correction
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Gamma))]
  public string? Gamma { get => _Gamma; set => UpdateStringField(ref _Gamma, value); }
  private string? _Gamma;

  /// <summary>
  ///   Image Grayscale Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Grayscale))]
  public Boolean? Grayscale { get => _Grayscale; set => UpdateField(ref _Grayscale, value); }
  private Boolean? _Grayscale;

  /// <summary>
  ///   Image Bilevel Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.BiLevel))]
  public bool? BiLevel { get => _BiLevel; set => UpdateField(ref _BiLevel, value); }
  private bool? _BiLevel;

  /// <summary>
  ///   Embossed Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.EmbossColor))]
  public VmlColor? EmbossColor { get => _EmbossColor; set => UpdateField(ref _EmbossColor, value); }
  private VmlColor? _EmbossColor;

  /// <summary>
  ///   Black Recoloring Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.RecolorTarget))]
  public VmlColor? RecolorTarget { get => _RecolorTarget; set => UpdateField(ref _RecolorTarget, value); }
  private VmlColor? _RecolorTarget;

  /// <summary>
  ///   Image Data Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Title))]
  public string? Title { get => _Title; set => UpdateStringField(ref _Title, value); }
  private string? _Title;

  /// <summary>
  ///   Detect Mouse Click
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.DetectMouseClick))]
  public bool? DetectMouseClick { get => _DetectMouseClick; set => UpdateField(ref _DetectMouseClick, value); }
  private bool? _DetectMouseClick;

  /// <summary>
  ///   Relationship to Part
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.RelId))]
  public string? RelId { get => _RelId; set => UpdateStringField(ref _RelId, value); }
  private string? _RelId;

  /// <summary>
  ///   Explicit Relationship to Image Data
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.RelationshipId))]
  public string? RelationshipId { get => _RelationshipId; set => UpdateStringField(ref _RelationshipId, value); }
  private string? _RelationshipId;

  /// <summary>
  ///   Explicit Relationship to Alternate Image Data
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Picture))]
  public string? Picture { get => _Picture; set => UpdateStringField(ref _Picture, value); }
  private string? _Picture;

  /// <summary>
  ///   Explicit Relationship to IHyperlink Target
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.RelHref))]
  public string? RelHref { get => _RelHref; set => UpdateStringField(ref _RelHref, value); }
  private string? _RelHref;
}