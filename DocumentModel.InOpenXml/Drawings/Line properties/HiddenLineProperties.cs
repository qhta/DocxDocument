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
    get => GetProperty<int>(ref _Width, GetBackstageObject()?.Width);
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
    get => GetProperty<LineCap>(ref _CapType, GetBackstageObject()?.CapType);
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
    get => GetProperty<CompoundLine>(ref _CompoundLineType, GetBackstageObject()?.CompoundLineType);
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
    get => GetProperty<PenAlignment>(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private PenAlignment? _Alignment;

  /// <summary>
  /// Specifies the fill formatting for the line.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Fill))]
  public Fill? Fill
  {
    get => GetElement<Fill?, DXD.Fill>(ref _Fill, GetBackstageObject());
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
  //  get => GetElement<NoFill?, DXD.NoFill>(ref _NoFill, GetBackstageObject());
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
    get => GetElement<PresetLineDash?, DXD.PresetDash>(ref _PresetDash, GetBackstageObject());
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
    get => GetElement<CustomDash?, DXD.CustomDash>(ref _CustomDash, GetBackstageObject());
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
    get => GetElement<bool?, DXD.Round>(ref _Round, GetBackstageObject());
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
    get => GetElement<bool?, DXD.LineJoinBevel>(ref _LineJoinBevel, GetBackstageObject());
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
    get => GetElement<Miter?, DXD.Miter>(ref _Miter, GetBackstageObject());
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
    get => GetElement<LineEndPropertiesType?, DXD.LineEndPropertiesType>(ref _HeadEnd, GetBackstageObject());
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
    get => GetElement<LineEndPropertiesType?, DXD.LineEndPropertiesType>(ref _TailEnd, GetBackstageObject());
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
    get => GetElement<LinePropertiesExtensionList?, DXD.LinePropertiesExtensionList>(ref _LinePropertiesExtensionList, GetBackstageObject());
    set => SetProperty(ref _LinePropertiesExtensionList, value);
  }
  private LinePropertiesExtensionList? _LinePropertiesExtensionList;
}
