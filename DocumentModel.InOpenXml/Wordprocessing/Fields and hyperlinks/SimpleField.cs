namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the presence of a simple field at the current location in a WordprocessingML document.
/// The semantics of this field are defined via its field codes. Simple fields provide a way to insert dynamic content, such as references, calculations, or dates, using a single field code instruction.
/// </summary>
[OpenXmlType(typeof(DXW.SimpleField))]
[DataContract]
[XmlRoot("SimpleField", Namespace = "DocumentModel.Wordprocessing")]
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
public partial class SimpleField : SimpleField<DXW.SimpleField>
{
}