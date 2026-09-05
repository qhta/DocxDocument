namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents an exception to a category filter in a chart, including references, shape properties, explosion, inversion, 3D bubble option, marker, and data label.
/// </summary>
[OpenXmlType(typeof(DXO13DC.CategoryFilterException))]
[DataContract]
[XmlRoot("CategoryFilterException", Namespace = "DocumentModel.Drawings.Charts")]
public partial class CategoryFilterException: ModelElement<DXO13DC.CategoryFilterException>
{
  /// <summary>
  ///   Sequence of references associated with the category filter exception.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.SequenceOfReferences))]
  public string? SequenceOfReferences
  {
    get => GetStringProperty(ref _SequenceOfReferences, GetBackstageElement()?.SequenceOfReferences);
    set => UpdateStringField(ref _SequenceOfReferences, value);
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
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value);
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Explosion value indicating how far a slice is pulled from the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.Explosion))]
  public UInt32? Explosion
  {
    get => GetValueProperty<uint>(ref _Explosion, GetBackstageElement()?.Explosion);
    set => UpdateField(ref _Explosion, value);
  }

  private UInt32? _Explosion;

  /// <summary>
  ///   Indicates whether to invert colors if the value is negative.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.InvertIfNegativeBoolean))]
  public bool? InvertIfNegativeBoolean
  {
    get => GetValueProperty<bool>(ref _InvertIfNegativeBoolean, GetBackstageElement()?.InvertIfNegativeBoolean);
    set => UpdateField(ref _InvertIfNegativeBoolean, value);
  }

  private bool? _InvertIfNegativeBoolean;

  /// <summary>
  ///   Indicates whether bubbles are rendered in 3D.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.Bubble3D))]
  public bool? Bubble3D
  {
    get => GetValueProperty<bool>(ref _Bubble3D, GetBackstageElement()?.Bubble3D);
    set => UpdateField(ref _Bubble3D, value);
  }

  private bool? _Bubble3D;

  /// <summary>
  ///   Marker configuration for the exception.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.Marker))]
  public Marker? Marker
  {
    get => GetProperty<Marker>(ref _Marker, GetBackstageElement()?.Marker);
    set => UpdateField(ref _Marker, value);
  }

  private Marker? _Marker;

  /// <summary>
  ///   Data label configuration for the exception.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.CategoryFilterException.DataLabel))]
  public DataLabel? DataLabel
  {
    get => GetProperty<DataLabel>(ref _DataLabel, GetBackstageElement()?.DataLabel);
    set => UpdateField(ref _DataLabel, value);
  }

  private DataLabel? _DataLabel;
}