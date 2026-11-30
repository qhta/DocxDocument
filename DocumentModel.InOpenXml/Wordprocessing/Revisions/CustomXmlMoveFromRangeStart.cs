namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the start of a custom XML move-from range in a WordprocessingML document.
/// This class extends <see cref = "TrackChangeType"/> and is used to mark the beginning of a region where custom XML content has been moved from its original location as part of tracked changes, enabling revision tracking and review of custom XML moves.
/// </summary>
[OpenXmlType(typeof(DXW.CustomXmlMoveFromRangeStart))]
[DataContract]
[XmlRoot("CustomXmlMoveFromRangeStart", Namespace = "DocumentModel.Wordprocessing")]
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
public partial class CustomXmlMoveFromRangeStart : MarkupStartRangeElement<DXW.CustomXmlMoveFromRangeStart, DXW.CustomXmlMoveFromRangeEnd>
{
}