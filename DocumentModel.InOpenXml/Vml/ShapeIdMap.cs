namespace DocumentModel.Vml;

/// <summary>
///   Shape ID Map.
/// </summary>
[OpenXmlType(typeof(DXVO.ShapeIdMap))]
[DataContract]
[XmlRoot("ShapeIdMap", Namespace = "DocumentModel.Vml")]
public partial class ShapeIdMap: ModelElement<DXVO.ShapeIdMap>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeIdMap.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => _Extension ??= (ExtensionHandlingBehavior?)GetProperty<ExtensionHandlingBehavior?>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Shape IDs
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ShapeIdMap.Data))]
  public string? Data
  {
    get => _Data ??= (string?)GetProperty<string?>(GetBackstageElement()?.Data);
    set => UpdateField(ref _Data, value, nameof(Data));
  }

  private string? _Data;
}