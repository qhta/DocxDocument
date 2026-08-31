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
    get => _LeftFromText ??= (Int16?)GetProperty<Int16?>(GetBackstageElement()?.LeftFromText);
    set => UpdateField(ref _LeftFromText, value, nameof(LeftFromText));
  }

  private Int16? _LeftFromText;

  /// <summary>
  /// Distance from the right edge of the table to the surrounding text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.RightFromText))]
  public Int16? RightFromText
  {
    get => _RightFromText ??= (Int16?)GetProperty<Int16?>(GetBackstageElement()?.RightFromText);
    set => UpdateField(ref _RightFromText, value, nameof(RightFromText));
  }

  private Int16? _RightFromText;

  /// <summary>
  /// Distance from the top edge of the table to the surrounding text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TopFromText))]
  public Int16? TopFromText
  {
    get => _TopFromText ??= (Int16?)GetProperty<Int16?>(GetBackstageElement()?.TopFromText);
    set => UpdateField(ref _TopFromText, value, nameof(TopFromText));
  }

  private Int16? _TopFromText;

  /// <summary>
  /// Distance from the bottom edge of the table to the surrounding text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.BottomFromText))]
  public Int16? BottomFromText
  {
    get => _BottomFromText ??= (Int16?)GetProperty<Int16?>(GetBackstageElement()?.BottomFromText);
    set => UpdateField(ref _BottomFromText, value, nameof(BottomFromText));
  }

  private Int16? _BottomFromText;

  /// <summary>
  /// Table vertical anchor, specifying the reference point for vertical positioning.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.VerticalAnchor))]
  public VerticalAnchor? VerticalAnchor
  {
    get => _VerticalAnchor ??= (VerticalAnchor?)GetProperty<VerticalAnchor?>(GetBackstageElement()?.VerticalAnchor);
    set => UpdateField(ref _VerticalAnchor, value, nameof(VerticalAnchor));
  }

  private VerticalAnchor? _VerticalAnchor;

  /// <summary>
  /// Table horizontal anchor, specifying the reference point for horizontal positioning.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.HorizontalAnchor))]
  public HorizontalAnchor? HorizontalAnchor
  {
    get => _HorizontalAnchor ??= (HorizontalAnchor?)GetProperty<HorizontalAnchor?>(GetBackstageElement()?.HorizontalAnchor);
    set => UpdateField(ref _HorizontalAnchor, value, nameof(HorizontalAnchor));
  }

  private HorizontalAnchor? _HorizontalAnchor;

  /// <summary>
  /// Relative horizontal alignment from anchor, specifying how the table is aligned horizontally relative to its anchor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TablePositionXAlignment))]
  public HorizontalAlignment? TablePositionXAlignment
  {
    get => _TablePositionXAlignment ??=
      (HorizontalAlignment?)GetProperty<HorizontalAlignment?>(GetBackstageElement()?.TablePositionXAlignment);
    set => UpdateField(ref _TablePositionXAlignment, value, nameof(TablePositionXAlignment));
  }

  private HorizontalAlignment? _TablePositionXAlignment;

  /// <summary>
  /// Absolute horizontal distance from anchor, specifying the offset from the anchor point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TablePositionX))]
  public Int32? TablePositionX
  {
    get => _TablePositionX ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.TablePositionX);
    set => UpdateField(ref _TablePositionX, value, nameof(TablePositionX));
  }

  private Int32? _TablePositionX;

  /// <summary>
  /// Relative vertical alignment from anchor, specifying how the table is aligned vertically relative to its anchor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TablePositionYAlignment))]
  public VerticalAlignment? TablePositionYAlignment
  {
    get => _TablePositionYAlignment ??= (VerticalAlignment?)GetProperty<VerticalAlignment?>(GetBackstageElement()?.TablePositionYAlignment);
    set => UpdateField(ref _TablePositionYAlignment, value, nameof(TablePositionYAlignment));
  }

  private VerticalAlignment? _TablePositionYAlignment;

  /// <summary>
  /// Absolute vertical distance from anchor, specifying the offset from the anchor point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TablePositionProperties.TablePositionY))]
  public Int32? TablePositionY
  {
    get => _TablePositionY ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.TablePositionY);
    set => UpdateField(ref _TablePositionY, value, nameof(TablePositionY));
  }

  private Int32? _TablePositionY;
}