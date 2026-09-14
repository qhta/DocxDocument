namespace DocumentModel.Drawings;

/// <summary>
///   Represents an arc path command that draws an elliptical arc from the current point to a new point.
/// </summary>
/// <remarks>
///   <para>
///   The ArcTo command draws an elliptical arc by specifying the radii of the ellipse, 
///   the starting angle, and the angle through which to sweep (swing angle).
///   </para>
///   <para>
///   This corresponds to the DrawingML arcTo path command used in custom shapes and geometries.
///   The arc is drawn as a portion of an ellipse, where the ellipse is defined by horizontal 
///   and vertical radii (WidthRadius and HeightRadius), and the arc portion is defined by 
///   StartAngle and SwingAngle.
///   </para>
///   <para>
///   All angle values are expressed in 60,000ths of a degree (e.g., 90ÄŹĹĽËť = 5,400,000).
///   All distance values are expressed as shape coordinate units which are relative to the shape's width and height.
///   </para>
/// </remarks>
[OpenXmlType(typeof(DXD.CloseShapePath))]
[DataContract]
[XmlRoot("CloseShapePath", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Path))]
public partial class CloseShapePath: ModelElement<DXD.CloseShapePath>
{
}