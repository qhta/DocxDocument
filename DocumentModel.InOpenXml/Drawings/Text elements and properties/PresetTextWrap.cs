namespace DocumentModel.Drawings;
/// <summary>
///   Represents a preset text wrap, including the wrap shape and optional adjustment values.
/// </summary>
[OpenXmlType(typeof(DXD.PresetTextWarp))]
[DataContract]
[XmlRoot("PresetTextWarp", Namespace = "DocumentModel.Drawings")]
public partial class PresetTextWarp : ModelElement<DXD.PresetTextWarp>
{
  /// <summary>
  ///   Preset wrap shape for the text wrap.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetTextWarp.Preset))]
  public TextShape? Preset
  {
    get => GetProperty(ref _Preset, GetBackstageElement()?.Preset);
    set => SetProperty(ref _Preset, value);
  }
  private TextShape? _Preset;

  /// <summary>
  ///   List of adjustment values for the preset text wrap.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetTextWarp.AdjustValueList))]
  public AdjustValueList? AdjustValueList
  {
    get => GetProperty(ref _AdjustValueList, GetBackstageElement()?.AdjustValueList);
    set => SetProperty(ref _AdjustValueList, value);
  }
  private AdjustValueList? _AdjustValueList;
}