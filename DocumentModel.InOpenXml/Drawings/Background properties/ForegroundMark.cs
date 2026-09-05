namespace DocumentModel.Drawings;

/// <summary>
/// Represents a foreground mark defined by two coordinate points, typically used to specify areas to retain during background removal processing.
/// </summary>
[OpenXmlType(typeof(DXO10D.ForegroundMark))]
[DataContract]
[XmlRoot("ForegroundMark", Namespace = "DocumentModel.Drawings")]
public partial class ForegroundMark: ModelElement<DXO10D.ForegroundMark>
{
  /// <summary>
  /// Gets or sets the X coordinate of the first point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ForegroundMark.FirstXCoordinate))]
  public Int32? FirstXCoordinate
  {
    get => GetValueProperty<int>(ref _FirstXCoordinate, GetBackstageElement()?.FirstXCoordinate);
    set => UpdateField(ref _FirstXCoordinate, value);
  }

  private Int32? _FirstXCoordinate;

  /// <summary>
  /// Gets or sets the Y coordinate of the first point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ForegroundMark.FirstYCoordinate))]
  public Int32? FirstYCoordinate
  {
    get => GetValueProperty<int>(ref _FirstYCoordinate, GetBackstageElement()?.FirstYCoordinate);
    set => UpdateField(ref _FirstYCoordinate, value);
  }

  private Int32? _FirstYCoordinate;

  /// <summary>
  /// Gets or sets the X coordinate of the second point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ForegroundMark.SecondXCoordinate))]
  public Int32? SecondXCoordinate
  {
    get => GetValueProperty<int>(ref _SecondXCoordinate, GetBackstageElement()?.SecondXCoordinate);
    set => UpdateField(ref _SecondXCoordinate, value);
  }

  private Int32? _SecondXCoordinate;

  /// <summary>
  /// Gets or sets the Y coordinate of the second point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ForegroundMark.SecondYCoordinate))]
  public Int32? SecondYCoordinate
  {
    get => GetValueProperty<int>(ref _SecondYCoordinate, GetBackstageElement()?.SecondYCoordinate);
    set => UpdateField(ref _SecondYCoordinate, value);
  }

  private Int32? _SecondYCoordinate;
}