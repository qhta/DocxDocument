using System.Runtime.Serialization.DataContracts;

namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a reference to a footnote within a WordprocessingML document.
/// </summary>
/// <remarks>A FootnoteReference element is used to indicate the presence of a footnote at a specific location in
/// the document content. It links the main document text to the corresponding footnote entry, allowing applications to
/// display or process footnotes appropriately. This element is typically used when parsing or generating
/// WordprocessingML documents that include footnotes.</remarks>
[DataContract]
[XmlRoot("FootnoteReference", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.FootnoteReference))]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public partial class FootnoteReference: FootnoteEndnoteReference<DXW.FootnoteReference>
{

}