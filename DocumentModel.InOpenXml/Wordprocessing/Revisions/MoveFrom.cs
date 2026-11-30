namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a move-from track change marker in a WordprocessingML document.
/// This class extends <see cref = "TrackChangeType"/> and is used to indicate that content has been moved away from its original location as part of tracked changes, enabling revision tracking and review of content relocations within the document.
/// </summary>
[OpenXmlType(typeof(DXW.MoveFrom))]
[DataContract]
[XmlRoot("MoveFrom", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(ParagraphMarkRunProperties))]
[ChildOf(typeof(PreviousParagraphMarkRunProperties))]
public partial class MoveFrom : TrackChangeType<DXW.MoveFrom>
{
}