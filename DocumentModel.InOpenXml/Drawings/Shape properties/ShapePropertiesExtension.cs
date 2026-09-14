namespace DocumentModel.Drawings;

/// <summary>
///   Represents an extension for shape properties, providing additional or hidden formatting and configuration options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HiddenEffectsProperties</description></item>
/// <item><description>DocumentModel.Drawings.HiddenLineProperties</description></item>
/// <item><description>DocumentModel.Drawings.HiddenScene3D</description></item>
/// <item><description>DocumentModel.Drawings.HiddenShape3D</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ShapePropertiesExtension))]
[DataContract]
[XmlRoot("ShapePropertiesExtension", Namespace = "DocumentModel.Drawings")]
public partial class ShapePropertiesExtension: ModelElement<DXD.ShapePropertiesExtension>, IExtension
{
  /// <summary>
  ///   Hidden fill formatting properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Fill))]
  public Fill? HiddenFillProperties
  {
    get => GetElement<Fill?, DXV.Fill>(ref _HiddenFillProperties, GetBackstageObject());
    set => SetProperty(ref _HiddenFillProperties, value);
  }
  private Fill? _HiddenFillProperties;

  /// <summary>
  ///   Hidden line formatting properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.HiddenLineProperties))]
  public HiddenLineProperties? HiddenLineProperties
  {
    get => GetElement<HiddenLineProperties?, DXO10D.HiddenLineProperties>(ref _HiddenLineProperties, GetBackstageObject());
    set => SetProperty(ref _HiddenLineProperties, value);
  }
  private HiddenLineProperties? _HiddenLineProperties;

  /// <summary>
  ///   Hidden effects formatting properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.HiddenEffectsProperties))]
  public HiddenEffectsProperties? HiddenEffectsProperties
  {
    get => GetElement<HiddenEffectsProperties?, DXO10D.HiddenEffectsProperties>(ref _HiddenEffectsProperties, GetBackstageObject());
    set => SetProperty(ref _HiddenEffectsProperties, value);
  }
  private HiddenEffectsProperties? _HiddenEffectsProperties;

  /// <summary>
  ///   Hidden 3D scene properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.HiddenScene3D))]
  public HiddenScene3D? HiddenScene3D
  {
    get => GetElement<HiddenScene3D?, DXO10D.HiddenScene3D>(ref _HiddenScene3D, GetBackstageObject());
    set => SetProperty(ref _HiddenScene3D, value);
  }
  private HiddenScene3D? _HiddenScene3D;

  /// <summary>
  ///   Hidden 3D shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.HiddenShape3D))]
  public HiddenShape3D? HiddenShape3D
  {
    get => GetElement<HiddenShape3D?, DXO10D.HiddenShape3D>(ref _HiddenShape3D, GetBackstageObject());
    set => SetProperty(ref _HiddenShape3D, value);
  }
  private HiddenShape3D? _HiddenShape3D;

  /// <summary>
  ///   Indicates whether the shadow is obscured.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.ShadowObscured))]
  public bool? ShadowObscured
  {
    get => GetElement<bool?, DXO10D.ShadowObscured>(ref _ShadowObscured, GetBackstageObject());
    set => SetProperty(ref _ShadowObscured, value);
  }
  private bool? _ShadowObscured;

  /// <summary>
  /// Gets or sets the URI associated with the resource.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapePropertiesExtension.Uri))]
  public UriString? Uri
  {
    get => GetProperty<UriString>(ref _Uri, GetBackstageObject()?.Uri);
    set => SetProperty(ref _Uri, value);
  }
  private UriString? _Uri;
}
