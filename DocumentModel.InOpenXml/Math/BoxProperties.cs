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
    get => GetValueProperty<bool>(ref _OperatorEmulator, GetBackstageElement()?.OperatorEmulator);
    set => UpdateField(ref _OperatorEmulator, value);
  }

  private bool? _OperatorEmulator;

  /// <summary>
  ///   No Break.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.NoBreak))]
  public bool? NoBreak
  {
    get => GetValueProperty<bool>(ref _NoBreak, GetBackstageElement()?.NoBreak);
    set => UpdateField(ref _NoBreak, value);
  }

  private bool? _NoBreak;

  /// <summary>
  ///   Differential.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.Differential))]
  public bool? Differential
  {
    get => GetValueProperty<bool>(ref _Differential, GetBackstageElement()?.Differential);
    set => UpdateField(ref _Differential, value);
  }

  private bool? _Differential;

  /// <summary>
  ///   Break.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.Break))]
  public Break? Break
  {
    get => GetProperty<Break>(ref _Break, GetBackstageElement()?.Break);
    set => UpdateField(ref _Break, value);
  }

  private Break? _Break;

  /// <summary>
  ///   Alignment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.Alignment))]
  public bool? Alignment
  {
    get => GetValueProperty<bool>(ref _Alignment, GetBackstageElement()?.Alignment);
    set => UpdateField(ref _Alignment, value);
  }

  private bool? _Alignment;

  /// <summary>
  ///   Specifies formatting of box object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value);
  }

  private ControlProperties? _ControlProperties;
}