namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the start of a range permission in a WordprocessingML document.
/// Range permissions are special bookmarks used to control which users or groups can edit a particular region of a document when document protection is enabled and set to read-only or comments. This start marker is matched with the appropriately paired end marker by matching the value of the Id attribute from the associated permEnd element.
/// </summary>
[OpenXmlType(typeof(DXW.PermStart))]
[DataContract]
[XmlRoot("PermStart", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Argument))]
[ChildOf(typeof(DMM.Degree))]
[ChildOf(typeof(DMM.Denominator))]
[ChildOf(typeof(DMM.FunctionName))]
[ChildOf(typeof(DMM.Limit))]
[ChildOf(typeof(DMM.Numerator))]
[ChildOf(typeof(DMM.OfficeMath))]
[ChildOf(typeof(DMM.Paragraph))]
[ChildOf(typeof(DMM.SubArgument))]
[ChildOf(typeof(DMM.SuperArgument))]
[ChildOf(typeof(AbstractBody<>))]
[ChildOf(typeof(BidirectionalEmbedding))]
[ChildOf(typeof(BidirectionalOverride))]
[ChildOf(typeof(Comment))]
[ChildOf(typeof(CustomXmlBlock))]
[ChildOf(typeof(CustomXmlCell))]
[ChildOf(typeof(CustomXmlRow))]
[ChildOf(typeof(Hyperlink))]
[ChildOf(typeof(HyperlinkRuby))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(RubyBase))]
[ChildOf(typeof(RunTrackChangeType))]
[ChildOf(typeof(SimpleField))]
[ChildOf(typeof(SimpleFieldRuby))]
[ChildOf(typeof(Table))]
public partial class PermStart : MarkupStartRangeElement<DXW.PermStart, DXW.PermEnd>
{
 /// <summary>
 /// Zero-based index of the first column in this row that is part of this range permission.
 /// </summary>
 public Int32? ColumnFirst { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
 /// <summary>
 /// Zero-based index of the last column in this row that is part of this range permission.
 /// </summary>
 public Int32? ColumnLast { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
 /// <summary>
 /// Alias or editing group used to determine if the current user is allowed to edit this range. If both EditorGroup and Ed are present, the value of EditorGroup is ignored.
 /// </summary>
 public RangePermissionEditingGroup? EditorGroup { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

 /// <summary>
 /// Single user for which this range permission is enabled. The editor can be specified as DOMAIN\username, user@domain.com, or user, depending on the authentication method.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXW.PermStart.Ed))]
 public string? Ed { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}