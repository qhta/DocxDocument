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
    get => _Equation ??= (string?)GetProperty<string?>(GetBackstageElement()?.Equation);
    set => UpdateField(ref _Equation, value, nameof(Equation));
  }

  private string? _Equation;
}