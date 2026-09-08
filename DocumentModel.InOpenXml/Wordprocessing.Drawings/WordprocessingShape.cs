namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents a shape element within a Wordprocessing document.
/// This class provides access to visual and non-visual properties, styling, text box information, and linking for shapes embedded in the document.
/// </summary>
[OpenXmlType(typeof(DXO10WDS.WordprocessingShape))]
[DataContract]
[XmlRoot("Shape", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class WordprocessingShape: ModelElement<DXO10WDS.WordprocessingShape>, DMD.IOfficeArtExtendableElement
{
  /// <summary>
  /// GroupStyle information for the shape, including line, fill, and effect styles.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WDS.ShapeStyle))]
  public ShapeStyle? ShapeStyle
  {
    get => _ShapeStyle;
    set => UpdateField(ref _ShapeStyle, value);
  }

  private ShapeStyle? _ShapeStyle;

  /// <summary>
  /// Additional text box information, such as advanced text formatting and layout options.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WDS.TextBoxInfo2))]
  public TextBoxInfo2? TextBoxInfo2
  {
    get => _TextBoxInfo2;
    set => UpdateField(ref _TextBoxInfo2, value);
  }

  private TextBoxInfo2? _TextBoxInfo2;

  /// <summary>
  /// Linked text box information, enabling chaining of text across multiple shapes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WDS.LinkedTextBox))]
  public LinkedTextBox? LinkedTextBox
  {
    get => _LinkedTextBox;
    set => UpdateField(ref _LinkedTextBox, value);
  }

  private LinkedTextBox? _LinkedTextBox;

  /// <summary>
  /// Indicates whether normal East Asian text flow is applied to the shape's content.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDS.WordprocessingShape.NormalEastAsianFlow))]
  public bool? NormalEastAsianFlow
  {
    get => _NormalEastAsianFlow;
    set => UpdateField(ref _NormalEastAsianFlow, value);
  }

  private bool? _NormalEastAsianFlow;

  /// <summary>
  /// Visual properties of the shape, such as geometry, fill, and effects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WDS.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => _ShapeProperties;
    set => UpdateField(ref _ShapeProperties, value);
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Properties for the text body within the shape, including text layout and formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WDS.TextBodyProperties))]
  public TextBodyProperties? TextBodyProperties
  {
    get => _TextBodyProperties;
    set => UpdateField(ref _TextBodyProperties, value);
  }

  private TextBodyProperties? _TextBodyProperties;

  /// <summary>
  /// Non-visual properties for the drawing element, including identifiers, names, and descriptive information.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WDS.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => _NonVisualDrawingProperties;
    set => UpdateField(ref _NonVisualDrawingProperties, value);
  }

  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual properties specific to drawing shapes, such as text box configuration and shape locks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WDS.NonVisualDrawingShapeProperties))]
  public NonVisualDrawingShapeProperties? NonVisualDrawingShapeProperties
  {
    get => _NonVisualDrawingShapeProperties;
    set => UpdateField(ref _NonVisualDrawingShapeProperties, value);
  }

  private NonVisualDrawingShapeProperties? _NonVisualDrawingShapeProperties;

  /// <summary>
  /// Non-visual properties for connector shapes, including connection locks and connection points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WDS.NonVisualConnectorProperties))]
  public NonVisualConnectorProperties? NonVisualConnectorProperties
  {
    get => _NonVisualConnectorProperties;
    set => UpdateField(ref _NonVisualConnectorProperties, value);
  }

  private NonVisualConnectorProperties? _NonVisualConnectorProperties;

  /// <summary>
  /// List of OfficeArt extensions associated with the shape, allowing for additional properties and behaviors to be defined.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10WDS.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => _OfficeArtExtensionList;
    set => UpdateField(ref _OfficeArtExtensionList, value);
  }

  private OfficeArtExtensionList? _OfficeArtExtensionList;
}