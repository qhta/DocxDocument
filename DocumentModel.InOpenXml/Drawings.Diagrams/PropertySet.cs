namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Property Set.
/// </summary>
[OpenXmlType(typeof(DXDD.PropertySet))]
[DataContract]
[XmlRoot("PropertySet", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class PropertySet: ModelElement<DXDD.PropertySet>
{
  /// <summary>
  ///   Presentation Element Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationElementId))]
  public string? PresentationElementId
  {
    get => GetStringProperty(ref _PresentationElementId, GetBackstageElement()?.PresentationElementId);
    set => UpdateStringField(ref _PresentationElementId, value);
  }

  private string? _PresentationElementId;

  /// <summary>
  ///   Presentation Typeface
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationName))]
  public string? PresentationName
  {
    get => GetStringProperty(ref _PresentationName, GetBackstageElement()?.PresentationName);
    set => UpdateStringField(ref _PresentationName, value);
  }

  private string? _PresentationName;

  /// <summary>
  ///   Presentation GroupStyle Label
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationStyleLabel))]
  public string? PresentationStyleLabel
  {
    get => GetStringProperty(ref _PresentationStyleLabel, GetBackstageElement()?.PresentationStyleLabel);
    set => UpdateStringField(ref _PresentationStyleLabel, value);
  }

  private string? _PresentationStyleLabel;

  /// <summary>
  ///   Presentation GroupStyle Index
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationStyleIndex))]
  public Int32? PresentationStyleIndex
  {
    get => GetValueProperty<int>(ref _PresentationStyleIndex, GetBackstageElement()?.PresentationStyleIndex);
    set => UpdateField(ref _PresentationStyleIndex, value);
  }

  private Int32? _PresentationStyleIndex;

  /// <summary>
  ///   Presentation GroupStyle Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationStyleCount))]
  public Int32? PresentationStyleCount
  {
    get => GetValueProperty<int>(ref _PresentationStyleCount, GetBackstageElement()?.PresentationStyleCount);
    set => UpdateField(ref _PresentationStyleCount, value);
  }

  private Int32? _PresentationStyleCount;

  /// <summary>
  ///   Current Diagram Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.LayoutTypeId))]
  public string? LayoutTypeId
  {
    get => GetStringProperty(ref _LayoutTypeId, GetBackstageElement()?.LayoutTypeId);
    set => UpdateStringField(ref _LayoutTypeId, value);
  }

  private string? _LayoutTypeId;

  /// <summary>
  ///   Current Diagram Category
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.LayoutCategoryId))]
  public string? LayoutCategoryId
  {
    get => GetStringProperty(ref _LayoutCategoryId, GetBackstageElement()?.LayoutCategoryId);
    set => UpdateStringField(ref _LayoutCategoryId, value);
  }

  private string? _LayoutCategoryId;

  /// <summary>
  ///   Current GroupStyle Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.QuickStyleTypeId))]
  public string? QuickStyleTypeId
  {
    get => GetStringProperty(ref _QuickStyleTypeId, GetBackstageElement()?.QuickStyleTypeId);
    set => UpdateStringField(ref _QuickStyleTypeId, value);
  }

  private string? _QuickStyleTypeId;

  /// <summary>
  ///   Current GroupStyle Category
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.QuickStyleCategoryId))]
  public string? QuickStyleCategoryId
  {
    get => GetStringProperty(ref _QuickStyleCategoryId, GetBackstageElement()?.QuickStyleCategoryId);
    set => UpdateStringField(ref _QuickStyleCategoryId, value);
  }

  private string? _QuickStyleCategoryId;

  /// <summary>
  ///   Color Transform Type Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.ColorType))]
  public string? ColorType
  {
    get => GetStringProperty(ref _ColorType, GetBackstageElement()?.ColorType);
    set => UpdateStringField(ref _ColorType, value);
  }

  private string? _ColorType;

  /// <summary>
  ///   Color Transform Category
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.ColorCategoryId))]
  public string? ColorCategoryId
  {
    get => GetStringProperty(ref _ColorCategoryId, GetBackstageElement()?.ColorCategoryId);
    set => UpdateStringField(ref _ColorCategoryId, value);
  }

  private string? _ColorCategoryId;

  /// <summary>
  ///   Coherent 3D Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.Coherent3D))]
  public bool? Coherent3D
  {
    get => GetValueProperty<bool>(ref _Coherent3D, GetBackstageElement()?.Coherent3D);
    set => UpdateField(ref _Coherent3D, value);
  }

  private bool? _Coherent3D;

  /// <summary>
  ///   Placeholder Text
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PlaceholderText))]
  public string? PlaceholderText
  {
    get => GetStringProperty(ref _PlaceholderText, GetBackstageElement()?.PlaceholderText);
    set => UpdateStringField(ref _PlaceholderText, value);
  }

  private string? _PlaceholderText;

  /// <summary>
  ///   Placeholder
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.Placeholder))]
  public bool? Placeholder
  {
    get => GetValueProperty<bool>(ref _Placeholder, GetBackstageElement()?.Placeholder);
    set => UpdateField(ref _Placeholder, value);
  }

  private bool? _Placeholder;

  /// <summary>
  ///   Custom Rotation
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.Rotation))]
  public Int32? Rotation
  {
    get => GetValueProperty<int>(ref _Rotation, GetBackstageElement()?.Rotation);
    set => UpdateField(ref _Rotation, value);
  }

  private Int32? _Rotation;

  /// <summary>
  ///   Custom Vertical Flip
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.VerticalFlip))]
  public bool? VerticalFlip
  {
    get => GetValueProperty<bool>(ref _VerticalFlip, GetBackstageElement()?.VerticalFlip);
    set => UpdateField(ref _VerticalFlip, value);
  }

  private bool? _VerticalFlip;

  /// <summary>
  ///   Custom Horizontal Flip
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.HorizontalFlip))]
  public bool? HorizontalFlip
  {
    get => GetValueProperty<bool>(ref _HorizontalFlip, GetBackstageElement()?.HorizontalFlip);
    set => UpdateField(ref _HorizontalFlip, value);
  }

  private bool? _HorizontalFlip;

  /// <summary>
  ///   Fixed Width Override
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.FixedWidthOverride))]
  public Int32? FixedWidthOverride
  {
    get => GetValueProperty<int>(ref _FixedWidthOverride, GetBackstageElement()?.FixedWidthOverride);
    set => UpdateField(ref _FixedWidthOverride, value);
  }

  private Int32? _FixedWidthOverride;

  /// <summary>
  ///   Fixed Height Override
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.FixedHeightOverride))]
  public Int32? FixedHeightOverride
  {
    get => GetValueProperty<int>(ref _FixedHeightOverride, GetBackstageElement()?.FixedHeightOverride);
    set => UpdateField(ref _FixedHeightOverride, value);
  }

  private Int32? _FixedHeightOverride;

  /// <summary>
  ///   Width Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.WidthScale))]
  public Int32? WidthScale
  {
    get => GetValueProperty<int>(ref _WidthScale, GetBackstageElement()?.WidthScale);
    set => UpdateField(ref _WidthScale, value);
  }

  private Int32? _WidthScale;

  /// <summary>
  ///   Height Scale
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDD.Style))]
  public Int32? HightScale
  {
    get => GetElement<Int32?, DXDD.Style>(ref _HightScale, GetBackstageElement());
    set => UpdateField(ref _HightScale, value);
  }

  private Int32? _HightScale;

  /// <summary>
  ///   Text Changed
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.TextChanged))]
  public bool? TextChanged
  {
    get => GetValueProperty<bool>(ref _TextChanged, GetBackstageElement()?.TextChanged);
    set => UpdateField(ref _TextChanged, value);
  }

  private bool? _TextChanged;

  /// <summary>
  ///   Custom Factor Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.FactorWidth))]
  public Int32? FactorWidth
  {
    get => GetValueProperty<int>(ref _FactorWidth, GetBackstageElement()?.FactorWidth);
    set => UpdateField(ref _FactorWidth, value);
  }

  private Int32? _FactorWidth;

  /// <summary>
  ///   Custom Factor Height
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.FactorHeight))]
  public Int32? FactorHeight
  {
    get => GetValueProperty<int>(ref _FactorHeight, GetBackstageElement()?.FactorHeight);
    set => UpdateField(ref _FactorHeight, value);
  }

  private Int32? _FactorHeight;

  /// <summary>
  ///   Neighbor Offset Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.NeighborOffsetWidth))]
  public Int32? NeighborOffsetWidth
  {
    get => GetValueProperty<int>(ref _NeighborOffsetWidth, GetBackstageElement()?.NeighborOffsetWidth);
    set => UpdateField(ref _NeighborOffsetWidth, value);
  }

  private Int32? _NeighborOffsetWidth;

  /// <summary>
  ///   Neighbor Offset Height
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.NeighborOffsetHeight))]
  public Int32? NeighborOffsetHeight
  {
    get => GetValueProperty<int>(ref _NeighborOffsetHeight, GetBackstageElement()?.NeighborOffsetHeight);
    set => UpdateField(ref _NeighborOffsetHeight, value);
  }

  private Int32? _NeighborOffsetHeight;

  /// <summary>
  ///   Radius Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.RadiusScale))]
  public Int32? RadiusScale
  {
    get => GetValueProperty<int>(ref _RadiusScale, GetBackstageElement()?.RadiusScale);
    set => UpdateField(ref _RadiusScale, value);
  }

  private Int32? _RadiusScale;

  /// <summary>
  ///   Include Angle Scale
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.IncludeAngleScale))]
  public Int32? IncludeAngleScale
  {
    get => GetValueProperty<int>(ref _IncludeAngleScale, GetBackstageElement()?.IncludeAngleScale);
    set => UpdateField(ref _IncludeAngleScale, value);
  }

  private Int32? _IncludeAngleScale;

  /// <summary>
  ///   Presentation Layout Variables.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.PresentationLayoutVariables))]
  public PresentationLayoutVariables? PresentationLayoutVariables
  {
    get => GetProperty<PresentationLayoutVariables>(ref _PresentationLayoutVariables, GetBackstageElement()?.PresentationLayoutVariables);
    set => UpdateField(ref _PresentationLayoutVariables, value);
  }

  private PresentationLayoutVariables? _PresentationLayoutVariables;

  /// <summary>
  ///   Shape GroupStyle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PropertySet.Style))]
  public Style? Style
  {
    get => GetProperty<Style>(ref _Style, GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value);
  }

  private Style? _Style;
}