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
    get => GetElement<DMW.RunProperties, DXW.RunProperties>(ref _RunProperties, GetBackstageElement());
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
    get => GetElement<DMW.InsertedMathControl, DXW.InsertedMathControl>(ref _InsertedMathControl, GetBackstageElement());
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
    get => GetElement<DMW.DeletedMathControl, DXW.DeletedMathControl>(ref _DeletedMathControl, GetBackstageElement());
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
    get => GetElement<DMW.MoveFromMathControl, DXW.MoveFromMathControl>(ref _MoveFromMathControl, GetBackstageElement());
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
    get => GetElement<DMW.MoveToMathControl, DXW.MoveToMathControl>(ref _MoveToMathControl, GetBackstageElement());
    set => UpdateField(ref _MoveToMathControl, value, nameof(MoveToMathControl));
  }
  private DMW.MoveToMathControl? _MoveToMathControl;
}