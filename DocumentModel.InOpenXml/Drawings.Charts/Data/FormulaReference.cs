namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a formula reference to a data source.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FormulaReference))]
[DataContract]
[XmlRoot("FormulaReference", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(MultiLevelStrRefExtension))]
[ChildOf(typeof(NumRefExtension))]
[ChildOf(typeof(StrRefExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class FormulaReference: ModelElement<DXO13DC.FormulaReference>
{
  /// <summary>
  ///   Sequence of references defined by the formula.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.FormulaReference.SequenceOfReferences))]
  public string? SequenceOfReferences
  {
    get => GetProperty(ref _SequenceOfReferences, GetBackstageObject()?.SequenceOfReferences);
    set => SetProperty(ref _SequenceOfReferences, value);
  }
  private string? _SequenceOfReferences;
}