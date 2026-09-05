namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the rectangle area to which a fill is applied in a Wordprocessing drawing element.
/// This class provides properties for specifying the left, top, right, and bottom boundaries of the fill area, allowing precise control over the fill's position and dimensions within the drawing.
/// </summary>
[OpenXmlType(typeof(DXD.FillToRectangle))]
[DataContract]
[XmlRoot("FillToRectangle", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class FillToRectangle: ModelElement<DXD.FillToRectangle>
{
  /// <summary>
  /// The left boundary of the fill rectangle, representing the distance from the left edge of the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FillToRectangle.Left))]
  public Int32? Left
  {
    get => GetValueProperty<int>(ref _Left, GetBackstageElement()?.Left);
    set => UpdateField(ref _Left, value);
  }

  private Int32? _Left;

  /// <summary>
  /// The top boundary of the fill rectangle, representing the distance from the top edge of the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FillToRectangle.Top))]
  public Int32? Top
  {
    get => GetValueProperty<int>(ref _Top, GetBackstageElement()?.Top);
    set => UpdateField(ref _Top, value);
  }

  private Int32? _Top;

  /// <summary>
  /// The right boundary of the fill rectangle, representing the distance from the right edge of the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FillToRectangle.Right))]
  public Int32? Right
  {
    get => GetValueProperty<int>(ref _Right, GetBackstageElement()?.Right);
    set => UpdateField(ref _Right, value);
  }

  private Int32? _Right;

  /// <summary>
  /// The bottom boundary of the fill rectangle, representing the distance from the bottom edge of the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FillToRectangle.Bottom))]
  public Int32? Bottom
  {
    get => GetValueProperty<int>(ref _Bottom, GetBackstageElement()?.Bottom);
    set => UpdateField(ref _Bottom, value);
  }

  private Int32? _Bottom;
}