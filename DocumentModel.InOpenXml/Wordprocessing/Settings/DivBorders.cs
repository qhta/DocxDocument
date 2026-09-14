namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a set of borders for an HTML div element in a Wordprocessing document.
/// This class provides properties for configuring the top, left, bottom, and right borders, enabling advanced formatting and appearance control for HTML div elements.
/// </summary>
[OpenXmlType(typeof(DXW.DivBorder))]
[DataContract]
[XmlRoot("DivBorders", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Div))]
public partial class DivBorders: ModelElement<DXW.DivBorder>
{
  /// <summary>
  /// Top border for the HTML div, specifying the style and appearance of the top edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DivBorder.TopBorder))]
  public Border? TopBorder
  {
    get => GetProperty<Border>(ref _TopBorder, GetBackstageObject()?.TopBorder);
    set => SetProperty(ref _TopBorder, value);
  }
  private Border? _TopBorder;

  /// <summary>
  /// Left border for the HTML div, specifying the style and appearance of the left edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DivBorder.LeftBorder))]
  public Border? LeftBorder
  {
    get => GetProperty<Border>(ref _LeftBorder, GetBackstageObject()?.LeftBorder);
    set => SetProperty(ref _LeftBorder, value);
  }
  private Border? _LeftBorder;

  /// <summary>
  /// Bottom border for the HTML div, specifying the style and appearance of the bottom edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DivBorder.BottomBorder))]
  public Border? BottomBorder
  {
    get => GetProperty<Border>(ref _BottomBorder, GetBackstageObject()?.BottomBorder);
    set => SetProperty(ref _BottomBorder, value);
  }
  private Border? _BottomBorder;

  /// <summary>
  /// Right border for the HTML div, specifying the style and appearance of the right edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DivBorder.RightBorder))]
  public Border? RightBorder
  {
    get => GetProperty<Border>(ref _RightBorder, GetBackstageObject()?.RightBorder);
    set => SetProperty(ref _RightBorder, value);
  }
  private Border? _RightBorder;
}