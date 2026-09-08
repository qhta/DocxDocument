namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a number reference in a chart.
///   This extension allows specifying full references, level references, and formula references for numeric chart data.
/// </summary>
[OpenXmlType(typeof(DXDC.NumRefExtension))]
[DataContract]
[XmlRoot("NumRefExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class NumRefExtension : Extension<DXDC.NumRefExtension>
{
  /// <summary>
  ///   Full reference to the numeric data source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FullReference))]
  public FullReference? FullReference { get => _FullReference; set => UpdateField(ref _FullReference, value); }
  private FullReference? _FullReference;

  /// <summary>
  ///   Reference to a specific level within the numeric data (if applicable).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.LevelReference))]
  public LevelReference? LevelReference { get => _LevelReference; set => UpdateField(ref _LevelReference, value); }
  private LevelReference? _LevelReference;

  /// <summary>
  ///   Formula reference defining the numeric data source dynamic range.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FormulaReference))]
  public FormulaReference? FormulaReference { get => _FormulaReference; set => UpdateField(ref _FormulaReference, value); }
  private FormulaReference? _FormulaReference;
}