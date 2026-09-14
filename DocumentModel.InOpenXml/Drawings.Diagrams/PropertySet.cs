namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Property Set.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.PresentationLayoutVariables</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.Style</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.PropertySet))]
[DataContract]
[XmlRoot("PropertySet", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(Point))]
public partial class PropertySet: ModelElement<DXDD.PropertySet>
{
  /// <summary>
  ///   Presentation Element Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationElementId))]
  public string? PresentationElementId
  {
    get => GetProperty(ref _PresentationElementId, GetBackstageObject()?.PresentationElementId);
    set => SetProperty(ref _PresentationElementId, value);
  }
  private string? _PresentationElementId;

  /// <summary>
  ///   Presentation Typeface
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationName))]
  public string? PresentationName
  {
    get => GetProperty(ref _PresentationName, GetBackstageObject()?.PresentationName);
    set => SetProperty(ref _PresentationName, value);
  }
  private string? _PresentationName;

  /// <summary>
  ///   Presentation GroupStyle Label
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationStyleLabel))]
  public string? PresentationStyleLabel
  {
    get => GetProperty(ref _PresentationStyleLabel, GetBackstageObject()?.PresentationStyleLabel);
    set => SetProperty(ref _PresentationStyleLabel, value);
  }
  private string? _PresentationStyleLabel;

  /// <summary>
  ///   Presentation GroupStyle Index
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationStyleIndex))]
  public Int32? PresentationStyleIndex
  {
    get => GetProperty<int>(ref _PresentationStyleIndex, GetBackstageObject()?.PresentationStyleIndex);
    set => SetProperty(ref _PresentationStyleIndex, value);
  }
  private Int32? _PresentationStyleIndex;

  /// <summary>
  ///   Presentation GroupStyle Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationStyleCount))]
  public Int32? PresentationStyleCount
  {
    get => GetProperty<int>(ref _PresentationStyleCount, GetBackstageObject()?.PresentationStyleCount);
    set => SetProperty(ref _PresentationStyleCount, value);
  }
  private Int32? _PresentationStyleCount;

  /// <summary>
  ///   Current Diagram Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.LayoutTypeId))]
  public string? LayoutTypeId
  {
    get => GetProperty(ref _LayoutTypeId, GetBackstageObject()?.LayoutTypeId);
    set => SetProperty(ref _LayoutTypeId, value);
  }
  private string? _LayoutTypeId;

  /// <summary>
  ///   Current Diagram Category
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.LayoutCategoryId))]
  public string? LayoutCategoryId
  {
    get => GetProperty(ref _LayoutCategoryId, GetBackstageObject()?.LayoutCategoryId);
    set => SetProperty(ref _LayoutCategoryId, value);
  }
  private string? _LayoutCategoryId;

  /// <summary>
  ///   Current GroupStyle Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.QuickStyleTypeId))]
  public string? QuickStyleTypeId
  {
    get => GetProperty(ref _QuickStyleTypeId, GetBackstageObject()?.QuickStyleTypeId);
    set => SetProperty(ref _QuickStyleTypeId, value);
  }
  private string? _QuickStyleTypeId;

  /// <summary>
  ///   Current GroupStyle Category
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.QuickStyleCategoryId))]
  public string? QuickStyleCategoryId
  {
    get => GetProperty(ref _QuickStyleCategoryId, GetBackstageObject()?.QuickStyleCategoryId);
    set => SetProperty(ref _QuickStyleCategoryId, value);
  }
  private string? _QuickStyleCategoryId;

  /// <summary>
  ///   Color Transform Type Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.ColorType))]
  public string? ColorType
  {
    get => GetProperty(ref _ColorType, GetBackstageObject()?.ColorType);
    set => SetProperty(ref _ColorType, value);
  }
  private string? _ColorType;

  /// <summary>
  ///   Color Transform Category
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.ColorCategoryId))]
  public string? ColorCategoryId
  {
    get => GetProperty(ref _ColorCategoryId, GetBackstageObject()?.ColorCategoryId);
    set => SetProperty(ref _ColorCategoryId, value);
  }
  private string? _ColorCategoryId;

  /// <summary>
  ///   Coherent 3D Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.Coherent3D))]
  public bool? Coherent3D
  {
    get => GetProperty<bool>(ref _Coherent3D, GetBackstageObject()?.Coherent3D);
    set => SetProperty(ref _Coherent3D, value);
  }
  private bool? _Coherent3D;

  /// <summary>
  ///   Placeholder Text
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PlaceholderText))]
  public string? PlaceholderText
  {
    get => GetProperty(ref _PlaceholderText, GetBackstageObject()?.PlaceholderText);
    set => SetProperty(ref _PlaceholderText, value);
  }
  private string? _PlaceholderText;

  /// <summary>
  ///   Placeholder
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.Placeholder))]
  public bool? Placeholder
  {
    get => GetProperty<bool>(ref _Placeholder, GetBackstageObject()?.Placeholder);
    set => SetProperty(ref _Placeholder, value);
  }
  private bool? _Placeholder;

  /// <summary>
  ///   Custom Rotation
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.Rotation))]
  public Int32? Rotation
  {
    get => GetProperty<int>(ref _Rotation, GetBackstageObject()?.Rotation);
    set => SetProperty(ref _Rotation, value);
  }
  private Int32? _Rotation;

  /// <summary>
  ///   Custom Vertical Flip
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.VerticalFlip))]
  public bool? VerticalFlip
  {
    get => GetProperty<bool>(ref _VerticalFlip, GetBackstageObject()?.VerticalFlip);
    set => SetProperty(ref _VerticalFlip, value);
  }
  private bool? _VerticalFlip;

  /// <summary>
  ///   Custom Horizontal Flip
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.HorizontalFlip))]
  public bool? HorizontalFlip
  {
    get => GetProperty<bool>(ref _HorizontalFlip, GetBackstageObject()?.HorizontalFlip);
    set => SetProperty(ref _HorizontalFlip, value);
  }
  private bool? _HorizontalFlip;

  /// <summary>
  ///   Fixed Width Override
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.FixedWidthOverride))]
  public Int32? FixedWidthOverride
  {
    get => GetProperty<int>(ref _FixedWidthOverride, GetBackstageObject()?.FixedWidthOverride);
    set => SetProperty(ref _FixedWidthOverride, value);
  }
  private Int32? _FixedWidthOverride;

  /// <summary>
  ///   Fixed Height Override
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.FixedHeightOverride))]
  public Int32? FixedHeightOverride
  {
    get => GetProperty<int>(ref _FixedHeightOverride, GetBackstageObject()?.FixedHeightOverride);
    set => SetProperty(ref _FixedHeightOverride, value);
  }
  private Int32? _FixedHeightOverride;

  /// <summary>
  ///   Width Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.WidthScale))]
  public Int32? WidthScale
  {
    get => GetProperty<int>(ref _WidthScale, GetBackstageObject()?.WidthScale);
    set => SetProperty(ref _WidthScale, value);
  }
  private Int32? _WidthScale;

  /// <summary>
  ///   Height Scale
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Style))]
  public Int32? HightScale
  {
    get => GetElement<Int32?, DXDD.Style>(ref _HightScale, GetBackstageObject());
    set => SetProperty(ref _HightScale, value);
  }
  private Int32? _HightScale;

  /// <summary>
  ///   Text Changed
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.TextChanged))]
  public bool? TextChanged
  {
    get => GetProperty<bool>(ref _TextChanged, GetBackstageObject()?.TextChanged);
    set => SetProperty(ref _TextChanged, value);
  }
  private bool? _TextChanged;

  /// <summary>
  ///   Custom Factor Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.FactorWidth))]
  public Int32? FactorWidth
  {
    get => GetProperty<int>(ref _FactorWidth, GetBackstageObject()?.FactorWidth);
    set => SetProperty(ref _FactorWidth, value);
  }
  private Int32? _FactorWidth;

  /// <summary>
  ///   Custom Factor Height
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.FactorHeight))]
  public Int32? FactorHeight
  {
    get => GetProperty<int>(ref _FactorHeight, GetBackstageObject()?.FactorHeight);
    set => SetProperty(ref _FactorHeight, value);
  }
  private Int32? _FactorHeight;

  /// <summary>
  ///   Neighbor Offset Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.NeighborOffsetWidth))]
  public Int32? NeighborOffsetWidth
  {
    get => GetProperty<int>(ref _NeighborOffsetWidth, GetBackstageObject()?.NeighborOffsetWidth);
    set => SetProperty(ref _NeighborOffsetWidth, value);
  }
  private Int32? _NeighborOffsetWidth;

  /// <summary>
  ///   Neighbor Offset Height
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.NeighborOffsetHeight))]
  public Int32? NeighborOffsetHeight
  {
    get => GetProperty<int>(ref _NeighborOffsetHeight, GetBackstageObject()?.NeighborOffsetHeight);
    set => SetProperty(ref _NeighborOffsetHeight, value);
  }
  private Int32? _NeighborOffsetHeight;

  /// <summary>
  ///   Radius Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.RadiusScale))]
  public Int32? RadiusScale
  {
    get => GetProperty<int>(ref _RadiusScale, GetBackstageObject()?.RadiusScale);
    set => SetProperty(ref _RadiusScale, value);
  }
  private Int32? _RadiusScale;

  /// <summary>
  ///   Include Angle Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.IncludeAngleScale))]
  public Int32? IncludeAngleScale
  {
    get => GetProperty<int>(ref _IncludeAngleScale, GetBackstageObject()?.IncludeAngleScale);
    set => SetProperty(ref _IncludeAngleScale, value);
  }
  private Int32? _IncludeAngleScale;

  /// <summary>
  ///   Presentation Layout Variables.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationLayoutVariables))]
  public PresentationLayoutVariables? PresentationLayoutVariables
  {
    get => GetProperty<PresentationLayoutVariables>(ref _PresentationLayoutVariables, GetBackstageObject()?.PresentationLayoutVariables);
    set => SetProperty(ref _PresentationLayoutVariables, value);
  }
  private PresentationLayoutVariables? _PresentationLayoutVariables;

  /// <summary>
  ///   Shape GroupStyle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.Style))]
  public Style? Style
  {
    get => GetProperty<Style>(ref _Style, GetBackstageObject()?.Style);
    set => SetProperty(ref _Style, value);
  }
  private Style? _Style;
}
