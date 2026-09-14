namespace DocumentModel.Drawings;
/// <summary>
///   Defines the NonVisualGraphicFrameProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.NonVisualDrawingProperties</description></item>
/// </list>
/// </remarks>
[ChildOf(typeof(DMWD.GraphicFrame))]
public abstract partial class NonVisualGraphicFrameProperties<T> : ModelElement<T> where T : DX.OpenXmlCompositeElement
{
 /// <summary>
 ///   Graphic Frame Locks.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.GraphicFrameLocks))]
 public GraphicFrameLocks? GraphicFrameLocks
 {
   get => GetElement<GraphicFrameLocks?, DXD.GraphicFrameLocks>(ref _GraphicFrameLocks, GetBackstageObject());
   set => SetProperty(ref _GraphicFrameLocks, value);
 }
 private GraphicFrameLocks? _GraphicFrameLocks;

 /// <summary>
 ///   ExtensionList.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ExtensionList))]
 public IExtensionList? ExtensionList
 {
   get => GetElement<IExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
   set => SetProperty(ref _ExtensionList, value);
 }
 private IExtensionList? _ExtensionList;
}

/// <summary>
/// Specific DXD.NonVisualGraphicFrameProperties mapping class.
/// </summary>
[OpenXmlType(typeof(DXD.NonVisualGraphicFrameProperties))]
[DataContract]
[XmlRoot("NonVisualGraphicFrameProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMWD.GraphicFrame))]
public class NonVisualGraphicFrameProperties : NonVisualGraphicFrameProperties<DXD.NonVisualGraphicFrameProperties>
{
}
