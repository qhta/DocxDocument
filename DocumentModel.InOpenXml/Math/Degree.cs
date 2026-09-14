using DocumentModel.Wordprocessing;

namespace DocumentModel.Math;
/// <summary>
///   This element specifies the degree in the mathematical radical. This element is optional. 
///   When omitted, the square root function, as in âšx, is assumed.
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
[OpenXmlType(typeof(DXM.Degree))]
[DataContract]
[XmlRoot("Degree", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Radical))]
public partial class Degree : OfficeMathArgumentType<DXM.Degree>
{
 /// <summary>
 /// Specifies properties of the degree argument.
 /// </summary>
 public ArgumentProperties? ArgumentProperties { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
 /// <summary>
 /// Specifies formatting of degree argument.
 /// </summary>
 public ControlProperties? ControlProperties { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
