namespace DocumentModel.Drawings.ChartDrawing;
/// <summary>
/// Describes the starting anchor point for a shape in chart drawings, including horizontal and vertical position settings.
/// </summary>
[OpenXmlType(typeof(DXDCD.FromAnchor))]
[DataContract]
[XmlRoot("FromAnchor", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(AbsoluteAnchorSize))]
[ChildOf(typeof(RelativeAnchorSize))]
public partial class FromAnchor : MarkerType<DXDCD.FromAnchor>
{
}