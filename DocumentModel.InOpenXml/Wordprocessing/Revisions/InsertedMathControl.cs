namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a tracked insertion revision for math control elements in a WordprocessingML document.
/// This class provides properties for author, date, annotation identifier, run formatting, and deleted math control, enabling tracking and management of mathematical content insertions within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DeletedMathControl</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.InsertedMathControl))]
[DataContract]
[XmlRoot("InsertedMathControl", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.ControlProperties))]
[ChildOf(typeof(MathControlMoveType))]
[ChildOf(typeof(MoveFromMathControl))]
[ChildOf(typeof(MoveToMathControl))]
public partial class InsertedMathControl : IdentifiedChange<DXW.InsertedMathControl>
{
 /// <summary>
 /// Run properties for the inserted math control, specifying character-level formatting.
 /// </summary>
 public RunProperties? RunProperties { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
 /// <summary>
 /// Deleted math control revision information, tracking removed mathematical content related to the insertion.
 /// </summary>
 public DeletedMathControl? DeletedMathControl { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
