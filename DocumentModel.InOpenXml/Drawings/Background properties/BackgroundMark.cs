namespace DocumentModel.Drawings;

/// <summary>
/// Represents a background mark defined by two coordinate points, typically used to specify a rectangular region or line in the background.
/// </summary>
[OpenXmlType(typeof(DXO10D.BackgroundMark))]
[DataContract]
[XmlRoot("BackgroundMark", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BackgroundRemoval))]
public partial class BackgroundMark: ModelElement<DXO10D.BackgroundMark>
{
  /// <summary>
  /// Gets or sets the X coordinate of the first point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BackgroundMark.FirstXCoordinate))]
  public Int32? FirstXCoordinate
  {
    get => GetProperty<int>(ref _FirstXCoordinate, GetBackstageObject()?.FirstXCoordinate);
    set => SetProperty(ref _FirstXCoordinate, value);
  }
  private Int32? _FirstXCoordinate;

  /// <summary>
  /// Gets or sets the Y coordinate of the first point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BackgroundMark.FirstYCoordinate))]
  public Int32? FirstYCoordinate
  {
    get => GetProperty<int>(ref _FirstYCoordinate, GetBackstageObject()?.FirstYCoordinate);
    set => SetProperty(ref _FirstYCoordinate, value);
  }
  private Int32? _FirstYCoordinate;

  /// <summary>
  /// Gets or sets the X coordinate of the second point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BackgroundMark.SecondXCoordinate))]
  public Int32? SecondXCoordinate
  {
    get => GetProperty<int>(ref _SecondXCoordinate, GetBackstageObject()?.SecondXCoordinate);
    set => SetProperty(ref _SecondXCoordinate, value);
  }
  private Int32? _SecondXCoordinate;

  /// <summary>
  /// Gets or sets the Y coordinate of the second point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.BackgroundMark.SecondYCoordinate))]
  public Int32? SecondYCoordinate
  {
    get => GetProperty<int>(ref _SecondYCoordinate, GetBackstageObject()?.SecondYCoordinate);
    set => SetProperty(ref _SecondYCoordinate, value);
  }
  private Int32? _SecondYCoordinate;
}