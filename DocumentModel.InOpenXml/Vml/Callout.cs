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
    get => _Extension ??= (ExtensionHandlingBehavior?)GetProperty<ExtensionHandlingBehavior?>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Callout toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.On))]
  public bool? On
  {
    get => _On ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.On);
    set => UpdateField(ref _On, value, nameof(On));
  }

  private bool? _On;

  /// <summary>
  ///   Callout type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Type))]
  public string? Type
  {
    get => _Type ??= (string?)GetProperty<string?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private string? _Type;

  /// <summary>
  ///   Callout gap
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Gap))]
  public string? Gap
  {
    get => _Gap ??= (string?)GetProperty<string?>(GetBackstageElement()?.Gap);
    set => UpdateField(ref _Gap, value, nameof(Gap));
  }

  private string? _Gap;

  /// <summary>
  ///   Callout angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Angle))]
  public Angle? Angle
  {
    get => _Angle ??= (Angle?)GetProperty<Angle?>(GetBackstageElement()?.Angle);
    set => UpdateField(ref _Angle, value, nameof(Angle));
  }

  private Angle? _Angle;

  /// <summary>
  ///   Callout automatic drop toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.DropAuto))]
  public bool? DropAuto
  {
    get => _DropAuto ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.DropAuto);
    set => UpdateField(ref _DropAuto, value, nameof(DropAuto));
  }

  private bool? _DropAuto;

  /// <summary>
  ///   Callout drop position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Drop))]
  public string? Drop
  {
    get => _Drop ??= (string?)GetProperty<string?>(GetBackstageElement()?.Drop);
    set => UpdateField(ref _Drop, value, nameof(Drop));
  }

  private string? _Drop;

  /// <summary>
  ///   Callout drop distance
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Distance))]
  public string? Distance
  {
    get => _Distance ??= (string?)GetProperty<string?>(GetBackstageElement()?.Distance);
    set => UpdateField(ref _Distance, value, nameof(Distance));
  }

  private string? _Distance;

  /// <summary>
  ///   Callout length toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.LengthSpecified))]
  public bool? LengthSpecified
  {
    get => _lengthSpecified ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.LengthSpecified);
    set => UpdateField(ref _lengthSpecified, value, nameof(LengthSpecified));
  }

  private bool? _lengthSpecified;

  /// <summary>
  ///   Callout length
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.Length))]
  public string? Length
  {
    get => _Length ??= (string?)GetProperty<string?>(GetBackstageElement()?.Length);
    set => UpdateField(ref _Length, value, nameof(Length));
  }

  private string? _Length;

  /// <summary>
  ///   Callout accent bar toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.AccentBar))]
  public bool? AccentBar
  {
    get => _AccentBar ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AccentBar);
    set => UpdateField(ref _AccentBar, value, nameof(AccentBar));
  }

  private bool? _AccentBar;

  /// <summary>
  ///   Callout text border toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.TextBorder))]
  public bool? TextBorder
  {
    get => _TextBorder ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.TextBorder);
    set => UpdateField(ref _TextBorder, value, nameof(TextBorder));
  }

  private bool? _TextBorder;

  /// <summary>
  ///   Callout flip x
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.MinusX))]
  public bool? MinusX
  {
    get => _MinusX ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.MinusX);
    set => UpdateField(ref _MinusX, value, nameof(MinusX));
  }

  private bool? _MinusX;

  /// <summary>
  ///   Callout flip y
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Callout.MinusY))]
  public bool? MinusY
  {
    get => _MinusY ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.MinusY);
    set => UpdateField(ref _MinusY, value, nameof(MinusY));
  }

  private bool? _MinusY;
}