namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the start of a custom XML conflict insertion range in a WordprocessingML document.
/// This class extends <see cref = "TrackChangeType"/> and is used to mark the beginning of a region where custom XML content has been inserted in conflict with other changes, enabling revision tracking and review of conflicting custom XML insertions.
/// </summary>
[OpenXmlType(typeof(DXO10W.CustomXmlConflictInsertionRangeStart))]
[DataContract]
[XmlRoot("CustomXmlConflictInsertionRangeStart", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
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
[ChildOf(typeof(CustomXmlBlock))]
[ChildOf(typeof(CustomXmlCell))]
[ChildOf(typeof(CustomXmlRow))]
[ChildOf(typeof(Hyperlink))]
[ChildOf(typeof(HyperlinkRuby))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(RubyBase))]
[ChildOf(typeof(RunTrackChangeType))]
[ChildOf(typeof(SdtBlock))]
[ChildOf(typeof(SdtCell))]
[ChildOf(typeof(SdtRow))]
[ChildOf(typeof(SdtRun))]
[ChildOf(typeof(SdtRunRuby))]
[ChildOf(typeof(SimpleField))]
[ChildOf(typeof(SimpleFieldRuby))]
[ChildOf(typeof(Table))]
public partial class CustomXmlConflictInsertionRangeStart : MarkupStartRangeElement<DXO10W.CustomXmlConflictInsertionRangeStart, DXO10W.CustomXmlConflictInsertionRangeEnd>
{
}