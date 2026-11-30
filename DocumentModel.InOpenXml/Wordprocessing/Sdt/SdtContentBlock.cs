namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the last known contents of a structured document tag around one or more block-level structures (paragraphs, tables, etc.). This element's contents shall be treated as a cache of the contents to be displayed in the structured document tag
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXW.SdtContentBlock))]
[XmlRoot("SdtContentBlock", Namespace = "DocumentModel.Wordprocessing")]
public partial class SdtContentBlock : ModelElementWithItems<DXW.SdtContentBlock>
{
}