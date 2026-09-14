namespace DocumentModel.Vml;

/// <summary>
///   Defines the Shadow Class.
/// </summary>
[OpenXmlType(typeof(DXV.Shadow))]
[DataContract]
[XmlRoot("Shadow", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeDefaults))]
[ChildOf(typeof(ShapeType))]
public partial class Shadow: ModelElement<DXV.Shadow>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Shadow Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.On))]
  public bool? On
  {
    get => GetProperty<bool>(ref _On, GetBackstageObject()?.On);
    set => SetProperty(ref _On, value);
  }
  private bool? _On;

  /// <summary>
  ///   Shadow Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Type))]
  public ShadowType? Type
  {
    get => GetProperty<ShadowType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private ShadowType? _Type;

  /// <summary>
  ///   Shadow Transparency
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Obscured))]
  public bool? Obscured
  {
    get => GetProperty<bool>(ref _Obscured, GetBackstageObject()?.Obscured);
    set => SetProperty(ref _Obscured, value);
  }
  private bool? _Obscured;

  /// <summary>
  ///   Shadow Primary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Color))]
  public VmlColor? Color
  {
    get => GetProperty<VmlColor>(ref _Color, GetBackstageObject()?.Color);
    set => SetProperty(ref _Color, value);
  }
  private VmlColor? _Color;

  /// <summary>
  ///   Shadow Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Opacity))]
  public string? Opacity
  {
    get => GetProperty(ref _Opacity, GetBackstageObject()?.Opacity);
    set => SetProperty(ref _Opacity, value);
  }
  private string? _Opacity;

  /// <summary>
  ///   Shadow Primary Offset
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Offset))]
  public string? Offset
  {
    get => GetProperty(ref _Offset, GetBackstageObject()?.Offset);
    set => SetProperty(ref _Offset, value);
  }
  private string? _Offset;

  /// <summary>
  ///   Shadow Secondary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Color2))]
  public VmlColor? Color2
  {
    get => GetProperty<VmlColor>(ref _Color2, GetBackstageObject()?.Color2);
    set => SetProperty(ref _Color2, value);
  }
  private VmlColor? _Color2;

  /// <summary>
  ///   Shadow Secondary Offset
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Offset2))]
  public string? Offset2
  {
    get => GetProperty(ref _Offset2, GetBackstageObject()?.Offset2);
    set => SetProperty(ref _Offset2, value);
  }
  private string? _Offset2;

  /// <summary>
  ///   Shadow Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Origin))]
  public string? Origin
  {
    get => GetProperty(ref _Origin, GetBackstageObject()?.Origin);
    set => SetProperty(ref _Origin, value);
  }
  private string? _Origin;

  /// <summary>
  ///   Shadow Perspective Matrix
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Shadow.Matrix))]
  public string? Matrix
  {
    get => GetProperty(ref _Matrix, GetBackstageObject()?.Matrix);
    set => SetProperty(ref _Matrix, value);
  }
  private string? _Matrix;
}