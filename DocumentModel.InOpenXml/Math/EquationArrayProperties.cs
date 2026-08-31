namespace DocumentModel.Math;

/// <summary>
///   This element specifies the properties of the array object, including the vertical justification of the object and layout inside the object. 
/// </summary>
[OpenXmlType(typeof(DXM.EquationArrayProperties))]
[DataContract]
[XmlRoot("EquationArrayProperties", Namespace = "DocumentModel.Math")]
public partial class EquationArrayProperties: ModelElement<DXM.EquationArrayProperties>
{
  /// <summary>
  ///   Equation Array Base Justification.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.BaseJustification))]
  public VertAlignmentType? BaseJustification
  {
    get => _BaseJustification ??= (VertAlignmentType?)GetProperty<VertAlignmentType?>(GetBackstageElement()?.BaseJustification);
    set => UpdateField(ref _BaseJustification, value, nameof(BaseJustification));
  }

  private VertAlignmentType? _BaseJustification;

  /// <summary>
  ///   Maximum Distribution.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.MaxDistribution))]
  public bool? MaxDistribution
  {
    get => _MaxDistribution ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.MaxDistribution);
    set => UpdateField(ref _MaxDistribution, value, nameof(MaxDistribution));
  }

  private bool? _MaxDistribution;

  /// <summary>
  ///   Object Distribution.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.ObjectDistribution))]
  public bool? ObjectDistribution
  {
    get => _ObjectDistribution ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ObjectDistribution);
    set => UpdateField(ref _ObjectDistribution, value, nameof(ObjectDistribution));
  }

  private bool? _ObjectDistribution;

  /// <summary>
  ///   Row Spacing (Equation Array). The meaning of the value is unspecified.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.RowSpacing))]
  public RowSpacing? RowSpacing
  {
    get => _RowSpacing ??= (RowSpacing?)GetProperty<RowSpacing?>(GetBackstageElement()?.RowSpacing);
    set => UpdateField(ref _RowSpacing, value, nameof(RowSpacing));
  }

  private RowSpacing? _RowSpacing;

  /// <summary>
  ///   Specifies formatting of equation array object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.EquationArrayProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => _ControlProperties ??= (ControlProperties?)GetProperty<ControlProperties?>(GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }

  private ControlProperties? _ControlProperties;
}