namespace DocumentModel.Vml;

/// <summary>
///   Shape Layout Properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.RegroupTable</description></item>
/// <item><description>DocumentModel.Vml.Rules</description></item>
/// <item><description>DocumentModel.Vml.ShapeIdMap</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXVO.ShapeLayout))]
[DataContract]
[XmlRoot("ShapeLayout", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMWD.ShapeDefaults))]
[ChildOf(typeof(DMWV.HeaderShapeDefaults))]
public partial class ShapeLayout: ModelElement<DXVO.ShapeLayout>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeLayout.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Shape ID Map.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeLayout.ShapeIdMap))]
  public ShapeIdMap? ShapeIdMap
  {
    get => GetProperty<ShapeIdMap>(ref _ShapeIdMap, GetBackstageObject()?.ShapeIdMap);
    set => SetProperty(ref _ShapeIdMap, value);
  }
  private ShapeIdMap? _ShapeIdMap;

  /// <summary>
  ///   Shape Grouping History.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeLayout.RegroupTable))]
  public RegroupTable? RegroupTable
  {
    get => GetProperty<RegroupTable>(ref _RegroupTable, GetBackstageObject()?.RegroupTable);
    set => SetProperty(ref _RegroupTable, value);
  }
  private RegroupTable? _RegroupTable;

  /// <summary>
  ///   Rule Set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeLayout.Rules))]
  public Rules? Rules
  {
    get => GetProperty<Rules>(ref _Rules, GetBackstageObject()?.Rules);
    set => SetProperty(ref _Rules, value);
  }
  private Rules? _Rules;
}
