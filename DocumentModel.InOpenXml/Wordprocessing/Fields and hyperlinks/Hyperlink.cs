using DocumentModel.Math;

namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the presence of a hyperlink at the current location in a WordprocessingML document.
/// </summary>
[OpenXmlType(typeof(DXW.Hyperlink))]
[DataContract]
[XmlRoot("Hyperlink", Namespace = "DocumentModel.Wordprocessing")]
public class Hyperlink : Hyperlink<DXW.Hyperlink>
{
}