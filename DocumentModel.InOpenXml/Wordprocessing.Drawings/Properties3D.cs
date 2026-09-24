using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents the set of 3D properties for a drawing element in a Wordprocessing document.
/// This class provides configuration for extrusion height, contour width, preset material, bevel effects, and color settings, enabling advanced 3D appearance and rendering for graphical objects.
/// </summary>
[DataContract]
[XmlRoot("Properties3D", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class Properties3D : ModelElement<DXO10W.Properties3D>, IDrawingProperty
{
  /// <summary>
  /// The height of the extrusion effect, specified in EMUs (English Metric Units), determining the depth of the 3D extrusion.
  /// </summary>
  public Int64? ExtrusionHeight
  {
    get => GetProperty(ref _ExtrusionHeight);
    set => SetProperty(ref _ExtrusionHeight, value);
  }
  private Int64? _ExtrusionHeight;
  /// <summary>
  /// The width of the contour applied to the 3D object, specified in EMUs, controlling the thickness of the outline.
  /// </summary>
  public Int64? ContourWidth
  {
    get => GetProperty(ref _ContourWidth);
    set => SetProperty(ref _ContourWidth, value);
  }
  private Int64? _ContourWidth;
  /// <summary>
  /// The preset material type used for rendering the 3D object, defining surface appearance such as matte, plastic, or metal.
  /// </summary>
  public PresetMaterial? PresetMaterialType
  {
    get => GetProperty(ref _PresetMaterialType);
    set => SetProperty(ref _PresetMaterialType, value);
  }
  private PresetMaterial? _PresetMaterialType;
  /// <summary>
  /// The bevel effect applied to the top face of the 3D object, specifying shape and size.
  /// </summary>
  public BevelType? BevelTop
  {
    get => GetProperty(ref _BevelTop);
    set => SetProperty(ref _BevelTop, value);
  }
  private BevelType? _BevelTop;
  /// <summary>
  /// The bevel effect applied to the bottom face of the 3D object, specifying shape and size.
  /// </summary>
  public BevelType? BevelBottom
  {
    get => GetProperty(ref _BevelBottom);
    set => SetProperty(ref _BevelBottom, value);
  }
  private BevelType? _BevelBottom;
  /// <summary>
  /// The color used for the extrusion effect, allowing customization of the 3D extrusion's appearance.
  /// </summary>
  public ExtrusionColor? ExtrusionColor
  {
    get => GetProperty(ref _ExtrusionColor);
    set => SetProperty(ref _ExtrusionColor, value);
  }
  private ExtrusionColor? _ExtrusionColor;
  /// <summary>
  /// The color used for the contour of the 3D object, allowing customization of the outline's appearance.
  /// </summary>
  public ContourColor? ContourColor
  {
    get => GetProperty(ref _ContourColor);
    set => SetProperty(ref _ContourColor, value);
  }
  private ContourColor? _ContourColor;
}