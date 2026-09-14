namespace DocumentModel.Drawings;

/// <summary>
/// Represents a backdrop plane in 3D drawing space, defined by an anchor point, normal vector, and up vector.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Anchor</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Backdrop))]
[DataContract]
[XmlRoot("Backdrop", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.Diagrams.Scene3D))]
[ChildOf(typeof(HiddenScene3D))]
[ChildOf(typeof(Scene3DType))]
public partial class Backdrop: ModelElement<DXD.Backdrop>
{
  /// <summary>
  /// Anchor point of the backdrop plane.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Backdrop.Anchor))]
  public Anchor? Anchor
  {
    get => GetProperty<Anchor>(ref _Anchor, GetBackstageObject()?.Anchor);
    set => SetProperty(ref _Anchor, value);
  }
  private Anchor? _Anchor;

  /// <summary>
  /// Normal vector of the backdrop plane.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Backdrop.Normal))]
  public Vector3DType? Normal
  {
    get => GetProperty<Vector3DType>(ref _Normal, GetBackstageObject()?.Normal);
    set => SetProperty(ref _Normal, value);
  }
  private Vector3DType? _Normal;

  /// <summary>
  /// Up vector of the backdrop plane.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Backdrop.UpVector))]
  public Vector3DType? UpVector
  {
    get => GetProperty<Vector3DType>(ref _UpVector, GetBackstageObject()?.UpVector);
    set => SetProperty(ref _UpVector, value);
  }
  private Vector3DType? _UpVector;

  /// <summary>
  /// Extension list for the backdrop, allowing for additional properties or elements to be added.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Backdrop.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
