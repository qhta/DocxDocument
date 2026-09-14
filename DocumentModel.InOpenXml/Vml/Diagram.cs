namespace DocumentModel.Vml;

/// <summary>
///   VML Diagram.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.RelationTable</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXVO.Diagram))]
[DataContract]
[XmlRoot("Diagram", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Group))]
public partial class Diagram: ModelElement<DXVO.Diagram>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Diagram GroupStyle Options
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.Style))]
  public Int64? Style
  {
    get => GetProperty<Int64>(ref _Style, GetBackstageObject()?.Style);
    set => SetProperty(ref _Style, value);
  }
  private Int64? _Style;

  /// <summary>
  ///   Diagram Automatic Format
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.AutoFormat))]
  public bool? AutoFormat
  {
    get => GetProperty<bool>(ref _AutoFormat, GetBackstageObject()?.AutoFormat);
    set => SetProperty(ref _AutoFormat, value);
  }
  private bool? _AutoFormat;

  /// <summary>
  ///   Diagram Reverse Direction
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.Reverse))]
  public bool? Reverse
  {
    get => GetProperty<bool>(ref _Reverse, GetBackstageObject()?.Reverse);
    set => SetProperty(ref _Reverse, value);
  }
  private bool? _Reverse;

  /// <summary>
  ///   Diagram Automatic Layout
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.AutoLayout))]
  public bool? AutoLayout
  {
    get => GetProperty<bool>(ref _AutoLayout, GetBackstageObject()?.AutoLayout);
    set => SetProperty(ref _AutoLayout, value);
  }
  private bool? _AutoLayout;

  /// <summary>
  ///   Diagram Layout X Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.ScaleX))]
  public Int64? ScaleX
  {
    get => GetProperty<Int64>(ref _ScaleX, GetBackstageObject()?.ScaleX);
    set => SetProperty(ref _ScaleX, value);
  }
  private Int64? _ScaleX;

  /// <summary>
  ///   Diagram Layout Y Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.ScaleY))]
  public Int64? ScaleY
  {
    get => GetProperty<Int64>(ref _ScaleY, GetBackstageObject()?.ScaleY);
    set => SetProperty(ref _ScaleY, value);
  }
  private Int64? _ScaleY;

  /// <summary>
  ///   Diagram TextFormat Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.FontSize))]
  public Int64? FontSize
  {
    get => GetProperty<Int64>(ref _FontSize, GetBackstageObject()?.FontSize);
    set => SetProperty(ref _FontSize, value);
  }
  private Int64? _FontSize;

  /// <summary>
  ///   Diagram Layout Extents
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.ConstrainBounds))]
  public string? ConstrainBounds
  {
    get => GetProperty(ref _ConstrainBounds, GetBackstageObject()?.ConstrainBounds);
    set => SetProperty(ref _ConstrainBounds, value);
  }
  private string? _ConstrainBounds;

  /// <summary>
  ///   Diagram Base TextFormat Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.BaseTextScale))]
  public Int64? BaseTextScale
  {
    get => GetProperty<Int64>(ref _BaseTextScale, GetBackstageObject()?.BaseTextScale);
    set => SetProperty(ref _BaseTextScale, value);
  }
  private Int64? _BaseTextScale;

  /// <summary>
  ///   Diagram Relationship Table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Diagram.RelationTable))]
  public RelationTable? RelationTable
  {
    get => GetProperty<RelationTable>(ref _RelationTable, GetBackstageObject()?.RelationTable);
    set => SetProperty(ref _RelationTable, value);
  }
  private RelationTable? _RelationTable;
}
