namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a tracked move-to revision for math control elements in a WordprocessingML document.
/// This class provides properties for run formatting, inserted math control, and deleted math control, enabling revision tracking and management of mathematical content moves within the document.
/// </summary>
[OpenXmlType(typeof(DXW.MoveToMathControl))]
[DataContract]
[XmlRoot("MoveToMathControl", Namespace = "DocumentModel.Wordprocessing")]
public partial class MoveToMathControl : ModelElement<DXW.MoveToMathControl>
{
 /// <summary>
 /// Run properties for the moved math control, specifying character-level formatting.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXW.RunProperties))]
 public RunProperties? RunProperties
 {
   get => GetElement<RunProperties?, DXW.RunProperties>(ref _RunProperties, GetBackstageElement());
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
   get => GetElement<InsertedMathControl?, DXW.InsertedMathControl>(ref _InsertedMathControl, GetBackstageElement());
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
   get => GetElement<DeletedMathControl?, DXW.DeletedMathControl>(ref _DeletedMathControl, GetBackstageElement());
   set => SetProperty(ref _DeletedMathControl, value);
 }
 private DeletedMathControl? _DeletedMathControl;
}