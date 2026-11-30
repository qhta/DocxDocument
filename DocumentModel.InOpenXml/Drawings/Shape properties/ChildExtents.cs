namespace DocumentModel.Drawings;

/// <summary>
/// Represents a positive 2D size, defined by its length and width, specifically for extents in the DocumentModel.Drawings namespace.
/// </summary>
[OpenXmlType(typeof(DXD.ChildExtents))]
[DataContract]
[XmlRoot("ChildExtents", Namespace = "DocumentModel.Drawings")] 
public partial class ChildExtents: PositiveSize2DType<DXD.ChildExtents>
{
  
}