namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the position properties for a table in a Wordprocessing document.
/// This class provides properties for specifying distances from text, anchor settings, and alignment, enabling precise control over table placement and layout within the document.
/// </summary>
[OpenXmlType(typeof(DXW.TablePositionProperties))]
[DataContract]
[XmlRoot("TablePositionProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class TablePositionProperties: ModelElement<DXW.TablePositionProperties>
{
  /// <summary>
  /// Distance from the left edge of the table to the surrounding text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.LeftFromText))]
  public Int16? LeftFromText
  {
    get => GetValueProperty<Int16>(ref _LeftFromText, GetBackstageElement()?.LeftFromText);
    set => UpdateField(ref _LeftFromText, value);
  }

  private Int16? _LeftFromText;

  /// <summary>
  /// Distance from the right edge of the table to the surrounding text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.RightFromText))]
  public Int16? RightFromText
  {
    get => GetValueProperty<Int16>(ref _RightFromText, GetBackstageElement()?.RightFromText);
    set => UpdateField(ref _RightFromText, value);
  }

  private Int16? _RightFromText;

  /// <summary>
  /// Distance from the top edge of the table to the surrounding text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TopFromText))]
  public Int16? TopFromText
  {
    get => GetValueProperty<Int16>(ref _TopFromText, GetBackstageElement()?.TopFromText);
    set => UpdateField(ref _TopFromText, value);
  }

  private Int16? _TopFromText;

  /// <summary>
  /// Distance from the bottom edge of the table to the surrounding text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.BottomFromText))]
  public Int16? BottomFromText
  {
    get => GetValueProperty<Int16>(ref _BottomFromText, GetBackstageElement()?.BottomFromText);
    set => UpdateField(ref _BottomFromText, value);
  }

  private Int16? _BottomFromText;

  /// <summary>
  /// Table vertical anchor, specifying the reference point for vertical positioning.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.VerticalAnchor))]
  public VerticalAnchor? VerticalAnchor
  {
    get => GetValueProperty<VerticalAnchor>(ref _VerticalAnchor, GetBackstageElement()?.VerticalAnchor);
    set => UpdateField(ref _VerticalAnchor, value);
  }

  private VerticalAnchor? _VerticalAnchor;

  /// <summary>
  /// Table horizontal anchor, specifying the reference point for horizontal positioning.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.HorizontalAnchor))]
  public HorizontalAnchor? HorizontalAnchor
  {
    get => GetValueProperty<HorizontalAnchor>(ref _HorizontalAnchor, GetBackstageElement()?.HorizontalAnchor);
    set => UpdateField(ref _HorizontalAnchor, value);
  }

  private HorizontalAnchor? _HorizontalAnchor;

  /// <summary>
  /// Relative horizontal alignment from anchor, specifying how the table is aligned horizontally relative to its anchor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TablePositionXAlignment))]
  public HorizontalAlignment? TablePositionXAlignment
  {
    get => GetValueProperty<HorizontalAlignment>(ref _TablePositionXAlignment, GetBackstageElement()?.TablePositionXAlignment);
    set => UpdateField(ref _TablePositionXAlignment, value);
  }

  private HorizontalAlignment? _TablePositionXAlignment;

  /// <summary>
  /// Absolute horizontal distance from anchor, specifying the offset from the anchor point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TablePositionX))]
  public Int32? TablePositionX
  {
    get => GetValueProperty<int>(ref _TablePositionX, GetBackstageElement()?.TablePositionX);
    set => UpdateField(ref _TablePositionX, value);
  }

  private Int32? _TablePositionX;

  /// <summary>
  /// Relative vertical alignment from anchor, specifying how the table is aligned vertically relative to its anchor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TablePositionYAlignment))]
  public VerticalAlignment? TablePositionYAlignment
  {
    get => GetValueProperty<VerticalAlignment>(ref _TablePositionYAlignment, GetBackstageElement()?.TablePositionYAlignment);
    set => UpdateField(ref _TablePositionYAlignment, value);
  }

  private VerticalAlignment? _TablePositionYAlignment;

  /// <summary>
  /// Absolute vertical distance from anchor, specifying the offset from the anchor point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TablePositionY))]
  public Int32? TablePositionY
  {
    get => GetValueProperty<int>(ref _TablePositionY, GetBackstageElement()?.TablePositionY);
    set => UpdateField(ref _TablePositionY, value);
  }

  private Int32? _TablePositionY;
}