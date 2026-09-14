namespace DocumentModel.Vml;

/// <summary>
///   Single Formula.
/// </summary>
[OpenXmlType(typeof(DXV.Formula))]
[DataContract]
[XmlRoot("Formula", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(Formulas))]
public partial class Formula: ModelElement<DXV.Formula>
{
  /// <summary>
  ///   Equation
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Formula.Equation))]
  public string? Equation
  {
    get => GetProperty(ref _Equation, GetBackstageObject()?.Equation);
    set => SetProperty(ref _Equation, value);
  }
  private string? _Equation;
}