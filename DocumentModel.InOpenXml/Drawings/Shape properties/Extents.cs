namespace DocumentModel.Drawings;

/// <summary>
/// Represents a positive 2D size, defined by its length and width, specifically for extents in the DocumentModel.Drawings namespace.
/// </summary>
[OpenXmlType(typeof(DXD.Extents))]
[DataContract]
[XmlRoot("Extents", Namespace = "DocumentModel.Drawings")] 
public class Extents: PositiveSize2DType<DXD.Extents>
{
  
}