namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a tracked deletion revision for math control elements in a WordprocessingML document.
/// This class provides properties for author, date, annotation identifier, and run formatting, enabling tracking and management of mathematical content deletions within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.DeletedMathControl))]
[DataContract]
[XmlRoot("DeletedMathControl", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.ControlProperties))]
[ChildOf(typeof(InsertedMathControl))]
[ChildOf(typeof(MathControlMoveType))]
[ChildOf(typeof(MoveFromMathControl))]
[ChildOf(typeof(MoveToMathControl))]
public partial class DeletedMathControl : IdentifiedChange<DXW.DeletedMathControl>
{
 /// <summary>
 /// Run properties for the deleted math control, specifying character-level formatting.
 /// </summary>
 public RunProperties? RunProperties { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
