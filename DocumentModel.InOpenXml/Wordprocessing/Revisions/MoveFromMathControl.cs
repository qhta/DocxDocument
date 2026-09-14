namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a tracked move-from revision for math control elements in a WordprocessingML document.
/// This class provides properties for run formatting, inserted math control, and deleted math control, enabling revision tracking and management of mathematical content moves away from the current location within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DeletedMathControl</description></item>
/// <item><description>DocumentModel.Wordprocessing.InsertedMathControl</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.MoveFromMathControl))]
[DataContract]
[XmlRoot("MoveFromMathControl", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.ControlProperties))]
public partial class MoveFromMathControl : ModelElement<DXW.MoveFromMathControl>
{
 /// <summary>
 /// Run properties for the moved-from math control, specifying character-level formatting.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXW.RunProperties))]
 public RunProperties? RunProperties
 {
   get => GetElement<RunProperties?, DXW.RunProperties>(ref _RunProperties, GetBackstageObject());
   set => SetProperty(ref _RunProperties, value);
 }
 private RunProperties? _RunProperties;

 /// <summary>
 /// Inserted math control revision information, tracking newly added mathematical content.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXW.InsertedMathControl))]
 public InsertedMathControl? InsertedMathControl
 {
   get => GetElement<InsertedMathControl?, DXW.InsertedMathControl>(ref _InsertedMathControl, GetBackstageObject());
   set => SetProperty(ref _InsertedMathControl, value);
 }
 private InsertedMathControl? _InsertedMathControl;

 /// <summary>
 /// Deleted math control revision information, tracking removed mathematical content.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXW.DeletedMathControl))]
 public DeletedMathControl? DeletedMathControl
 {
   get => GetElement<DeletedMathControl?, DXW.DeletedMathControl>(ref _DeletedMathControl, GetBackstageObject());
   set => SetProperty(ref _DeletedMathControl, value);
 }
 private DeletedMathControl? _DeletedMathControl;
}
