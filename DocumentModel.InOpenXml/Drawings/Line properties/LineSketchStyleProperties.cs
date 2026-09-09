namespace DocumentModel.Drawings;

/// <summary>
///   Represents sketch style properties for a line in DrawingML, including geometry, sketch type, and seed information for randomized rendering effects.
///   Enables advanced visual effects for lines, such as hand-drawn or artistic styles, by configuring geometry and sketch parameters.
/// </summary>
[OpenXmlType(typeof(DXO21DSS.LineSketchStyleProperties))]
[DataContract]
[XmlRoot("LineSketchStyleProperties", Namespace = "DocumentModel.Drawings")]
public partial class LineSketchStyleProperties: ModelElement<DXO21DSS.LineSketchStyleProperties>,
  IOfficeArtExtendableElement
{
  /// <summary>
  ///   Identifier for the sketch style definition, referencing a specific sketch style preset or configuration.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO21DSS.LineSketchStyleProperties.Sd))]
  public UInt32? Sd
  {
    get => GetProperty<uint>(ref _Sd, GetBackstageElement()?.Sd);
    set => SetProperty(ref _Sd, value);
  }
  private UInt32? _Sd;

  /// <summary>
  ///   Custom geometry used for the sketch style, allowing for user-defined shapes and paths.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomGeometry))]
  public CustomGeometry? CustomGeometry
  {
    get => GetElement<CustomGeometry?, DXD.CustomGeometry>(ref _CustomGeometry, GetBackstageElement());
    set => SetProperty(ref _CustomGeometry, value);
  }
  private CustomGeometry? _CustomGeometry;

  /// <summary>
  ///   Preset geometry used for the sketch style, selecting from predefined shapes and line types.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetGeometry))]
  public PresetGeometry? PresetGeometry
  {
    get => GetElement<PresetGeometry?, DXD.PresetGeometry>(ref _PresetGeometry, GetBackstageElement());
    set => SetProperty(ref _PresetGeometry, value);
  }
  private PresetGeometry? _PresetGeometry;

  /// <summary>
  ///   Additional properties for the sketch style type, specifying rendering options and style variations.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DSS.LineSketchTypeProperties))]
  public LineSketchTypeProperties? LineSketchTypeProperties
  {
    get => GetElement<LineSketchTypeProperties?, DXO21DSS.LineSketchTypeProperties>(ref _LineSketchTypeProperties, GetBackstageElement());
    set => SetProperty(ref _LineSketchTypeProperties, value);
  }
  private LineSketchTypeProperties? _LineSketchTypeProperties;

  /// <summary>
  ///   Seed value for generating the sketch style, enabling randomized or unique hand-drawn effects for each instance.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21DSS.LineSketchSeed))]
  public string? LineSketchSeed
  {
    get => GetElement<string?, DXO21DSS.LineSketchSeed>(ref _LineSketchSeed, GetBackstageElement());
    set => SetProperty(ref _LineSketchSeed, value);
  }
  private string? _LineSketchSeed;

  /// <summary>
  ///   List of OfficeArt extension elements for the sketch style, supporting extensibility and application-specific data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetElement<OfficeArtExtensionList?, DXOD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageElement());
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}