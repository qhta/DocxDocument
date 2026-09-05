namespace DocumentModel.Vml;

/// <summary>
///   Single Formula.
/// </summary>
[OpenXmlType(typeof(DXV.Formula))]
[DataContract]
[XmlRoot("Formula", Namespace = "DocumentModel.Vml")]
public partial class Formula: ModelElement<DXV.Formula>
{
  /// <summary>
  ///   Equation
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Formula.Equation))]
  public string? Equation
  {
    get => GetStringProperty(ref _Equation, GetBackstageElement()?.Equation);
    set => UpdateStringField(ref _Equation, value);
  }

  private string? _Equation;
}