namespace DocumentModel.Drawings;


/// <summary>
/// Concrete implementation of LineProperties for the DXD.Underline element.
/// </summary>
[OpenXmlType(typeof(DXD.Underline))]
[DataContract]
[XmlRoot("Underline", Namespace = "DocumentModel.Drawings")]
public partial class Underline : LineProperties<DXD.Underline>
{

}