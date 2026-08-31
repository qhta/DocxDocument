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
    get => _Id ??= (string?)GetProperty<string?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  ///   Shadow Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.On))]
  public bool? On
  {
    get => _On ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.On);
    set => UpdateField(ref _On, value, nameof(On));
  }

  private bool? _On;

  /// <summary>
  ///   Shadow Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Type))]
  public ShadowType? Type
  {
    get => _Type ??= (ShadowType?)GetProperty<ShadowType?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private ShadowType? _Type;

  /// <summary>
  ///   Shadow Transparency
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Obscured))]
  public bool? Obscured
  {
    get => _Obscured ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Obscured);
    set => UpdateField(ref _Obscured, value, nameof(Obscured));
  }

  private bool? _Obscured;

  /// <summary>
  ///   Shadow Primary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Color))]
  public VmlColor? Color
  {
    get => _Color ??= (VmlColor?)GetProperty<VmlColor?>(GetBackstageElement()?.Color);
    set => UpdateField(ref _Color, value, nameof(Color));
  }

  private VmlColor? _Color;

  /// <summary>
  ///   Shadow Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Opacity))]
  public string? Opacity
  {
    get => _Opacity ??= (string?)GetProperty<string?>(GetBackstageElement()?.Opacity);
    set => UpdateField(ref _Opacity, value, nameof(Opacity));
  }

  private string? _Opacity;

  /// <summary>
  ///   Shadow Primary Offset
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Offset))]
  public string? Offset
  {
    get => _Offset ??= (string?)GetProperty<string?>(GetBackstageElement()?.Offset);
    set => UpdateField(ref _Offset, value, nameof(Offset));
  }

  private string? _Offset;

  /// <summary>
  ///   Shadow Secondary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Color2))]
  public VmlColor? Color2
  {
    get => _Color2 ??= (VmlColor?)GetProperty<VmlColor?>(GetBackstageElement()?.Color2);
    set => UpdateField(ref _Color2, value, nameof(Color2));
  }

  private VmlColor? _Color2;

  /// <summary>
  ///   Shadow Secondary Offset
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Offset2))]
  public string? Offset2
  {
    get => _Offset2 ??= (string?)GetProperty<string?>(GetBackstageElement()?.Offset2);
    set => UpdateField(ref _Offset2, value, nameof(Offset2));
  }

  private string? _Offset2;

  /// <summary>
  ///   Shadow Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Origin))]
  public string? Origin
  {
    get => _Origin ??= (string?)GetProperty<string?>(GetBackstageElement()?.Origin);
    set => UpdateField(ref _Origin, value, nameof(Origin));
  }

  private string? _Origin;

  /// <summary>
  ///   Shadow Perspective Matrix
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Matrix))]
  public string? Matrix
  {
    get => _Matrix ??= (string?)GetProperty<string?>(GetBackstageElement()?.Matrix);
    set => UpdateField(ref _Matrix, value, nameof(Matrix));
  }

  private string? _Matrix;
}