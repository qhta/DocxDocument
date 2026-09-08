namespace DocumentModel.Drawings;
/// <summary>
///   Defines the NonVisualGraphicFrameProperties Class.
/// </summary>
[OpenXmlType(typeof(DXD.NonVisualGraphicFrameProperties))]
public abstract partial class NonVisualGraphicFrameProperties<T> : ModelElement<T> where T : DX.OpenXmlElement
{
 /// <summary>
 ///   Graphic Frame Locks.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.GraphicFrameLocks))]
 public GraphicFrameLocks? GraphicFrameLocks { get => _GraphicFrameLocks; set => UpdateField(ref _GraphicFrameLocks, value); }
 private GraphicFrameLocks? _GraphicFrameLocks;

 /// <summary>
 ///   ExtensionList.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ExtensionList))]
 public IExtensionList? ExtensionList { get => _ExtensionList; set => UpdateField(ref _ExtensionList, value); }
 private IExtensionList? _ExtensionList;
}

/// <summary>
/// Specific DXD.NonVisualGraphicFrameProperties mapping class.
/// </summary>
[OpenXmlType(typeof(DXD.NonVisualGraphicFrameProperties))]
[DataContract]
[XmlRoot("NonVisualGraphicFrameProperties", Namespace = "DocumentModel.Drawings")]
public class NonVisualGraphicFrameProperties : NonVisualGraphicFrameProperties<DXD.NonVisualGraphicFrameProperties>
{
}