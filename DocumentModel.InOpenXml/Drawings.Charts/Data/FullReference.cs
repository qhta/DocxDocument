namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a full reference to a data source range.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FullReference))]
[DataContract]
[XmlRoot("FullReference", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(MultiLevelStrRefExtension))]
[ChildOf(typeof(NumRefExtension))]
[ChildOf(typeof(StrRefExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class FullReference: ModelElement<DXO13DC.FullReference>
{
  /// <summary>
  ///   Sequence of references defining the full data range.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.FullReference.SequenceOfReferences))]
  public string? SequenceOfReferences
  {
    get => GetProperty(ref _SequenceOfReferences, GetBackstageObject()?.SequenceOfReferences);
    set => SetProperty(ref _SequenceOfReferences, value);
  }
  private string? _SequenceOfReferences;
}