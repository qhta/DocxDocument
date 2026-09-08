namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the TextData Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.TextData))]
[DataContract]
[XmlRoot("TextData", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class TextData : ModelElement<DXO16DCD.TextData>
{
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
  /// Specifies the v xsd string.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.VXsdstring))]
  public string? VXsdString
  {
    get => GetElement<string?, DXO16DCD.VXsdstring>(ref _VXsdString, GetBackstageElement());
    set => UpdateField(ref _VXsdString, value);
  }
  private string? _VXsdString;
}