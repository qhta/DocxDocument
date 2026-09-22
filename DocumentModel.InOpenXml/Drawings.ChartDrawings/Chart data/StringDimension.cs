using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the StringDimension Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.StringLevel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.StringDimension))]
[DataContract]
[XmlRoot("StringDimension", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Data))]
public partial class StringDimension : ModelElementCollection<StringLevel, DXO16DCD.StringDimension, DXO16DCD.StringLevel>
{
  /// <summary>
  /// Specifies the type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.StringDimension.Type))]
  public StringDimensionType? Type
  {
    get => GetProperty(ref _Type);
    set => SetProperty(ref _Type, value);
  }
  private StringDimensionType? _Type;

  /// <summary>
  /// Specifies the formula.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Formula))]
  public OpenXmlFormulaElement? Formula
  {
    get => GetProperty(ref _Formula);
    set => SetProperty(ref _Formula, value);
  }
  private OpenXmlFormulaElement? _Formula;

  /// <summary>
  /// Specifies the nf formula.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.NfFormula))]
  public OpenXmlFormulaElement? NfFormula
  {
    get => GetProperty(ref _NfFormula);
    set => SetProperty(ref _NfFormula, value);
  }
  private OpenXmlFormulaElement? _NfFormula;

  /// <summary>
  /// Specifies the string level.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.StringLevel))]
  public StringLevel? StringLevel
  {
    get => GetProperty(ref _StringLevel);
    set => SetProperty(ref _StringLevel, value);
  }
  private StringLevel? _StringLevel;
}
