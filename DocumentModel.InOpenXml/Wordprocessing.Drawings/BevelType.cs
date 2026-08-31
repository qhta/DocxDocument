namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the bevel effect properties for a text run or shape, specifying width, height, and preset profile type for the bevel.
/// This class enables advanced 3D formatting and appearance customization in WordprocessingML documents.
/// </summary>
[OpenXmlType(typeof(DXO10W.BevelType))]
[DataContract]
[XmlRoot("BevelType", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class BevelType: ModelElement<DXO10W.BevelType>
{
  /// <summary>
  /// Width of the bevel effect, specifying the horizontal size in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.BevelType.Width))]
  public Int64? Width
  {
    get => _Width ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.Width);
    set => UpdateField(ref _Width, value, nameof(Width));
  }

  private Int64? _Width;

  /// <summary>
  /// Height of the bevel effect, specifying the vertical size in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.BevelType.Height))]
  public Int64? Height
  {
    get => _Height ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.Height);
    set => UpdateField(ref _Height, value, nameof(Height));
  }

  private Int64? _Height;

  /// <summary>
  /// Preset profile type for the bevel, specifying the predefined bevel style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.BevelType.PresetProfileType))]
  public DMD.BevelPresets? PresetProfileType
  {
    get => _PresetProfileType ??= (DMD.BevelPresets?)GetProperty<DMD.BevelPresets?>(GetBackstageElement()?.PresetProfileType);
    set => UpdateField(ref _PresetProfileType, value, nameof(PresetProfileType));
  }

  private DMD.BevelPresets? _PresetProfileType;
}