namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a reference to a level in a data source.
/// </summary>
[OpenXmlType(typeof(DXO13DC.LevelReference))]
[DataContract]
[XmlRoot("LevelReference", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(MultiLevelStrRefExtension))]
[ChildOf(typeof(NumRefExtension))]
[ChildOf(typeof(StrRefExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class LevelReference: ModelElement<DXO13DC.LevelReference>
{
  /// <summary>
  ///   Sequence of references defining the level data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.LevelReference.SequenceOfReferences))]
  public string? SequenceOfReferences
  {
    get => GetProperty(ref _SequenceOfReferences, GetBackstageObject()?.SequenceOfReferences);
    set => SetProperty(ref _SequenceOfReferences, value);
  }
  private string? _SequenceOfReferences;
}