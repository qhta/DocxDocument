namespace DocumentModel.Drawings;
/// <summary>
///   Represents line formatting properties, including width, cap, compound type, alignment, fill, dash, join, end properties, and extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.CustomDash</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.Miter</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.LinePropertiesType))]
public abstract partial class LineProperties<T> : ModelElement<T>, ILinePropertiesExtendableElement
where T: DXD.LinePropertiesType
{
  /// <summary>
  ///   Specifies the line width in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LinePropertiesType.Width))]
  public Int32? Width
  {
    get => GetProperty(ref _Width);
    set => SetProperty(ref _Width, value);
  }
  private Int32? _Width;

  /// <summary>
  ///   Specifies the line cap type (e.g., flat, round, square).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LinePropertiesType.CapType))]
  public LineCap? CapType
  {
    get => GetProperty(ref _CapType);
    set => SetProperty(ref _CapType, value);
  }
  private LineCap? _CapType;

  /// <summary>
  ///   Specifies the compound line type (e.g., single, double, triple).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LinePropertiesType.CompoundLineType))]
  public CompoundLine? CompoundLineType
  {
    get => GetProperty(ref _CompoundLineType);
    set => SetProperty(ref _CompoundLineType, value);
  }
  private CompoundLine? _CompoundLineType;

  /// <summary>
  ///   Specifies the pen alignment for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LinePropertiesType.Alignment))]
  public PenAlignment? Alignment
  {
    get => GetProperty(ref _Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private PenAlignment? _Alignment;

  /// <summary>
  ///   Specifies the fill properties for the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  public Fill? Fill
  {
    get => GetProperty(ref _Fill);
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   Specifies the preset dash style for the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetDash))]
  public PresetLineDash? PresetDash
  {
    get => GetProperty(ref _PresetDash);
    set => SetProperty(ref _PresetDash, value);
  }
  private PresetLineDash? _PresetDash;

  /// <summary>
  ///   Specifies the custom dash pattern for the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomDash))]
  public CustomDash? CustomDash
  {
    get => GetProperty(ref _CustomDash);
    set => SetProperty(ref _CustomDash, value);
  }
  private CustomDash? _CustomDash;

  /// <summary>
  ///   Indicates that a round line join is used.
  /// </summary>
  [DefaultValue(false)]
  [DataMember]
  [OpenXmlElement(typeof(DXD.Round))]
  public Boolean? Round
  {
    get => GetProperty(ref _Round);
    set => SetProperty(ref _Round, value);
  }
  private bool? _Round;

  /// <summary>
  ///   Indicates that an angle (bevel) joint is used to connect lines.
  /// </summary>
  [DefaultValue(false)]
  [DataMember]
  [OpenXmlElement(typeof(DXD.LineJoinBevel))]
  public Boolean? LineJoinBevel
  {
    get => GetProperty(ref _LineJoinBevel);
    set => SetProperty(ref _LineJoinBevel, value);
  }
  private bool? _LineJoinBevel;

  /// <summary>
  ///   Specifies that a line join shall be mitered.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Miter))]
  public Miter? Miter
  {
    get => GetProperty(ref _Miter);
    set => SetProperty(ref _Miter, value);
  }
  private Miter? _Miter;

  /// <summary>
  ///   Specifies properties for the head end of the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.HeadEnd))]
  public HeadEnd? HeadEnd
  {
    get => GetProperty(ref _HeadEnd);
    set => SetProperty(ref _HeadEnd, value);
  }
  private HeadEnd? _HeadEnd;

  /// <summary>
  ///   Specifies properties for the tail end of the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TailEnd))]
  public TailEnd? TailEnd
  {
    get => GetProperty(ref _TailEnd);
    set => SetProperty(ref _TailEnd, value);
  }
  private TailEnd? _TailEnd;

  /// <summary>
  ///   Specifies the extension list for additional line properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LinePropertiesExtensionList))]
  public LinePropertiesExtensionList? LinePropertiesExtensionList
  {
    get => GetProperty(ref _LinePropertiesExtensionList);
    set => SetProperty(ref _LinePropertiesExtensionList, value);
  }
  private LinePropertiesExtensionList? _LinePropertiesExtensionList;
}

