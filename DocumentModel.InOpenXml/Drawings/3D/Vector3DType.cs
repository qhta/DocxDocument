namespace DocumentModel.Drawings;

/// <summary>
///   Represents a 3D vector with distances along the X, Y, and Z axes.
/// </summary>
[OpenXmlType(typeof(DXD.Vector3DType))]
[DataContract]
[XmlRoot("Vector3DType", Namespace = "DocumentModel.Drawings")]
public partial class Vector3DType: ModelElement<DXD.Vector3DType>
{
  /// <summary>
  ///   Distance along the X-axis in 3D space.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Vector3DType.Dx))]
  public Int64? Dx
  {
    get => GetValueProperty<Int64>(ref _Dx, GetBackstageElement()?.Dx);
    set => UpdateField(ref _Dx, value);
  }
  private Int64? _Dx;

  /// <summary>
  ///   Distance along the Y-axis in 3D space.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Vector3DType.Dy))]
  public Int64? Dy
  {
    get => GetValueProperty<Int64>(ref _Dy, GetBackstageElement()?.Dy);
    set => UpdateField(ref _Dy, value);
  }
  private Int64? _Dy;

  /// <summary>
  ///   Distance along the Z-axis in 3D space.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Vector3DType.Dz))]
  public Int64? Dz
  {
    get => GetValueProperty<Int64>(ref _Dz, GetBackstageElement()?.Dz);
    set => UpdateField(ref _Dz, value);
  }
  private Int64? _Dz;
}