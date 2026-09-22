namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Defines the TextData Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.TextData))]
[DataContract]
[XmlRoot("TextData", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Text))]
public partial class TextData : ModelElement<DXO16DCD.TextData>
{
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
  /// Specifies the v xsd string.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.VXsdstring))]
  public string? VXsdString
  {
    get => GetProperty(ref _VXsdString);
    set => SetProperty(ref _VXsdString, value);
  }
  private string? _VXsdString;
}