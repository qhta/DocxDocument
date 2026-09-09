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
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Image Transparency Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.ChromAKey))]
  public string? ChromAKey
  {
    get => GetProperty(ref _ChromAKey, GetBackstageElement()?.ChromAKey);
    set => SetProperty(ref _ChromAKey, value);
  }
  private string? _ChromAKey;

  /// <summary>
  ///   Image Left Crop
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.CropLeft))]
  public string? CropLeft
  {
    get => GetProperty(ref _CropLeft, GetBackstageElement()?.CropLeft);
    set => SetProperty(ref _CropLeft, value);
  }
  private string? _CropLeft;

  /// <summary>
  ///   Image Top Crop
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.CropTop))]
  public string? CropTop
  {
    get => GetProperty(ref _CropTop, GetBackstageElement()?.CropTop);
    set => SetProperty(ref _CropTop, value);
  }
  private string? _CropTop;

  /// <summary>
  ///   Image Right Crop
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.CropRight))]
  public string? CropRight
  {
    get => GetProperty(ref _CropRight, GetBackstageElement()?.CropRight);
    set => SetProperty(ref _CropRight, value);
  }
  private string? _CropRight;

  /// <summary>
  ///   Image Bottom Crop
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.CropBottom))]
  public string? CropBottom
  {
    get => GetProperty(ref _CropBottom, GetBackstageElement()?.CropBottom);
    set => SetProperty(ref _CropBottom, value);
  }
  private string? _CropBottom;

  /// <summary>
  ///   Image Intensity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Gain))]
  public string? Gain
  {
    get => GetProperty(ref _Gain, GetBackstageElement()?.Gain);
    set => SetProperty(ref _Gain, value);
  }
  private string? _Gain;

  /// <summary>
  ///   Image Brightness
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.BlackLevel))]
  public string? BlackLevel
  {
    get => GetProperty(ref _BlackLevel, GetBackstageElement()?.BlackLevel);
    set => SetProperty(ref _BlackLevel, value);
  }
  private string? _BlackLevel;

  /// <summary>
  ///   Image Gamma Correction
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Gamma))]
  public string? Gamma
  {
    get => GetProperty(ref _Gamma, GetBackstageElement()?.Gamma);
    set => SetProperty(ref _Gamma, value);
  }
  private string? _Gamma;

  /// <summary>
  ///   Image Grayscale Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Grayscale))]
  public Boolean? Grayscale
  {
    get => GetProperty(ref _Grayscale, GetBackstageElement()?.Grayscale);
    set => SetProperty(ref _Grayscale, value);
  }
  private Boolean? _Grayscale;

  /// <summary>
  ///   Image Bilevel Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.BiLevel))]
  public bool? BiLevel
  {
    get => GetProperty(ref _BiLevel, GetBackstageElement()?.BiLevel);
    set => SetProperty(ref _BiLevel, value);
  }
  private bool? _BiLevel;

  /// <summary>
  ///   Embossed Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.EmbossColor))]
  public VmlColor? EmbossColor
  {
    get => GetProperty(ref _EmbossColor, GetBackstageElement()?.EmbossColor);
    set => SetProperty(ref _EmbossColor, value);
  }
  private VmlColor? _EmbossColor;

  /// <summary>
  ///   Black Recoloring Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.RecolorTarget))]
  public VmlColor? RecolorTarget
  {
    get => GetProperty(ref _RecolorTarget, GetBackstageElement()?.RecolorTarget);
    set => SetProperty(ref _RecolorTarget, value);
  }
  private VmlColor? _RecolorTarget;

  /// <summary>
  ///   Image Data Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageElement()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   Detect Mouse Click
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.DetectMouseClick))]
  public bool? DetectMouseClick
  {
    get => GetProperty(ref _DetectMouseClick, GetBackstageElement()?.DetectMouseClick);
    set => SetProperty(ref _DetectMouseClick, value);
  }
  private bool? _DetectMouseClick;

  /// <summary>
  ///   Relationship to Part
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.RelId))]
  public string? RelId
  {
    get => GetProperty(ref _RelId, GetBackstageElement()?.RelId);
    set => SetProperty(ref _RelId, value);
  }
  private string? _RelId;

  /// <summary>
  ///   Explicit Relationship to Image Data
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.RelationshipId))]
  public string? RelationshipId
  {
    get => GetProperty(ref _RelationshipId, GetBackstageElement()?.RelationshipId);
    set => SetProperty(ref _RelationshipId, value);
  }
  private string? _RelationshipId;

  /// <summary>
  ///   Explicit Relationship to Alternate Image Data
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.Picture))]
  public string? Picture
  {
    get => GetProperty(ref _Picture, GetBackstageElement()?.Picture);
    set => SetProperty(ref _Picture, value);
  }
  private string? _Picture;

  /// <summary>
  ///   Explicit Relationship to IHyperlink Target
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.ImageData.RelHref))]
  public string? RelHref
  {
    get => GetProperty(ref _RelHref, GetBackstageElement()?.RelHref);
    set => SetProperty(ref _RelHref, value);
  }
  private string? _RelHref;
}