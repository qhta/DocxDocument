namespace DocumentModel.Vml;

/// <summary>
///   Defines the Callout Class.
/// </summary>
[OpenXmlType(typeof(DXVO.Callout))]
[DataContract]
[XmlRoot("Callout", Namespace = "DocumentModel.Vml")]
public partial class Callout: ModelElement<DXVO.Callout>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => _Extension ??= GetValueProperty<ExtensionHandlingBehavior>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Callout toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.On))]
  public bool? On
  {
    get => _On ??= GetValueProperty<bool>(GetBackstageElement()?.On);
    set => UpdateField(ref _On, value);
  }

  private bool? _On;

  /// <summary>
  ///   Callout type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Type))]
  public string? Type
  {
    get => _Type ??= GetStringProperty(GetBackstageElement()?.Type);
    set => UpdateStringField(ref _Type, value);
  }

  private string? _Type;

  /// <summary>
  ///   Callout gap
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Gap))]
  public string? Gap
  {
    get => _Gap ??= GetStringProperty(GetBackstageElement()?.Gap);
    set => UpdateStringField(ref _Gap, value);
  }

  private string? _Gap;

  /// <summary>
  ///   Callout angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Angle))]
  public Angle? Angle
  {
    get => _Angle ??= GetValueProperty<Angle>(GetBackstageElement()?.Angle);
    set => UpdateField(ref _Angle, value);
  }

  private Angle? _Angle;

  /// <summary>
  ///   Callout automatic drop toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.DropAuto))]
  public bool? DropAuto
  {
    get => _DropAuto ??= GetValueProperty<bool>(GetBackstageElement()?.DropAuto);
    set => UpdateField(ref _DropAuto, value);
  }

  private bool? _DropAuto;

  /// <summary>
  ///   Callout drop position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Drop))]
  public string? Drop
  {
    get => _Drop ??= GetStringProperty(GetBackstageElement()?.Drop);
    set => UpdateStringField(ref _Drop, value);
  }

  private string? _Drop;

  /// <summary>
  ///   Callout drop distance
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Distance))]
  public string? Distance
  {
    get => _Distance ??= GetStringProperty(GetBackstageElement()?.Distance);
    set => UpdateStringField(ref _Distance, value);
  }

  private string? _Distance;

  /// <summary>
  ///   Callout length toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.LengthSpecified))]
  public bool? LengthSpecified
  {
    get => _lengthSpecified ??= GetValueProperty<bool>(GetBackstageElement()?.LengthSpecified);
    set => UpdateField(ref _lengthSpecified, value);
  }

  private bool? _lengthSpecified;

  /// <summary>
  ///   Callout length
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Length))]
  public string? Length
  {
    get => _Length ??= GetStringProperty(GetBackstageElement()?.Length);
    set => UpdateStringField(ref _Length, value);
  }

  private string? _Length;

  /// <summary>
  ///   Callout accent bar toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.AccentBar))]
  public bool? AccentBar
  {
    get => _AccentBar ??= GetValueProperty<bool>(GetBackstageElement()?.AccentBar);
    set => UpdateField(ref _AccentBar, value);
  }

  private bool? _AccentBar;

  /// <summary>
  ///   Callout text border toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.TextBorder))]
  public bool? TextBorder
  {
    get => _TextBorder ??= GetValueProperty<bool>(GetBackstageElement()?.TextBorder);
    set => UpdateField(ref _TextBorder, value);
  }

  private bool? _TextBorder;

  /// <summary>
  ///   Callout flip x
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.MinusX))]
  public bool? MinusX
  {
    get => _MinusX ??= GetValueProperty<bool>(GetBackstageElement()?.MinusX);
    set => UpdateField(ref _MinusX, value);
  }

  private bool? _MinusX;

  /// <summary>
  ///   Callout flip y
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.MinusY))]
  public bool? MinusY
  {
    get => _MinusY ??= GetValueProperty<bool>(GetBackstageElement()?.MinusY);
    set => UpdateField(ref _MinusY, value);
  }

  private bool? _MinusY;
}