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
    get => _Extension ??= (ExtensionHandlingBehavior?)GetProperty<ExtensionHandlingBehavior?>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Diagram Style Options
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.Style))]
  public Int64? Style
  {
    get => _Style ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value, nameof(Style));
  }

  private Int64? _Style;

  /// <summary>
  ///   Diagram Automatic Format
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.AutoFormat))]
  public bool? AutoFormat
  {
    get => _AutoFormat ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AutoFormat);
    set => UpdateField(ref _AutoFormat, value, nameof(AutoFormat));
  }

  private bool? _AutoFormat;

  /// <summary>
  ///   Diagram Reverse Direction
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.Reverse))]
  public bool? Reverse
  {
    get => _Reverse ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Reverse);
    set => UpdateField(ref _Reverse, value, nameof(Reverse));
  }

  private bool? _Reverse;

  /// <summary>
  ///   Diagram Automatic Layout
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.AutoLayout))]
  public bool? AutoLayout
  {
    get => _AutoLayout ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AutoLayout);
    set => UpdateField(ref _AutoLayout, value, nameof(AutoLayout));
  }

  private bool? _AutoLayout;

  /// <summary>
  ///   Diagram Layout X Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.ScaleX))]
  public Int64? ScaleX
  {
    get => _ScaleX ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.ScaleX);
    set => UpdateField(ref _ScaleX, value, nameof(ScaleX));
  }

  private Int64? _ScaleX;

  /// <summary>
  ///   Diagram Layout Y Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.ScaleY))]
  public Int64? ScaleY
  {
    get => _ScaleY ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.ScaleY);
    set => UpdateField(ref _ScaleY, value, nameof(ScaleY));
  }

  private Int64? _ScaleY;

  /// <summary>
  ///   Diagram TextFormat Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.FontSize))]
  public Int64? FontSize
  {
    get => _FontSize ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.FontSize);
    set => UpdateField(ref _FontSize, value, nameof(FontSize));
  }

  private Int64? _FontSize;

  /// <summary>
  ///   Diagram Layout Extents
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.ConstrainBounds))]
  public string? ConstrainBounds
  {
    get => _ConstrainBounds ??= (string?)GetProperty<string?>(GetBackstageElement()?.ConstrainBounds);
    set => UpdateField(ref _ConstrainBounds, value, nameof(ConstrainBounds));
  }

  private string? _ConstrainBounds;

  /// <summary>
  ///   Diagram Base TextFormat Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.BaseTextScale))]
  public Int64? BaseTextScale
  {
    get => _BaseTextScale ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.BaseTextScale);
    set => UpdateField(ref _BaseTextScale, value, nameof(BaseTextScale));
  }

  private Int64? _BaseTextScale;

  /// <summary>
  ///   Diagram Relationship Table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.RelationTable))]
  public RelationTable? RelationTable
  {
    get => _RelationTable ??= (RelationTable?)GetProperty<RelationTable?>(GetBackstageElement()?.RelationTable);
    set => UpdateField(ref _RelationTable, value, nameof(RelationTable));
  }

  private RelationTable? _RelationTable;
}