namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents an exception to a category filter in a chart, including references, shape properties, explosion, inversion, 3D bubble option, marker, and data label.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartsStyle.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13DC.CategoryFilterException))]
[DataContract]
[XmlRoot("CategoryFilterException", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(CategoryFilterExceptions))]
public partial class CategoryFilterException: ModelElement<DXO13DC.CategoryFilterException>
{
  /// <summary>
  ///   Sequence of references associated with the category filter exception.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.SequenceOfReferences))]
  public string? SequenceOfReferences
  {
    get => GetProperty(ref _SequenceOfReferences, GetBackstageObject()?.SequenceOfReferences);
    set => SetProperty(ref _SequenceOfReferences, value);
  }
  private string? _SequenceOfReferences;

  /// <summary>
  ///   Shape properties for the exception.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.ShapeProperties))]
  [OpenXmlType(typeof(DXO13DC.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Explosion value indicating how far a slice is pulled from the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.Explosion))]
  public UInt32? Explosion
  {
    get => GetProperty<uint>(ref _Explosion, GetBackstageObject()?.Explosion);
    set => SetProperty(ref _Explosion, value);
  }
  private UInt32? _Explosion;

  /// <summary>
  ///   Indicates whether to invert colors if the value is negative.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.InvertIfNegativeBoolean))]
  public bool? InvertIfNegativeBoolean
  {
    get => GetProperty<bool>(ref _InvertIfNegativeBoolean, GetBackstageObject()?.InvertIfNegativeBoolean);
    set => SetProperty(ref _InvertIfNegativeBoolean, value);
  }
  private bool? _InvertIfNegativeBoolean;

  /// <summary>
  ///   Indicates whether bubbles are rendered in 3D.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.Bubble3D))]
  public bool? Bubble3D
  {
    get => GetProperty<bool>(ref _Bubble3D, GetBackstageObject()?.Bubble3D);
    set => SetProperty(ref _Bubble3D, value);
  }
  private bool? _Bubble3D;

  /// <summary>
  ///   Marker configuration for the exception.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.Marker))]
  public Marker? Marker
  {
    get => GetProperty<Marker>(ref _Marker, GetBackstageObject()?.Marker);
    set => SetProperty(ref _Marker, value);
  }
  private Marker? _Marker;

  /// <summary>
  ///   Data label configuration for the exception.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.DataLabel))]
  public DataLabel? DataLabel
  {
    get => GetProperty<DataLabel>(ref _DataLabel, GetBackstageObject()?.DataLabel);
    set => SetProperty(ref _DataLabel, value);
  }
  private DataLabel? _DataLabel;
}
