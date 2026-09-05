namespace DocumentModel.Vml;

/// <summary>
///   Defines the Shadow Class.
/// </summary>
[OpenXmlType(typeof(DXV.Shadow))]
[DataContract]
[XmlRoot("Shadow", Namespace = "DocumentModel.Vml")]
public partial class Shadow: ModelElement<DXV.Shadow>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Shadow Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.On))]
  public bool? On
  {
    get => GetValueProperty<bool>(ref _On, GetBackstageElement()?.On);
    set => UpdateField(ref _On, value);
  }

  private bool? _On;

  /// <summary>
  ///   Shadow Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Type))]
  public ShadowType? Type
  {
    get => GetValueProperty<ShadowType>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private ShadowType? _Type;

  /// <summary>
  ///   Shadow Transparency
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Obscured))]
  public bool? Obscured
  {
    get => GetValueProperty<bool>(ref _Obscured, GetBackstageElement()?.Obscured);
    set => UpdateField(ref _Obscured, value);
  }

  private bool? _Obscured;

  /// <summary>
  ///   Shadow Primary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Color))]
  public VmlColor? Color
  {
    get => GetProperty<VmlColor>(ref _Color, GetBackstageElement()?.Color);
    set => UpdateField(ref _Color, value);
  }

  private VmlColor? _Color;

  /// <summary>
  ///   Shadow Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Opacity))]
  public string? Opacity
  {
    get => GetStringProperty(ref _Opacity, GetBackstageElement()?.Opacity);
    set => UpdateStringField(ref _Opacity, value);
  }

  private string? _Opacity;

  /// <summary>
  ///   Shadow Primary Offset
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Offset))]
  public string? Offset
  {
    get => GetStringProperty(ref _Offset, GetBackstageElement()?.Offset);
    set => UpdateStringField(ref _Offset, value);
  }

  private string? _Offset;

  /// <summary>
  ///   Shadow Secondary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Color2))]
  public VmlColor? Color2
  {
    get => GetProperty<VmlColor>(ref _Color2, GetBackstageElement()?.Color2);
    set => UpdateField(ref _Color2, value);
  }

  private VmlColor? _Color2;

  /// <summary>
  ///   Shadow Secondary Offset
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Offset2))]
  public string? Offset2
  {
    get => GetStringProperty(ref _Offset2, GetBackstageElement()?.Offset2);
    set => UpdateStringField(ref _Offset2, value);
  }

  private string? _Offset2;

  /// <summary>
  ///   Shadow Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Origin))]
  public string? Origin
  {
    get => GetStringProperty(ref _Origin, GetBackstageElement()?.Origin);
    set => UpdateStringField(ref _Origin, value);
  }

  private string? _Origin;

  /// <summary>
  ///   Shadow Perspective Matrix
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Matrix))]
  public string? Matrix
  {
    get => GetStringProperty(ref _Matrix, GetBackstageElement()?.Matrix);
    set => UpdateStringField(ref _Matrix, value);
  }

  private string? _Matrix;
}