using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the Series Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.Series))]
[DataContract]
[XmlRoot("Series", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class Series: ModelElement<DXO16DCD.Series>
{
  /// <summary>
  /// Specifies the layout id.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Series.LayoutId))]
  public SeriesLayout? LayoutId
  {
    get => GetProperty<SeriesLayout>(ref _LayoutId, GetBackstageElement()?.LayoutId);
    set => UpdateField(ref _LayoutId, value);
  }
  private SeriesLayout? _LayoutId;

  /// <summary>
  /// Specifies the hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Series.Hidden))]
  public bool? Hidden
  {
    get => GetProperty<bool>(ref _Hidden, GetBackstageElement()?.Hidden);
    set => UpdateField(ref _Hidden, value);
  }
  private bool? _Hidden;

  /// <summary>
  /// Specifies the owner idx.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Series.OwnerIdx))]
  public UInt32? OwnerIdx
  {
    get => GetProperty<uint>(ref _OwnerIdx, GetBackstageElement()?.OwnerIdx);
    set => UpdateField(ref _OwnerIdx, value);
  }
  private UInt32? _OwnerIdx;

  /// <summary>
  /// Specifies the unique id.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Series.UniqueId))]
  public string? UniqueId
  {
    get => GetProperty(ref _UniqueId, GetBackstageElement()?.UniqueId);
    set => UpdateField(ref _UniqueId, value);
  }
  private string? _UniqueId;

  /// <summary>
  /// Specifies the format idx.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Series.FormatIdx))]
  public UInt32? FormatIdx
  {
    get => GetProperty<uint>(ref _FormatIdx, GetBackstageElement()?.FormatIdx);
    set => UpdateField(ref _FormatIdx, value);
  }
  private UInt32? _FormatIdx;

  /// <summary>
  /// Specifies the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Series.Text))]
  public Text? Text
  {
    get => GetProperty<Text>(ref _Text, GetBackstageElement()?.Text);
    set => UpdateField(ref _Text, value);
  }
  private Text? _Text;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Series.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the value colors.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Series.ValueColors))]
  public ValueColors? ValueColors
  {
    get => GetProperty<ValueColors>(ref _ValueColors, GetBackstageElement()?.ValueColors);
    set => UpdateField(ref _ValueColors, value);
  }
  private ValueColors? _ValueColors;

  /// <summary>
  /// Specifies the value color positions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Series.ValueColorPositions))]
  public ValueColorPositions? ValueColorPositions
  {
    get => GetProperty<ValueColorPositions>(ref _ValueColorPositions, GetBackstageElement()?.ValueColorPositions);
    set => UpdateField(ref _ValueColorPositions, value);
  }
  private ValueColorPositions? _ValueColorPositions;

  /// <summary>
  /// Specifies the data points.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXO16DCD.DataPoint))]
  public DataPoints? DataPoints
  {
    get => _DataPoints;
    set => UpdateField(ref _DataPoints, value);
  }
  private DataPoints? _DataPoints;

  /// <summary>
  /// Specifies the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.DataLabels))]
  public DataLabels? DataLabels
  {
    get => GetElement<DataLabels?, DXO16DCD.DataLabels>(ref _DataLabels, GetBackstageElement());
    set => UpdateField(ref _DataLabels, value);
  }
  private DataLabels? _DataLabels;

  /// <summary>
  /// Specifies the data id.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.DataId))]
  public UInt32? DataId
  {
    get => GetElement<UInt32?, DXO16DCD.DataId>(ref _DataId, GetBackstageElement());
    set => UpdateField(ref _DataId, value);
  }
  private UInt32? _DataId;

  /// <summary>
  /// Specifies the series layout properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.SeriesLayoutProperties))]
  public SeriesLayoutProperties? SeriesLayoutProperties
  {
    get => GetElement<SeriesLayoutProperties?, DXO16DCD.SeriesLayoutProperties>(ref _SeriesLayoutProperties, GetBackstageElement());
    set => UpdateField(ref _SeriesLayoutProperties, value);
  }
  private SeriesLayoutProperties? _SeriesLayoutProperties;

  /// <summary>
  /// Specifies the axis ids.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXO16DCD.AxisId))]
  public StringList? AxisIds
  {
    get => _AxisIds;
    set => UpdateField(ref _AxisIds, value);
  }
  private StringList? _AxisIds;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}