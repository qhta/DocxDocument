namespace DocumentModel.Drawings;

/// <summary>
/// Represents a 2D point with X and Y coordinates, specifically for offset purposes in the DocumentModel.Drawings namespace.
/// </summary>
[OpenXmlType(typeof(DXD.Offset))]
[DataContract]
[XmlRoot("Offset", Namespace = "DocumentModel.Drawings")] 
public partial class Offset: Point2DType<DXD.Offset>
{
  
}