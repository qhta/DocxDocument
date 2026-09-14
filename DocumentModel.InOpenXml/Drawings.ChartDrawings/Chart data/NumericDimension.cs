using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the NumericDimension Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.NumericLevel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.NumericDimension))]
[DataContract]
[XmlRoot("NumericDimension", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Data))]
public partial class NumericDimension : ModelElementCollection<NumericLevel, DXO16DCD.NumericDimension, DXO16DCD.NumericLevel>
{
  /// <summary>
  /// Specifies the type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumericDimension.Type))]
  public NumericDimensionType? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private NumericDimensionType? _Type;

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
  /// Specifies the numeric level.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.NumericLevel))]
  public NumericLevel? NumericLevel
  {
    get => GetElement<NumericLevel?, DXO16DCD.NumericLevel>(ref _NumericLevel, GetBackstageObject());
    set => SetProperty(ref _NumericLevel, value);
  }
  private NumericLevel? _NumericLevel;
}
