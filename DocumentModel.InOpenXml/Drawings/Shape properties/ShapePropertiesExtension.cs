namespace DocumentModel.Drawings;

/// <summary>
///   Represents an extension for shape properties, providing additional or hidden formatting and configuration options.
/// </summary>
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
    get => _HiddenFillProperties;
    set => UpdateField(ref _HiddenFillProperties, value);
  }

  private Fill? _HiddenFillProperties;

  /// <summary>
  ///   Hidden line formatting properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.HiddenLineProperties))]
  public HiddenLineProperties? HiddenLineProperties
  {
    get => _HiddenLineProperties;
    set => UpdateField(ref _HiddenLineProperties, value);
  }

  private HiddenLineProperties? _HiddenLineProperties;

  /// <summary>
  ///   Hidden effects formatting properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.HiddenEffectsProperties))]
  public HiddenEffectsProperties? HiddenEffectsProperties
  {
    get => _HiddenEffectsProperties;
    set => UpdateField(ref _HiddenEffectsProperties, value);
  }

  private HiddenEffectsProperties? _HiddenEffectsProperties;

  /// <summary>
  ///   Hidden 3D scene properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.HiddenScene3D))]
  public HiddenScene3D? HiddenScene3D
  {
    get => _HiddenScene3D;
    set => UpdateField(ref _HiddenScene3D, value);
  }

  private HiddenScene3D? _HiddenScene3D;

  /// <summary>
  ///   Hidden 3D shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.HiddenShape3D))]
  public HiddenShape3D? HiddenShape3D
  {
    get => _HiddenShape3D;
    set => UpdateField(ref _HiddenShape3D, value);
  }

  private HiddenShape3D? _HiddenShape3D;

  /// <summary>
  ///   Indicates whether the shadow is obscured.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10D.ShadowObscured))]
  public bool? ShadowObscured
  {
    get => _ShadowObscured;
    set => UpdateField(ref _ShadowObscured, value);
  }

  private bool? _ShadowObscured;

  /// <summary>
  /// Gets or sets the URI associated with the resource.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapePropertiesExtension.Uri))]
  public UriString? Uri
  {
    get => GetValueProperty<UriString>(ref _Uri, GetBackstageElement()?.Uri);
    set => UpdateField(ref _Uri, value);
  }

  private UriString? _Uri;
}