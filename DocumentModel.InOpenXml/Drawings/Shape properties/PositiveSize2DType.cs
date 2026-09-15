namespace DocumentModel.Drawings;

/// <summary>
///   Represents a positive 2D size, defined by its length and width.
/// </summary>
[OpenXmlType(typeof(DXD.PositiveSize2DType))]
public partial class PositiveSize2DType<T>: ModelElement<T> where T : DXD.PositiveSize2DType
{
  /// <summary>
  ///   Length of the extent.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PositiveSize2DType.Cx))]
  public Int64? Cx
  {
    get => GetProperty(ref _Cx, GetBackstageObject()?.Cx);
    set => SetProperty(ref _Cx, value);
  }
  private Int64? _Cx;

  /// <summary>
  ///   Width of the extent.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PositiveSize2DType.Cy))]
  public Int64? Cy
  {
    get => GetProperty(ref _Cy, GetBackstageObject()?.Cy);
    set => SetProperty(ref _Cy, value);
  }
  private Int64? _Cy;
}