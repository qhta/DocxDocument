namespace DocumentModel.Drawings;

/// <summary>
/// Represents a 2D point with X and Y coordinates, specifically for offset purposes in the DocumentModel.Drawings namespace.
/// </summary>
[OpenXmlType(typeof(DXD.ChildOffset))]
[DataContract]
[XmlRoot("ChildOffset", Namespace = "DocumentModel.Drawings")] 
public partial class ChildOffset: Point2DType<DXD.ChildOffset>
{
  
}