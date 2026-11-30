namespace DocumentModel.Drawings;

/// <summary>
///   Represents the properties for the tail end of a line, including type, width, and length of the line tail.
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXD.TailEnd))]
[XmlRoot("TailEnd", Namespace = "DocumentModel.Drawings")]
public partial class TailEnd: LineEndPropertiesType<DXD.TailEnd>
{
  
}