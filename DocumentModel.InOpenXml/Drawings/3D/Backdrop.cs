namespace DocumentModel.Drawings;

/// <summary>
/// Represents a backdrop plane in 3D drawing space, defined by an anchor point, normal vector, and up vector.
/// </summary>
[OpenXmlType(typeof(DXD.Backdrop))]
[DataContract]
[XmlRoot("Backdrop", Namespace = "DocumentModel.Drawings")]
public partial class Backdrop: ModelElement<DXD.Backdrop>, IExtendableElement
{
  /// <summary>
  /// Anchor point of the backdrop plane.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Backdrop.Anchor))]
  public Anchor? Anchor
  {
    get => GetProperty<Anchor>(ref _Anchor, GetBackstageElement()?.Anchor);
    set => UpdateField(ref _Anchor, value);
  }
  private Anchor? _Anchor;

  /// <summary>
  /// Normal vector of the backdrop plane.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Backdrop.Normal))]
  public Vector3DType? Normal
  {
    get => GetProperty<Vector3DType>(ref _Normal, GetBackstageElement()?.Normal);
    set => UpdateField(ref _Normal, value);
  }
  private Vector3DType? _Normal;

  /// <summary>
  /// Up vector of the backdrop plane.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Backdrop.UpVector))]
  public Vector3DType? UpVector
  {
    get => GetProperty<Vector3DType>(ref _UpVector, GetBackstageElement()?.UpVector);
    set => UpdateField(ref _UpVector, value);
  }
  private Vector3DType? _UpVector;

  /// <summary>
  /// Extension list for the backdrop, allowing for additional properties or elements to be added.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Backdrop.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}