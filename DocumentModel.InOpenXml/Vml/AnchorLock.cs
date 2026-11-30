namespace DocumentModel.Vml;

/// <summary>
/// Boolean-like element that indicates whether the anchor location of a shape is locked.
/// When present, the anchor location is locked; when absent, the anchor location is not locked.
/// This element can't be replaced by simple boolean property, as it must be serialized beside other Vml items.
/// </summary>
[DataContract]
[XmlRoot("AnchorLock", Namespace = "DocumentModel.Vml")]
[OpenXmlType(typeof(DXVW.AnchorLock))]
[ChildOf(typeof(DMV.Arc))]
[ChildOf(typeof(DMV.Curve))]
[ChildOf(typeof(DMV.Group))]
[ChildOf(typeof(DMV.ImageFile))]
[ChildOf(typeof(DMV.Line))]
[ChildOf(typeof(DMV.Oval))]
[ChildOf(typeof(DMV.PolyLine))]
[ChildOf(typeof(DMV.Rectangle))]
[ChildOf(typeof(DMV.RoundRectangle))]
[ChildOf(typeof(DMV.Shape))]
[ChildOf(typeof(DMV.ShapeType))]
public partial class AnchorLock: ModelElement<DXVW.AnchorLock>
{
  
}