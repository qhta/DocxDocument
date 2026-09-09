namespace DocumentModel.Vml;

/// <summary>
///   Shape Layout Properties.
/// </summary>
[OpenXmlType(typeof(DXVO.ShapeLayout))]
[DataContract]
[XmlRoot("ShapeLayout", Namespace = "DocumentModel.Vml")]
public partial class ShapeLayout: ModelElement<DXVO.ShapeLayout>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeLayout.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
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
    get => GetProperty<ShapeIdMap>(ref _ShapeIdMap, GetBackstageElement()?.ShapeIdMap);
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
    get => GetProperty<RegroupTable>(ref _RegroupTable, GetBackstageElement()?.RegroupTable);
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
    get => GetProperty<Rules>(ref _Rules, GetBackstageElement()?.Rules);
    set => SetProperty(ref _Rules, value);
  }
  private Rules? _Rules;
}