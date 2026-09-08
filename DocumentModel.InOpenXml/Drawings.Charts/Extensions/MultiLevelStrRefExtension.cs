namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a multi-level string reference in a chart.
///   This extension allows specifying full references, level references, and formula references for hierarchical data.
/// </summary>
[OpenXmlType(typeof(DXDC.MultiLvlStrRefExtension))]
[DataContract]
[XmlRoot("MultiLevelStrRefExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class MultiLevelStrRefExtension : Extension<DXDC.MultiLvlStrRefExtension>
{
 /// <summary>
 ///   Full reference to the data source.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FullReference))]
 public FullReference? FullReference
 {
   get => GetElement<FullReference?, DXO13DC.FullReference>(ref _FullReference, GetBackstageElement());
   set => UpdateField(ref _FullReference, value);
 }
 private FullReference? _FullReference;

 /// <summary>
 ///   Reference to a specific level within the multi-level data.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.LevelReference))]
 public LevelReference? LevelReference
 {
   get => GetElement<LevelReference?, DXO13DC.LevelReference>(ref _LevelReference, GetBackstageElement());
   set => UpdateField(ref _LevelReference, value);
 }
 private LevelReference? _LevelReference;

 /// <summary>
 ///   Formula reference defining the data source dynamic range.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FormulaReference))]
 public FormulaReference? FormulaReference
 {
   get => GetElement<FormulaReference?, DXO13DC.FormulaReference>(ref _FormulaReference, GetBackstageElement());
   set => UpdateField(ref _FormulaReference, value);
 }
 private FormulaReference? _FormulaReference;
}