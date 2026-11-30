namespace DocumentModel.Wordprocessing;
/// <summary>
///   Interface for elements that can be included in a structured document tag element
/// </summary>
[DataContract]
[XmlRoot("ISdtContent", Namespace = "DocumentModel.Wordprocessing")]
public partial class ISdtContent : ModelElement //<DXW.SdtContent>
{
}