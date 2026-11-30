namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the end of a single range permission within a WordprocessingML document.
/// This end marker is matched with the appropriately paired start marker by matching the value of the Id attribute from the associated permStart element, enabling advanced management and enforcement of document editing permissions for specific content ranges.
/// </summary>
[OpenXmlType(typeof(DXW.PermEnd))]
[DataContract]
[XmlRoot("PermEnd", Namespace = "DocumentModel.Wordprocessing")]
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
public partial class PermEnd : MarkupEndRangeElement<DXW.PermEnd, DXW.PermStart>
{
}