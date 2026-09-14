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
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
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
    get => GetElement<OpenXmlFormulaElement?, DXO16DCD.Formula>(ref _Formula, GetBackstageObject());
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
    get => GetElement<OpenXmlFormulaElement?, DXO16DCD.NfFormula>(ref _NfFormula, GetBackstageObject());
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
    get => GetElement<StringLevel?, DXO16DCD.StringLevel>(ref _StringLevel, GetBackstageObject());
    set => SetProperty(ref _StringLevel, value);
  }
  private StringLevel? _StringLevel;
}
