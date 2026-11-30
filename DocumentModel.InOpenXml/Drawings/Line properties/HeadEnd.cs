namespace DocumentModel.Drawings;

/// <summary>
///  Represents the properties for the head end of a line, including type, width, and length of the line head.
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXD.HeadEnd))]
[XmlRoot("HeadEnd", Namespace = "DocumentModel.Drawings")]
public partial class HeadEnd: LineEndPropertiesType<DXD.HeadEnd>
{
  
}