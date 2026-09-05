namespace DocumentModel.Drawings;

/// <summary>
/// Represents a bevel effect, defining the width, height, and preset style for 3D effects on shapes.
/// </summary>
[OpenXmlType(typeof(DXD.BevelType))]
[DataContract]
[XmlRoot("Bevel", Namespace = "DocumentModel.Drawings")]
public partial class Bevel: ModelElement<DXD.BevelType>
{
  /// <summary>
  /// Width of the bevel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BevelType.Width))]
  public Int64? Width
  {
    get => _Width ??= GetValueProperty<Int64>(GetBackstageElement()?.Width);
    set => UpdateField(ref _Width, value);
  }
  private Int64? _Width;

  /// <summary>
  /// Height of the bevel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BevelType.Height))]
  public Int64? Height
  {
    get => _Height ??= GetValueProperty<Int64>(GetBackstageElement()?.Height);
    set => UpdateField(ref _Height, value);
  }
  private Int64? _Height;

  /// <summary>
  /// Preset bevel style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BevelType.Preset))]
  public BevelPresets? Preset
  {
    get => _Preset ??= GetValueProperty<BevelPresets>(GetBackstageElement()?.Preset);
    set => UpdateField(ref _Preset, value);
  }
  private BevelPresets? _Preset;
}