namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes a shape element in chart drawings, including macro references, text linking, locking options, publishing settings, non-visual and visual properties, style, and text body formatting.
/// </summary>
/// <remarks>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.ChartDrawing.ShapeProperties"/> <c>&lt;cdr:spPr&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.ChartDrawing.Style"/> <c>&lt;cdr:style&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.ChartDrawing.TextBody"/> <c>&lt;cdr:txBody&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.ChartDrawing.NonVisualShapeProperties"/> <c>&lt;cdr:nvSpPr&gt;</c></description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.Shape))]
[DataContract]
[XmlRoot("Shape", Namespace = "DocumentModel.Drawings.ChartDrawing")]
public partial class Shape: ModelElement<DXDCD.Shape>
{
  /// <summary>
  /// Macro name or reference for custom functionality associated with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Shape.Macro))]
  public string? Macro
  {
    get => GetStringProperty(ref _Macro, GetBackstageElement()?.Macro);
    set => UpdateStringField(ref _Macro, value);
  }

  private string? _Macro;

  /// <summary>
  /// Link to external or internal text content for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Shape.TextLink))]
  public string? TextLink
  {
    get => GetStringProperty(ref _TextLink, GetBackstageElement()?.TextLink);
    set => UpdateStringField(ref _TextLink, value);
  }

  private string? _TextLink;

  /// <summary>
  /// Indicates whether the text within the shape is locked from editing.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Shape.LockText))]
  public bool? LockText
  {
    get => GetValueProperty<bool>(ref _LockText, GetBackstageElement()?.LockText);
    set => UpdateField(ref _LockText, value);
  }

  private bool? _LockText;

  /// <summary>
  /// Indicates whether the shape should be published to a server or external destination.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Shape.Published))]
  public bool? Published
  {
    get => GetValueProperty<bool>(ref _Published, GetBackstageElement()?.Published);
    set => UpdateField(ref _Published, value);
  }

  private bool? _Published;

  /// <summary>
  /// Non-visual properties for the shape, including identifiers, names, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.NonVisualShapeProperties))]
  public NonVisualShapeProperties? NonVisualShapeProperties
  {
    get => GetElement<NonVisualShapeProperties, DXDCD.NonVisualShapeProperties>(
      ref _NonVisualShapeProperties, GetBackstageElement());
    set => UpdateField(ref _NonVisualShapeProperties, value);
  }

  private NonVisualShapeProperties? _NonVisualShapeProperties;

  /// <summary>
  /// Visual formatting and properties for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties, DXDCD.ShapeProperties>(ref _ShapeProperties, GetBackstageElement());
    set => UpdateField(ref _ShapeProperties, value);
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// GroupStyle settings applied to the shape for appearance customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Style))]
  public Style? Style
  {
    get => GetElement<Style, DXDCD.Style>(ref _Style, GetBackstageElement());
    set => UpdateField(ref _Style, value);
  }

  private Style? _Style;

  /// <summary>
  /// Text body formatting and content for the shape.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.TextBody))]
  public TextBody? TextBody
  {
    get => GetElement<TextBody, DXDCD.TextBody>(ref _TextBody, GetBackstageElement());
    set => UpdateField(ref _TextBody, value);
  }

  private TextBody? _TextBody;
}