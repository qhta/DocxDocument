namespace DocumentModel.Vml;

/// <summary>
///   Defines the Callout Class.
/// </summary>
[OpenXmlType(typeof(DXVO.Callout))]
[DataContract]
[XmlRoot("Callout", Namespace = "DocumentModel.Vml")]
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
public partial class Callout: ModelElement<DXVO.Callout>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Callout toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.On))]
  public bool? On
  {
    get => GetProperty<bool>(ref _On, GetBackstageObject()?.On);
    set => SetProperty(ref _On, value);
  }
  private bool? _On;

  /// <summary>
  ///   Callout type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Type))]
  public string? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private string? _Type;

  /// <summary>
  ///   Callout gap
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Gap))]
  public string? Gap
  {
    get => GetProperty(ref _Gap, GetBackstageObject()?.Gap);
    set => SetProperty(ref _Gap, value);
  }
  private string? _Gap;

  /// <summary>
  ///   Callout angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Angle))]
  public Angle? Angle
  {
    get => GetProperty<Angle>(ref _Angle, GetBackstageObject()?.Angle);
    set => SetProperty(ref _Angle, value);
  }
  private Angle? _Angle;

  /// <summary>
  ///   Callout automatic drop toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.DropAuto))]
  public bool? DropAuto
  {
    get => GetProperty<bool>(ref _DropAuto, GetBackstageObject()?.DropAuto);
    set => SetProperty(ref _DropAuto, value);
  }
  private bool? _DropAuto;

  /// <summary>
  ///   Callout drop position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Drop))]
  public string? Drop
  {
    get => GetProperty(ref _Drop, GetBackstageObject()?.Drop);
    set => SetProperty(ref _Drop, value);
  }
  private string? _Drop;

  /// <summary>
  ///   Callout drop distance
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Distance))]
  public string? Distance
  {
    get => GetProperty(ref _Distance, GetBackstageObject()?.Distance);
    set => SetProperty(ref _Distance, value);
  }
  private string? _Distance;

  /// <summary>
  ///   Callout length toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.LengthSpecified))]
  public bool? LengthSpecified
  {
    get => GetProperty<bool>(ref _lengthSpecified, GetBackstageObject()?.LengthSpecified);
    set => SetProperty(ref _lengthSpecified, value);
  }
  private bool? _lengthSpecified;

  /// <summary>
  ///   Callout length
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Length))]
  public string? Length
  {
    get => GetProperty(ref _Length, GetBackstageObject()?.Length);
    set => SetProperty(ref _Length, value);
  }
  private string? _Length;

  /// <summary>
  ///   Callout accent bar toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.AccentBar))]
  public bool? AccentBar
  {
    get => GetProperty<bool>(ref _AccentBar, GetBackstageObject()?.AccentBar);
    set => SetProperty(ref _AccentBar, value);
  }
  private bool? _AccentBar;

  /// <summary>
  ///   Callout text border toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.TextBorder))]
  public bool? TextBorder
  {
    get => GetProperty<bool>(ref _TextBorder, GetBackstageObject()?.TextBorder);
    set => SetProperty(ref _TextBorder, value);
  }
  private bool? _TextBorder;

  /// <summary>
  ///   Callout flip x
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.MinusX))]
  public bool? MinusX
  {
    get => GetProperty<bool>(ref _MinusX, GetBackstageObject()?.MinusX);
    set => SetProperty(ref _MinusX, value);
  }
  private bool? _MinusX;

  /// <summary>
  ///   Callout flip y
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.MinusY))]
  public bool? MinusY
  {
    get => GetProperty<bool>(ref _MinusY, GetBackstageObject()?.MinusY);
    set => SetProperty(ref _MinusY, value);
  }
  private bool? _MinusY;
}