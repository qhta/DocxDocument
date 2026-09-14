namespace DocumentModel.Drawings.Pictures;

/// <summary>
///   Represents a picture fill in DrawingML, providing configuration for image-based fills in shapes and graphical elements.
///   Supports DPI settings, rotation, image source, cropping, tiling, and stretching for advanced picture fill effects.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Blip</description></item>
/// <item><description>DocumentModel.Drawings.Stretch</description></item>
/// <item><description>DocumentModel.Drawings.Tile</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDP.BlipFill))]
[DataContract]
[XmlRoot("BlipFill", Namespace = "DocumentModel.Drawings.Pictures")]
[ChildOf(typeof(Picture))]
public partial class BlipFill: ModelElement<DXDP.BlipFill>
{
  public BlipFill() { }

  /// <summary>
  ///   Dots per inch (DPI) setting for the picture fill, controlling image resolution and scaling.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDP.BlipFill.Dpi))]
  public UInt32? Dpi
  {
    get => GetProperty<uint>(ref _Dpi, GetBackstageObject()?.Dpi);
    set => SetProperty(ref _Dpi, value);
  }
  private UInt32? _Dpi;

  /// <summary>
  ///   Indicates whether the picture fill rotates with the shape when the shape is rotated.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDP.BlipFill.RotateWithShape))]
  public bool? RotateWithShape
  {
    get => GetProperty<bool>(ref _RotateWithShape, GetBackstageObject()?.RotateWithShape);
    set => SetProperty(ref _RotateWithShape, value);
  }
  private bool? _RotateWithShape;

  /// <summary>
  ///   The image (blip) used for the picture fill, referencing the embedded or linked image data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDP.BlipFill.Blip))]
  public Blip? Blip
  {
    get => GetProperty<Blip>(ref _Blip, GetBackstageObject()?.Blip);
    set { SetProperty(ref _Blip, value); }
  }
  private Blip? _Blip;

  /// <summary>
  ///   Source rectangle for cropping the image, specifying the portion of the image to use for the fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDP.BlipFill.SourceRectangle))]
  public RelativeRectangleType? SourceRectangle
  {
    get => GetProperty<RelativeRectangleType>(ref _SourceRectangle, GetBackstageObject()?.SourceRectangle);
    set => SetProperty(ref _SourceRectangle, value);
  }
  private RelativeRectangleType? _SourceRectangle;

  /// <summary>
  ///   Tiling configuration for the picture fill, specifying how the image is repeated to fill the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Tile))]
  public Tile? Tile
  {
    get => GetElement<Tile?, DXD.Tile>(ref _Tile, GetBackstageObject());
    set => SetProperty(ref _Tile, value);
  }
  private Tile? _Tile;

  /// <summary>
  ///   Stretch configuration for the picture fill, specifying how the image is stretched to fit the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Stretch))]
  public Stretch? Stretch
  {
    get => GetElement<Stretch?, DXD.Stretch>(ref _Stretch, GetBackstageObject());
    set => SetProperty(ref _Stretch, value);
  }
  private Stretch? _Stretch;
}
