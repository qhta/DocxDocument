namespace DocumentModel.Vml;

/// <summary>
///   VML Diagram.
/// </summary>
[OpenXmlType(typeof(DXVO.Diagram))]
[DataContract]
[XmlRoot("Diagram", Namespace = "DocumentModel.Vml")]
public partial class Diagram: ModelElement<DXVO.Diagram>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Diagram GroupStyle Options
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.Style))]
  public Int64? Style
  {
    get => GetValueProperty<Int64>(ref _Style, GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value);
  }

  private Int64? _Style;

  /// <summary>
  ///   Diagram Automatic Format
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.AutoFormat))]
  public bool? AutoFormat
  {
    get => GetValueProperty<bool>(ref _AutoFormat, GetBackstageElement()?.AutoFormat);
    set => UpdateField(ref _AutoFormat, value);
  }

  private bool? _AutoFormat;

  /// <summary>
  ///   Diagram Reverse Direction
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.Reverse))]
  public bool? Reverse
  {
    get => GetValueProperty<bool>(ref _Reverse, GetBackstageElement()?.Reverse);
    set => UpdateField(ref _Reverse, value);
  }

  private bool? _Reverse;

  /// <summary>
  ///   Diagram Automatic Layout
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.AutoLayout))]
  public bool? AutoLayout
  {
    get => GetValueProperty<bool>(ref _AutoLayout, GetBackstageElement()?.AutoLayout);
    set => UpdateField(ref _AutoLayout, value);
  }

  private bool? _AutoLayout;

  /// <summary>
  ///   Diagram Layout X Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.ScaleX))]
  public Int64? ScaleX
  {
    get => GetValueProperty<Int64>(ref _ScaleX, GetBackstageElement()?.ScaleX);
    set => UpdateField(ref _ScaleX, value);
  }

  private Int64? _ScaleX;

  /// <summary>
  ///   Diagram Layout Y Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.ScaleY))]
  public Int64? ScaleY
  {
    get => GetValueProperty<Int64>(ref _ScaleY, GetBackstageElement()?.ScaleY);
    set => UpdateField(ref _ScaleY, value);
  }

  private Int64? _ScaleY;

  /// <summary>
  ///   Diagram TextFormat Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.FontSize))]
  public Int64? FontSize
  {
    get => GetValueProperty<Int64>(ref _FontSize, GetBackstageElement()?.FontSize);
    set => UpdateField(ref _FontSize, value);
  }

  private Int64? _FontSize;

  /// <summary>
  ///   Diagram Layout Extents
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.ConstrainBounds))]
  public string? ConstrainBounds
  {
    get => GetStringProperty(ref _ConstrainBounds, GetBackstageElement()?.ConstrainBounds);
    set => UpdateStringField(ref _ConstrainBounds, value);
  }

  private string? _ConstrainBounds;

  /// <summary>
  ///   Diagram Base TextFormat Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.BaseTextScale))]
  public Int64? BaseTextScale
  {
    get => GetValueProperty<Int64>(ref _BaseTextScale, GetBackstageElement()?.BaseTextScale);
    set => UpdateField(ref _BaseTextScale, value);
  }

  private Int64? _BaseTextScale;

  /// <summary>
  ///   Diagram Relationship Table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.RelationTable))]
  public RelationTable? RelationTable
  {
    get => GetProperty<RelationTable>(ref _RelationTable, GetBackstageElement()?.RelationTable);
    set => UpdateField(ref _RelationTable, value);
  }

  private RelationTable? _RelationTable;
}