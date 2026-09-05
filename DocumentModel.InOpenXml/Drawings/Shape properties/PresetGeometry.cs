namespace DocumentModel.Drawings;

/// <summary>
///   Represents a preset geometry for a shape, including the preset type and optional adjustment values.
/// </summary>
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
    get => GetValueProperty<BuiltInShapeType>(ref _Preset, GetBackstageElement()?.Preset);
    set => UpdateField(ref _Preset, value);
  }

  private BuiltInShapeType? _Preset;

  /// <summary>
  ///   List of adjustment values for the preset shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetGeometry.AdjustValueList))]
  public AdjustValueList? AdjustValueList
  {
    get => GetProperty<AdjustValueList>(ref _AdjustValueList, GetBackstageElement()?.AdjustValueList);
    set => UpdateField(ref _AdjustValueList, value);
  }

  private AdjustValueList? _AdjustValueList;
}