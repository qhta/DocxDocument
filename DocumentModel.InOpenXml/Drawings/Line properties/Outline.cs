namespace DocumentModel.Drawings;


/// <summary>
/// Concrete implementation of LineProperties for the DXD.Outline element.
/// </summary>
[OpenXmlType(typeof(DXD.Outline))]
[DataContract]
[XmlRoot("Outline", Namespace = "DocumentModel.Drawings")]
public partial class Outline : LineProperties<DXD.Outline>
{

}