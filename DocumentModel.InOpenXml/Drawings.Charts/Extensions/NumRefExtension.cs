namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a number reference in a chart.
///   This extension allows specifying full references, level references, and formula references for numeric chart data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FormulaReference</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FullReference</description></item>
/// <item><description>DocumentModel.Drawings.Charts.LevelReference</description></item>
/// </list>
/// </remarks>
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
  public FullReference? FullReference
  {
    get => GetElement<FullReference?, DXO13DC.FullReference>(ref _FullReference, GetBackstageObject());
    set => SetProperty(ref _FullReference, value);
  }
  private FullReference? _FullReference;

  /// <summary>
  ///   Reference to a specific level within the numeric data (if applicable).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.LevelReference))]
  public LevelReference? LevelReference
  {
    get => GetElement<LevelReference?, DXO13DC.LevelReference>(ref _LevelReference, GetBackstageObject());
    set => SetProperty(ref _LevelReference, value);
  }
  private LevelReference? _LevelReference;

  /// <summary>
  ///   Formula reference defining the numeric data source dynamic range.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FormulaReference))]
  public FormulaReference? FormulaReference
  {
    get => GetElement<FormulaReference?, DXO13DC.FormulaReference>(ref _FormulaReference, GetBackstageObject());
    set => SetProperty(ref _FormulaReference, value);
  }
  private FormulaReference? _FormulaReference;
}
