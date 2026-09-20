namespace DocumentModel.Drawings;

/// <summary>
/// Represents hidden line properties for a drawing element, including width, cap, compound type, alignment, fill, dash, join, end properties, and extensions.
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
[OpenXmlType(typeof(DXO10D.HiddenLineProperties))]
[DataContract]
[XmlRoot("HiddenLineProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(ShapePropertiesExtension))]
public partial class HiddenLineProperties: ModelElement<DXO10D.HiddenLineProperties>, ILinePropertiesExtendableElement
{
  /// <summary>
  /// Specifies the line width in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenLineProperties.Width))]
  public Int32? Width
  {
    get => GetProperty(ref _Width, GetBackstageObject()?.Width);
    set => SetProperty(ref _Width, value);
  }
  private Int32? _Width;

  /// <summary>
  /// Specifies the line cap type (e.g., flat, round, square).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenLineProperties.CapType))]
  public LineCap? CapType
  {
    get => GetProperty(ref _CapType, GetBackstageObject()?.CapType);
    set => SetProperty(ref _CapType, value);
  }
  private LineCap? _CapType;

  /// <summary>
  /// Specifies the compound line type (e.g., single, double, triple).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenLineProperties.CompoundLineType))]
  public CompoundLine? CompoundLineType
  {
    get => GetProperty(ref _CompoundLineType, GetBackstageObject()?.CompoundLineType);
    set => SetProperty(ref _CompoundLineType, value);
  }
  private CompoundLine? _CompoundLineType;

  /// <summary>
  /// Specifies the pen alignment for the line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenLineProperties.Alignment))]
  public PenAlignment? Alignment
  {
    get => GetProperty(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private PenAlignment? _Alignment;

  /// <summary>
  /// Specifies the fill formatting for the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public Fill? Fill
  {
    get => GetElement(ref _Fill, GetBackstageObject(), 
      typeof(DXD.GradientFill),
      typeof(DXD.NoFill),
      typeof(DXD.PatternFill),
      typeof(DXD.SolidFill));
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;


  ///// <summary>
  ///// Specifies the fill formatting for the line.
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DXD.Fill))]
  //public NoFill? NoFill
  //{
  //  get => GetElement(ref _NoFill, GetBackstageObject(), typeof(DXD.NoFill));
  //  set => SetProperty(ref _NoFill, value);
  //}
  //private NoFill? _NoFill;

  /// <summary>
  /// Specifies the preset dash style for the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetDash))]
  public PresetLineDash? PresetDash
  {
    get => GetElement(ref _PresetDash, GetBackstageObject(), typeof(DXD.PresetDash));
    set => SetProperty(ref _PresetDash, value);
  }
  private PresetLineDash? _PresetDash;

  /// <summary>
  /// Specifies the custom dash pattern for the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomDash))]
  public CustomDash? CustomDash
  {
    get => GetElement(ref _CustomDash, GetBackstageObject(), typeof(DXD.CustomDash));
    set => SetProperty(ref _CustomDash, value);
  }
  private CustomDash? _CustomDash;

  /// <summary>
  /// Indicates that a round line join is used.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Round))]
  public bool? Round
  {
    get => GetElement(ref _Round, GetBackstageObject(), typeof(DXD.Round));
    set => SetProperty(ref _Round, value);
  }
  private bool? _Round;

  /// <summary>
  /// Indicates that an angle (bevel) joint is used to connect lines.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LineJoinBevel))]
  public bool? LineJoinBevel
  {
    get => GetElement(ref _LineJoinBevel, GetBackstageObject(), typeof(DXD.LineJoinBevel));
    set => SetProperty(ref _LineJoinBevel, value);
  }
  private bool? _LineJoinBevel;

  /// <summary>
  /// Specifies that a line join shall be mitered.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Miter))]
  public Miter? Miter
  {
    get => GetElement(ref _Miter, GetBackstageObject(), typeof(DXD.Miter));
    set => SetProperty(ref _Miter, value);
  }
  private Miter? _Miter;

  /// <summary>
  /// Specifies properties for the head end of the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LineEndPropertiesType))]
  public LineEndPropertiesType? HeadEnd
  {
    get => GetElement(ref _HeadEnd, GetBackstageObject(), typeof(DXD.LineEndPropertiesType));
    set => SetProperty(ref _HeadEnd, value);
  }
  private LineEndPropertiesType? _HeadEnd;

  /// <summary>
  /// Specifies properties for the tail end of the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LineEndPropertiesType))]
  public LineEndPropertiesType? TailEnd
  {
    get => GetElement(ref _TailEnd, GetBackstageObject(), typeof(DXD.LineEndPropertiesType));
    set => SetProperty(ref _TailEnd, value);
  }
  private LineEndPropertiesType? _TailEnd;

  /// <summary>
  /// Specifies the extension list for additional line properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LinePropertiesExtensionList))]
  public LinePropertiesExtensionList? LinePropertiesExtensionList
  {
    get => GetElement(ref _LinePropertiesExtensionList, GetBackstageObject(), typeof(DXD.LinePropertiesExtensionList));
    set => SetProperty(ref _LinePropertiesExtensionList, value);
  }
  private LinePropertiesExtensionList? _LinePropertiesExtensionList;
}

