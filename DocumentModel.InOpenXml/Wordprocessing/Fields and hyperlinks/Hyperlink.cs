using DocumentModel.Math;

namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the presence of a hyperlink at the current location in a WordprocessingML document.
/// </summary>
[OpenXmlType(typeof(DXW.Hyperlink))]
[DataContract]
[XmlRoot("Hyperlink", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Argument))]
[ChildOf(typeof(DMM.Degree))]
[ChildOf(typeof(DMM.Denominator))]
[ChildOf(typeof(DMM.FunctionName))]
[ChildOf(typeof(DMM.Limit))]
[ChildOf(typeof(DMM.Numerator))]
[ChildOf(typeof(DMM.OfficeMath))]
[ChildOf(typeof(DMM.SubArgument))]
[ChildOf(typeof(DMM.SuperArgument))]
[ChildOf(typeof(BidirectionalEmbedding))]
[ChildOf(typeof(BidirectionalOverride))]
[ChildOf(typeof(Hyperlink))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(SimpleField))]
public partial class Hyperlink : Hyperlink<DXW.Hyperlink>
{
}