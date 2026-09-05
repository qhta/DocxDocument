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
public partial class Rectangle: ModelElement<DXD.Rectangle>
{
  /// <summary>
  ///   Left position of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rectangle.Left))]
  public string? Left
  {
    get => _Left ??= GetStringProperty(GetBackstageElement()?.Left);
    set => UpdateStringField(ref _Left, value, nameof(Left));
  }

  private string? _Left;

  /// <summary>
  ///   Top position of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rectangle.Top))]
  public string? Top
  {
    get => _Top ??= GetStringProperty(GetBackstageElement()?.Top);
    set => UpdateStringField(ref _Top, value, nameof(Top));
  }

  private string? _Top;

  /// <summary>
  ///   Right position of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rectangle.Right))]
  public string? Right
  {
    get => _Right ??= GetStringProperty(GetBackstageElement()?.Right);
    set => UpdateStringField(ref _Right, value, nameof(Right));
  }

  private string? _Right;

  /// <summary>
  ///   Bottom position of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Rectangle.Bottom))]
  public string? Bottom
  {
    get => _Bottom ??= GetStringProperty(GetBackstageElement()?.Bottom);
    set => UpdateStringField(ref _Bottom, value, nameof(Bottom));
  }

  private string? _Bottom;
}