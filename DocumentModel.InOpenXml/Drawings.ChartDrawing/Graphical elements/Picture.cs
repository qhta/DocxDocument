namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes a picture element in chart drawings, including macro references, publishing options, non-visual properties, fill formatting, shape formatting, and style settings.
/// </summary>
/// <remarks>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.ChartDrawing.BlipFill"/> <c>&lt;cdr:blipFill&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.ChartDrawing.ShapeProperties"/> <c>&lt;cdr:spPr&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.ChartDrawing.Style"/> <c>&lt;cdr:style&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.ChartDrawing.NonVisualPictureProperties"/> <c>&lt;cdr:nvPicPr&gt;</c></description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.Picture))]
[DataContract]
[XmlRoot("Picture", Namespace = "DocumentModel.Drawings.ChartDrawing")]
public partial class Picture: ModelElement<DXDCD.Picture>
{
  /// <summary>
  /// Macro name or reference for custom functionality associated with the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Picture.Macro))]
  public string? Macro
  {
    get => _Macro ??= GetStringProperty(GetBackstageElement()?.Macro);
    set => UpdateStringField(ref _Macro, value, nameof(Macro));
  }

  private string? _Macro;

  /// <summary>
  /// Indicates whether the picture should be published to a server or external destination.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Picture.Published))]
  public bool? Published
  {
    get => _Published ??= GetValueProperty<bool>(GetBackstageElement()?.Published);
    set => UpdateField(ref _Published, value, nameof(Published));
  }

  private bool? _Published;

  /// <summary>
  /// GroupStyle settings applied to the picture for appearance customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.Style))]
  public Style? Style
  {
    get => GetElement<Style, DXDCD.Style>(ref _Style, GetBackstageElement());
    set => UpdateField(ref _Style, value, nameof(Style));
  }

  private Style? _Style;

  /// <summary>
  /// Non-visual properties for the picture, including identifiers, names, and metadata.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.NonVisualPictureProperties))]
  public NonVisualPictureProperties? NonVisualPictureProperties
  {
    get => GetElement<NonVisualPictureProperties, DXDCD.NonVisualPictureProperties>(
      ref _NonVisualPictureProperties, GetBackstageElement());
    set => UpdateField(ref _NonVisualPictureProperties, value, nameof(NonVisualPictureProperties));
  }

  private NonVisualPictureProperties? _NonVisualPictureProperties;

  /// <summary>
  /// Fill formatting for the picture.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.BlipFill))]
  public BlipFill? BlipFill
  {
    get => GetElement<BlipFill, DXDCD.BlipFill>(ref _BlipFill, GetBackstageElement());
    set => UpdateField(ref _BlipFill, value, nameof(BlipFill));
  }

  private BlipFill? _BlipFill;

  /// <summary>
  /// Shape properties for the picture, including geometry, transformations, and visual effects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties, DXDCD.ShapeProperties>(ref _ShapeProperties, GetBackstageElement());
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;
}