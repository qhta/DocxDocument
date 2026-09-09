namespace DocumentModel.Drawings;
/// <summary>
///   Represents a rectangle defined by relative offsets for each side, used for specifying areas within a parent element.
/// </summary>
[OpenXmlType(typeof(DXD.RelativeRectangleType))]
[DataContract]
[XmlRoot("RelativeRectangleType", Namespace = "DocumentModel.Drawings")]
public partial class RelativeRectangleType : ModelElement<DXD.RelativeRectangleType>
{
  /// <summary>
  ///   Left offset of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RelativeRectangleType.Left))]
  public Int32? Left
  {
    get => GetProperty(ref _Left, GetBackstageElement()?.Left);
    set => SetProperty(ref _Left, value);
  }
  private Int32? _Left;

  /// <summary>
  ///   Top offset of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RelativeRectangleType.Top))]
  public Int32? Top
  {
    get => GetProperty(ref _Top, GetBackstageElement()?.Top);
    set => SetProperty(ref _Top, value);
  }
  private Int32? _Top;

  /// <summary>
  ///   Right offset of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RelativeRectangleType.Right))]
  public Int32? Right
  {
    get => GetProperty(ref _Right, GetBackstageElement()?.Right);
    set => SetProperty(ref _Right, value);
  }
  private Int32? _Right;

  /// <summary>
  ///   Bottom offset of the rectangle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RelativeRectangleType.Bottom))]
  public Int32? Bottom
  {
    get => GetProperty(ref _Bottom, GetBackstageElement()?.Bottom);
    set => SetProperty(ref _Bottom, value);
  }
  private Int32? _Bottom;
}