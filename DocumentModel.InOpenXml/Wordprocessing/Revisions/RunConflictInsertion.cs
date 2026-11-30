namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents inline-level content that has been inserted in conflict with edits made by other users in a WordprocessingML document.
/// This class extends <see cref = "RunTrackChangeType"/> and is used to mark content as a tracked insertion when conflicts occur, enabling revision tracking and review of conflicting inline insertions.
/// </summary>
[DataContract]
[XmlRoot("RunConflictInsertion", Namespace = "DocumentModel.Wordprocessing")]
public partial class RunConflictInsertion : RunTrackChangeType
{
}