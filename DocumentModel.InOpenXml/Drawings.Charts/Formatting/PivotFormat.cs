namespace DocumentModel.Drawings.Charts;

/// <summary>
/// Defines the formatting properties for a pivot chart element.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabel</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Marker</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.PivotFormat))]
[DataContract]
[XmlRoot("PivotFormat", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PivotFormats))]
public partial class PivotFormat: ModelElement<DXDC.PivotFormat>
{
  /// <summary>
  /// Index of the pivot format in the collection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotFormat.Index))]
  public UInt32? Index
  {
    get => GetProperty<uint>(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  /// Shape properties applied to the pivot element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotFormat.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Marker properties for the data point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotFormat.Marker))]
  public Marker? Marker
  {
    get => GetProperty<Marker>(ref _Marker, GetBackstageObject()?.Marker);
    set => SetProperty(ref _Marker, value);
  }
  private Marker? _Marker;

  /// <summary>
  /// Data label associated with the pivot format.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotFormat.DataLabel))]
  public DataLabel? DataLabel
  {
    get => GetProperty<DataLabel>(ref _DataLabel, GetBackstageObject()?.DataLabel);
    set => SetProperty(ref _DataLabel, value);
  }
  private DataLabel? _DataLabel;

  /// <summary>
  /// Extensibility container for future feature extensions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PivotFormat.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
