namespace DocumentModel.Math;

/// <summary>
///   This element specifies the properties of the array object, including the vertical justification of the object and layout inside the object. 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.EquationArrayProperties))]
[DataContract]
[XmlRoot("EquationArrayProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(EquationArray))]
public partial class EquationArrayProperties: ModelElement<DXM.EquationArrayProperties>
{
  /// <summary>
  ///   Equation Array Base Justification.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.BaseJustification))]
  public VertAlignmentType? BaseJustification
  {
    get => GetProperty<VertAlignmentType>(ref _BaseJustification, GetBackstageObject()?.BaseJustification);
    set => SetProperty(ref _BaseJustification, value);
  }
  private VertAlignmentType? _BaseJustification;

  /// <summary>
  ///   Maximum Distribution.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.MaxDistribution))]
  public bool? MaxDistribution
  {
    get => GetProperty<bool>(ref _MaxDistribution, GetBackstageObject()?.MaxDistribution);
    set => SetProperty(ref _MaxDistribution, value);
  }
  private bool? _MaxDistribution;

  /// <summary>
  ///   Object Distribution.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.ObjectDistribution))]
  public bool? ObjectDistribution
  {
    get => GetProperty<bool>(ref _ObjectDistribution, GetBackstageObject()?.ObjectDistribution);
    set => SetProperty(ref _ObjectDistribution, value);
  }
  private bool? _ObjectDistribution;

  /// <summary>
  ///   Row Spacing (Equation Array). The meaning of the value is unspecified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.RowSpacing))]
  public RowSpacing? RowSpacing
  {
    get => GetProperty<RowSpacing>(ref _RowSpacing, GetBackstageObject()?.RowSpacing);
    set => SetProperty(ref _RowSpacing, value);
  }
  private RowSpacing? _RowSpacing;

  /// <summary>
  ///   Specifies formatting of equation array object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
