namespace DocumentModel.Drawings;

/// <summary>
///   This element specifies the rectangular bounding box for text within a custom geometry.
///   The default for this rectangle is the bounding box for the shape.
///   This can be modified using this elements four attributes to inset or extend the text bounding box.
/// </summary>
/// <remarks>
/// Text specified to reside within this shape text rectangle can flow outside this bounding box.
/// Depending on the autofit options within the txBody element the text might not entirely reside within this shape text rectangle. 
/// </remarks>
[OpenXmlType(typeof(DXD.Rectangle))]
[DataContract]
[XmlRoot("Rectangle", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(CustomGeometry))]
public partial class Rectangle: ModelElement<DXD.Rectangle>
{
  /// <summary>
  ///   Left position of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rectangle.Left))]
  public string? Left
  {
    get => GetProperty(ref _Left, GetBackstageObject()?.Left);
    set => SetProperty(ref _Left, value);
  }
  private string? _Left;

  /// <summary>
  ///   Top position of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rectangle.Top))]
  public string? Top
  {
    get => GetProperty(ref _Top, GetBackstageObject()?.Top);
    set => SetProperty(ref _Top, value);
  }
  private string? _Top;

  /// <summary>
  ///   Right position of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rectangle.Right))]
  public string? Right
  {
    get => GetProperty(ref _Right, GetBackstageObject()?.Right);
    set => SetProperty(ref _Right, value);
  }
  private string? _Right;

  /// <summary>
  ///   Bottom position of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rectangle.Bottom))]
  public string? Bottom
  {
    get => GetProperty(ref _Bottom, GetBackstageObject()?.Bottom);
    set => SetProperty(ref _Bottom, value);
  }
  private string? _Bottom;
}