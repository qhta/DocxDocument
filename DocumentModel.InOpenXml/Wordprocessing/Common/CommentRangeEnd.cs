namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the end of the range around which a comment is anchored in the content of a WordprocessingML document.
/// The Id attribute on this element is used to link the corresponding comment anchor range start element and comment reference, enabling advanced management and referencing of comment ranges within the document content.
/// </summary>
[OpenXmlType(typeof(DXW.CommentRangeEnd))]
[DataContract]
[XmlRoot("CommentRangeEnd", Namespace = "DocumentModel.Wordprocessing")]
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
[ChildOf(typeof(SdtBlock))]
[ChildOf(typeof(SdtCell))]
[ChildOf(typeof(SdtRow))]
[ChildOf(typeof(SdtRun))]
[ChildOf(typeof(SdtRunRuby))]
[ChildOf(typeof(SimpleField))]
[ChildOf(typeof(SimpleFieldRuby))]
[ChildOf(typeof(Table))]
public partial class CommentRangeEnd : MarkupEndRangeElement<DXW.CommentRangeEnd, DXW.CommentRangeStart>, ICommonContent
{
}