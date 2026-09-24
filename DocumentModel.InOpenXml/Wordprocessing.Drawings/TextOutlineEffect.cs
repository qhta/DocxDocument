using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents the outline effect applied to text in a Wordprocessing document.
/// This class provides properties for configuring line width, cap type, compound line style, alignment, fill, dash style, and join properties, enabling advanced visual effects for text outlines.
/// </summary>
[DataContract]
[XmlRoot("TextOutlineEffect", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class TextOutlineEffect : ModelElement<DXO10W.TextOutlineEffect>, IDrawingProperty
{
  /// <summary>
  /// The width of the outline line, specified in units relevant to the document.
  /// </summary>
  public Int32? LineWidth
  {
    get => GetProperty(ref _LineWidth);
    set => SetProperty(ref _LineWidth, value);
  }
  private Int32? _LineWidth;
  /// <summary>
  /// The cap type applied to the ends of the outline line, such as flat, round, or square.
  /// </summary>
  public LineCap? CapType
  {
    get => GetProperty(ref _CapType);
    set => SetProperty(ref _CapType, value);
  }
  private LineCap? _CapType;
  /// <summary>
  /// The compound line style, specifying whether the outline is single, double, or another compound type.
  /// </summary>
  public CompoundLine? Compound
  {
    get => GetProperty(ref _Compound);
    set => SetProperty(ref _Compound, value);
  }
  private CompoundLine? _Compound;
  /// <summary>
  /// The alignment of the outline pen, specifying how the outline is positioned relative to the text edge.
  /// </summary>
  public PenAlignment? Alignment
  {
    get => GetProperty(ref _Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private PenAlignment? _Alignment;
  /// <summary>
  /// Indicates that no fill is applied to the outline.
  /// </summary>
  public bool? NoFillEmpty
  {
    get => GetProperty(ref _NoFillEmpty);
    set => SetProperty(ref _NoFillEmpty, value);
  }
  private bool? _NoFillEmpty;
  /// <summary>
  /// The solid color fill properties for the outline, specifying a single color fill.
  /// </summary>
  public SolidColorFillProperties? SolidColorFillProperties
  {
    get => GetProperty(ref _SolidColorFillProperties);
    set => SetProperty(ref _SolidColorFillProperties, value);
  }
  private SolidColorFillProperties? _SolidColorFillProperties;
  /// <summary>
  /// The gradient fill properties for the outline, specifying a color gradient fill.
  /// </summary>
  public GradientFillProperties? GradientFillProperties
  {
    get => GetProperty(ref _GradientFillProperties);
    set => SetProperty(ref _GradientFillProperties, value);
  }
  private GradientFillProperties? _GradientFillProperties;
  /// <summary>
  /// The preset line dash style for the outline, such as solid, dash, or dot.
  /// </summary>
  public PresetLineDash? PresetLineDashProperties
  {
    get => GetProperty(ref _PresetLineDashProperties);
    set => SetProperty(ref _PresetLineDashProperties, value);
  }
  private PresetLineDash? _PresetLineDashProperties;
  /// <summary>
  /// Indicates that the outline uses a round join style.
  /// </summary>
  public bool? RoundEmpty
  {
    get => GetProperty(ref _RoundEmpty);
    set => SetProperty(ref _RoundEmpty, value);
  }
  private bool? _RoundEmpty;
  /// <summary>
  /// Indicates that the outline uses a bevel join style.
  /// </summary>
  public bool? BevelEmpty
  {
    get => GetProperty(ref _BevelEmpty);
    set => SetProperty(ref _BevelEmpty, value);
  }
  private bool? _BevelEmpty;
  /// <summary>
  /// The miter join properties for the outline, specifying the miter limit and related settings.
  /// </summary>
  public LineJoinMiterProperties? LineJoinMiterProperties
  {
    get => GetProperty(ref _LineJoinMiterProperties);
    set => SetProperty(ref _LineJoinMiterProperties, value);
  }
  private LineJoinMiterProperties? _LineJoinMiterProperties;
}