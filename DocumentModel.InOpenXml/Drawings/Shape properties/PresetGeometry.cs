namespace DocumentModel.Drawings;

/// <summary>
///   Represents a preset geometry for a shape, including the preset type and optional adjustment values.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.AdjustValueList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.PresetGeometry))]
[DataContract]
[XmlRoot("PresetGeometry", Namespace = "DocumentModel.Drawings")]
public partial class PresetGeometry: ModelElement<DXD.PresetGeometry>
{
  /// <summary>
  ///   Preset shape type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetGeometry.Preset))]
  public BuiltInShapeType? Preset
  {
    get => GetProperty<BuiltInShapeType>(ref _Preset, GetBackstageObject()?.Preset);
    set => SetProperty(ref _Preset, value);
  }
  private BuiltInShapeType? _Preset;

  /// <summary>
  ///   List of adjustment values for the preset shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetGeometry.AdjustValueList))]
  public AdjustValueList? AdjustValueList
  {
    get => GetProperty<AdjustValueList>(ref _AdjustValueList, GetBackstageObject()?.AdjustValueList);
    set => SetProperty(ref _AdjustValueList, value);
  }
  private AdjustValueList? _AdjustValueList;
}
