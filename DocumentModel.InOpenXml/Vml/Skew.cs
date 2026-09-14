namespace DocumentModel.Vml;

/// <summary>
///   Skew Transform.
/// </summary>
[OpenXmlType(typeof(DXVO.Skew))]
[DataContract]
[XmlRoot("Skew", Namespace = "DocumentModel.Vml")]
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
public partial class Skew: ModelElement<DXVO.Skew>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Skew ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Skew Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.On))]
  public bool? On
  {
    get => GetProperty<bool>(ref _On, GetBackstageObject()?.On);
    set => SetProperty(ref _On, value);
  }
  private bool? _On;

  /// <summary>
  ///   Skew Offset
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Offset))]
  public string? Offset
  {
    get => GetProperty(ref _Offset, GetBackstageObject()?.Offset);
    set => SetProperty(ref _Offset, value);
  }
  private string? _Offset;

  /// <summary>
  ///   Skew Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Origin))]
  public string? Origin
  {
    get => GetProperty(ref _Origin, GetBackstageObject()?.Origin);
    set => SetProperty(ref _Origin, value);
  }
  private string? _Origin;

  /// <summary>
  ///   Skew Perspective Matrix
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Matrix))]
  public string? Matrix
  {
    get => GetProperty(ref _Matrix, GetBackstageObject()?.Matrix);
    set => SetProperty(ref _Matrix, value);
  }
  private string? _Matrix;
}