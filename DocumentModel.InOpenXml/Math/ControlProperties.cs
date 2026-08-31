namespace DocumentModel.Math;
/// <summary>
///   This element specifies properties on control characters; that is, object characters that cannot be selected. 
///   Examples of control characters are n-ary operators (excluding their limits and bases), 
///   fraction bars (excluding the numerator and denominator), and grouping characters (excluding the base). 
///   ControlProperties allows formatting properties to be stored on these control characters. 
///   The control character inherits its formatting from the paragraph formatting; 
///   ControlProperties contains the formatting differences between the control character and the paragraph formatting.
/// </summary>
[OpenXmlType(typeof(DXM.ControlProperties))]
[DataContract]
[DirectAccess]
[XmlRoot("ControlProperties", Namespace = "DocumentModel.Math")]
public partial class ControlProperties : ModelElement<DXM.ControlProperties>
{
  /// <summary>
  /// Specifies formatting differences between the control character and the paragraph formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunProperties))]
  public DMW.RunProperties? RunProperties
  {
    get => _RunProperties ??= GetElement<DMW.RunProperties, DXW.RunProperties>(GetBackstageElement());
    set => UpdateField(ref _RunProperties, value, nameof(RunProperties));
  }
  private DMW.RunProperties? _RunProperties;

  /// <summary>
  /// Specifies revision information about inserted ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.InsertedMathControl))]
  public DMW.InsertedMathControl? InsertedMathControl
  {
    get => _InsertedMathControl ??= GetElement<DMW.InsertedMathControl, DXW.InsertedMathControl>(GetBackstageElement());
    set => UpdateField(ref _InsertedMathControl, value, nameof(InsertedMathControl));
  }
  private DMW.InsertedMathControl? _InsertedMathControl;

  /// <summary>
  /// Specifies revision information about deleted ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DeletedMathControl))]
  public DMW.DeletedMathControl? DeletedMathControl
  {
    get => _DeletedMathControl ??= GetElement<DMW.DeletedMathControl, DXW.DeletedMathControl>(GetBackstageElement());
    set => UpdateField(ref _DeletedMathControl, value, nameof(DeletedMathControl));
  }
  private DMW.DeletedMathControl? _DeletedMathControl;

  /// <summary>
  /// Specifies revision information about move source of ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MoveFromMathControl))]
  public DMW.MoveFromMathControl? MoveFromMathControl
  {
    get => _MoveFromMathControl ??= GetElement<DMW.MoveFromMathControl, DXW.MoveFromMathControl>(GetBackstageElement());
    set => UpdateField(ref _MoveFromMathControl, value, nameof(MoveFromMathControl));
  }
  private DMW.MoveFromMathControl? _MoveFromMathControl;

  /// <summary>
  /// Specifies revision information about move target of ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MoveToMathControl))]
  public DMW.MoveToMathControl? MoveToMathControl
  {
    get => _MoveToMathControl ??= GetElement<DMW.MoveToMathControl, DXW.MoveToMathControl>(GetBackstageElement());
    set => UpdateField(ref _MoveToMathControl, value, nameof(MoveToMathControl));
  }
  private DMW.MoveToMathControl? _MoveToMathControl;
}