using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the StringDimension Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.StringDimension))]
[DataContract]
[XmlRoot("StringDimension", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class StringDimension : ModelElementCollection<StringLevel, DXO16DCD.StringDimension, DXO16DCD.StringLevel>
{
  /// <summary>
  /// Specifies the type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.StringDimension.Type))]
  public StringDimensionType? Type { get => _Type; set => UpdateField(ref _Type, value); }

  private StringDimensionType? _Type;
  /// <summary>
  /// Specifies the formula.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Formula))]
  public OpenXmlFormulaElement? Formula { get => _Formula; set => UpdateField(ref _Formula, value); }

  private OpenXmlFormulaElement? _Formula;
  /// <summary>
  /// Specifies the nf formula.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.NfFormula))]
  public OpenXmlFormulaElement? NfFormula { get => _NfFormula; set => UpdateField(ref _NfFormula, value); }

  private OpenXmlFormulaElement? _NfFormula;
  /// <summary>
  /// Specifies the string level.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.StringLevel))]
  public StringLevel? StringLevel { get => _StringLevel; set => UpdateField(ref _StringLevel, value); }

  private StringLevel? _StringLevel;
}