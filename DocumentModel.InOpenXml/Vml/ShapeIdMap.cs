namespace DocumentModel.Vml;

/// <summary>
///   Shape ID Map.
/// </summary>
[OpenXmlType(typeof(DXVO.ShapeIdMap))]
[DataContract]
[XmlRoot("ShapeIdMap", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(ShapeLayout))]
public partial class ShapeIdMap: ModelElement<DXVO.ShapeIdMap>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeIdMap.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Shape IDs
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeIdMap.Data))]
  public string? Data
  {
    get => GetProperty(ref _Data, GetBackstageObject()?.Data);
    set => SetProperty(ref _Data, value);
  }
  private string? _Data;
}