namespace DocumentModel.Math;
/// <summary>
///   Represents the base component of a mathematical object, such as the base of a fraction, radical, or subscript in Office Math.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Accent</description></item>
/// <item><description>DocumentModel.Math.ArgumentProperties</description></item>
/// <item><description>DocumentModel.Math.Bar</description></item>
/// <item><description>DocumentModel.Math.BorderBox</description></item>
/// <item><description>DocumentModel.Math.Box</description></item>
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// <item><description>DocumentModel.Math.Delimiter</description></item>
/// <item><description>DocumentModel.Math.EquationArray</description></item>
/// <item><description>DocumentModel.Math.Fraction</description></item>
/// <item><description>DocumentModel.Math.Function</description></item>
/// <item><description>DocumentModel.Math.GroupChar</description></item>
/// <item><description>DocumentModel.Math.LimitLower</description></item>
/// <item><description>DocumentModel.Math.LimitUpper</description></item>
/// <item><description>DocumentModel.Math.Matrix</description></item>
/// <item><description>DocumentModel.Math.Nary</description></item>
/// <item><description>DocumentModel.Math.OfficeMath</description></item>
/// <item><description>DocumentModel.Math.Paragraph</description></item>
/// <item><description>DocumentModel.Math.Phantom</description></item>
/// <item><description>DocumentModel.Math.PreSubSuper</description></item>
/// <item><description>DocumentModel.Math.Radical</description></item>
/// <item><description>DocumentModel.Math.Run</description></item>
/// <item><description>DocumentModel.Math.Subscript</description></item>
/// <item><description>DocumentModel.Math.SubSuperscript</description></item>
/// <item><description>DocumentModel.Math.Superscript</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ContentPart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlDelRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlDelRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlInsRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlInsRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.Hyperlink</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ProofError</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtRun</description></item>
/// <item><description>DocumentModel.Wordprocessing.SimpleField</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Base))]
[DataContract]
[XmlRoot("Base", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Accent))]
[ChildOf(typeof(Bar))]
[ChildOf(typeof(BorderBox))]
[ChildOf(typeof(Box))]
[ChildOf(typeof(Delimiter))]
[ChildOf(typeof(EquationArray))]
[ChildOf(typeof(Function))]
[ChildOf(typeof(GroupChar))]
[ChildOf(typeof(LimitLower))]
[ChildOf(typeof(LimitUpper))]
[ChildOf(typeof(MatrixRow))]
[ChildOf(typeof(Nary))]
[ChildOf(typeof(Phantom))]
[ChildOf(typeof(PreSubSuper))]
[ChildOf(typeof(Radical))]
[ChildOf(typeof(Subscript))]
[ChildOf(typeof(SubSuperscript))]
[ChildOf(typeof(Superscript))]
public class Argument : OfficeMathArgumentType<DXM.Base>
{
  /// <summary>
  ///  Specifies the properties of the argument, such as its alignment and spacing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Base.ArgumentProperties))]
  public ArgumentProperties? ArgumentProperties
  {
    get => GetProperty(ref _ArgumentProperties);
    set => SetProperty(ref _ArgumentProperties, value);
  }
  private ArgumentProperties? _ArgumentProperties;

  /// <summary>
  ///  Specifies the control properties of the argument.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXM.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty(ref _ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
