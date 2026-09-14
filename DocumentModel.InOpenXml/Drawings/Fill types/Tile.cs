namespace DocumentModel.Drawings;
/// <summary>
///   Represents tiling options for a fill, including offset, scaling, flipping, and alignment.
/// </summary>
[OpenXmlType(typeof(DXD.Tile))]
[DataContract]
[XmlRoot("Tile", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BlipFill))]
[ChildOf(typeof(DMD.Pictures.BlipFill))]
public partial class Tile : ModelElement<DXD.Tile>
{
  /// <summary>
  ///   Horizontal offset for the tile.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Tile.HorizontalOffset))]
  public Int64? HorizontalOffset
  {
    get => GetProperty(ref _HorizontalOffset, GetBackstageObject()?.HorizontalOffset);
    set => SetProperty(ref _HorizontalOffset, value);
  }
  private Int64? _HorizontalOffset;

  /// <summary>
  ///   Vertical offset for the tile.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Tile.VerticalOffset))]
  public Int64? VerticalOffset
  {
    get => GetProperty(ref _VerticalOffset, GetBackstageObject()?.VerticalOffset);
    set => SetProperty(ref _VerticalOffset, value);
  }
  private Int64? _VerticalOffset;

  /// <summary>
  ///   Horizontal scaling ratio for the tile.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Tile.HorizontalRatio))]
  public Int32? HorizontalRatio
  {
    get => GetProperty(ref _HorizontalRatio, GetBackstageObject()?.HorizontalRatio);
    set => SetProperty(ref _HorizontalRatio, value);
  }
  private Int32? _HorizontalRatio;

  /// <summary>
  ///   Vertical scaling ratio for the tile.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Tile.VerticalRatio))]
  public Int32? VerticalRatio
  {
    get => GetProperty(ref _VerticalRatio, GetBackstageObject()?.VerticalRatio);
    set => SetProperty(ref _VerticalRatio, value);
  }
  private Int32? _VerticalRatio;

  /// <summary>
  ///   Tile flipping mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Tile.Flip))]
  public TileFlip? Flip
  {
    get => GetProperty(ref _Flip, GetBackstageObject()?.Flip);
    set => SetProperty(ref _Flip, value);
  }
  private TileFlip? _Flip;

  /// <summary>
  ///   Alignment of the tile within the filled area.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Tile.Alignment))]
  public RectangleAlignment? Alignment
  {
    get => GetProperty(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private RectangleAlignment? _Alignment;
}