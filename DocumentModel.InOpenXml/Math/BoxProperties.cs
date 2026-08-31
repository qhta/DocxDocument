namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties of the Box object, for example, 
///   whether the Box serves as operator emulator with or without an alignment point, 
///   serves as a line break point, or receives the correct spacing for the mathematical differential. 
/// </summary>
[OpenXmlType(typeof(DXM.BoxProperties))]
[DataContract]
[XmlRoot("BoxProperties", Namespace = "DocumentModel.Math")]
public partial class BoxProperties: ModelElement<DXM.BoxProperties>
{
  /// <summary>
  ///   Operator Emulator.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.OperatorEmulator))]
  public bool? OperatorEmulator
  {
    get => _OperatorEmulator ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.OperatorEmulator);
    set => UpdateField(ref _OperatorEmulator, value, nameof(OperatorEmulator));
  }

  private bool? _OperatorEmulator;

  /// <summary>
  ///   No Break.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.NoBreak))]
  public bool? NoBreak
  {
    get => _NoBreak ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoBreak);
    set => UpdateField(ref _NoBreak, value, nameof(NoBreak));
  }

  private bool? _NoBreak;

  /// <summary>
  ///   Differential.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.Differential))]
  public bool? Differential
  {
    get => _Differential ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Differential);
    set => UpdateField(ref _Differential, value, nameof(Differential));
  }

  private bool? _Differential;

  /// <summary>
  ///   Break.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.Break))]
  public Break? Break
  {
    get => _Break ??= (Break?)GetProperty<Break?>(GetBackstageElement()?.Break);
    set => UpdateField(ref _Break, value, nameof(Break));
  }

  private Break? _Break;

  /// <summary>
  ///   Alignment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.Alignment))]
  public bool? Alignment
  {
    get => _Alignment ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Alignment);
    set => UpdateField(ref _Alignment, value, nameof(Alignment));
  }

  private bool? _Alignment;

  /// <summary>
  ///   Specifies formatting of box object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => _ControlProperties ??= (ControlProperties?)GetProperty<ControlProperties?>(GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }

  private ControlProperties? _ControlProperties;
}