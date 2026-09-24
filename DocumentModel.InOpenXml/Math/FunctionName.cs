namespace DocumentModel.Math;
/// <summary>
///   This element specifies the name of the function in the Function-Apply object func. 
///   For example, function names are sin and cos.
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
[OpenXmlType(typeof(DXM.FunctionName))]
[DataContract]
[XmlRoot("FunctionName", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Function))]
public partial class FunctionName : OfficeMathArgumentType<DXM.FunctionName>
{
  /// <summary>
  ///   Specifies properties of argument object.
  /// </summary>
  public ArgumentProperties? ArgumentProperties
  {
    get => GetProperty(ref _ArgumentProperties);
    set => SetProperty(ref _ArgumentProperties, value);
  }
  private ArgumentProperties? _ArgumentProperties;
  /// <summary>
  ///   Specifies formatting of argument object.
  /// </summary>
  public ControlProperties? ControlProperties
  {
    get => GetProperty(ref _ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
