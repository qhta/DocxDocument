namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties of the Box object, for example, 
///   whether the Box serves as operator emulator with or without an alignment point, 
///   serves as a line break point, or receives the correct spacing for the mathematical differential. 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Break</description></item>
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.BoxProperties))]
[DataContract]
[XmlRoot("BoxProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Box))]
public partial class BoxProperties: ModelElement<DXM.BoxProperties>
{
  /// <summary>
  ///   Operator Emulator.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.OperatorEmulator))]
  public bool? OperatorEmulator
  {
    get => GetProperty<bool>(ref _OperatorEmulator, GetBackstageObject()?.OperatorEmulator);
    set => SetProperty(ref _OperatorEmulator, value);
  }
  private bool? _OperatorEmulator;

  /// <summary>
  ///   No Break.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.NoBreak))]
  public bool? NoBreak
  {
    get => GetProperty<bool>(ref _NoBreak, GetBackstageObject()?.NoBreak);
    set => SetProperty(ref _NoBreak, value);
  }
  private bool? _NoBreak;

  /// <summary>
  ///   Differential.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.Differential))]
  public bool? Differential
  {
    get => GetProperty<bool>(ref _Differential, GetBackstageObject()?.Differential);
    set => SetProperty(ref _Differential, value);
  }
  private bool? _Differential;

  /// <summary>
  ///   Break.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.Break))]
  public Break? Break
  {
    get => GetProperty<Break>(ref _Break, GetBackstageObject()?.Break);
    set => SetProperty(ref _Break, value);
  }
  private Break? _Break;

  /// <summary>
  ///   Alignment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.Alignment))]
  public bool? Alignment
  {
    get => GetProperty<bool>(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private bool? _Alignment;

  /// <summary>
  ///   Specifies formatting of box object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.BoxProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
