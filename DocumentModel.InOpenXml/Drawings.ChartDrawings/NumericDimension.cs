using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the NumericDimension Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.NumericDimension))]
[DataContract]
[XmlRoot("NumericDimension", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class NumericDimension : ModelElementCollection<NumericLevel, DXO16DCD.NumericDimension, DXO16DCD.NumericLevel>
{
  /// <summary>
  /// Specifies the type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumericDimension.Type))]
  public NumericDimensionType? Type
  {
    get => GetProperty(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }
  private NumericDimensionType? _Type;

  /// <summary>
  /// Specifies the formula.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Formula))]
  public OpenXmlFormulaElement? Formula
  {
    get => GetElement<OpenXmlFormulaElement?, DXO16DCD.Formula>(ref _Formula, GetBackstageElement());
    set => UpdateField(ref _Formula, value);
  }
  private OpenXmlFormulaElement? _Formula;

  /// <summary>
  /// Specifies the nf formula.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.NfFormula))]
  public OpenXmlFormulaElement? NfFormula
  {
    get => GetElement<OpenXmlFormulaElement?, DXO16DCD.NfFormula>(ref _NfFormula, GetBackstageElement());
    set => UpdateField(ref _NfFormula, value);
  }
  private OpenXmlFormulaElement? _NfFormula;

  /// <summary>
  /// Specifies the numeric level.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.NumericLevel))]
  public NumericLevel? NumericLevel
  {
    get => GetElement<NumericLevel?, DXO16DCD.NumericLevel>(ref _NumericLevel, GetBackstageElement());
    set => UpdateField(ref _NumericLevel, value);
  }
  private NumericLevel? _NumericLevel;
}