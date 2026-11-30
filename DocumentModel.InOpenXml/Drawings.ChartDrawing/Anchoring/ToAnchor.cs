namespace DocumentModel.Drawings.ChartDrawing;
/// <summary>
/// Describes the ending anchor point for a shape in chart drawings, including horizontal and vertical position settings.
/// </summary>
[OpenXmlType(typeof(DXDCD.ToAnchor))]
[DataContract]
[XmlRoot("ToAnchor", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(RelativeAnchorSize))]
public partial class ToAnchor : MarkerType<DXDCD.ToAnchor>
{
}