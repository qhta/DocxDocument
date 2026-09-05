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
    get => GetValueProperty<Int64>(ref _Width, GetBackstageElement()?.Width);
    set => UpdateField(ref _Width, value);
  }

  private Int64? _Width;

  /// <summary>
  /// Height of the bevel effect, specifying the vertical size in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.BevelType.Height))]
  public Int64? Height
  {
    get => GetValueProperty<Int64>(ref _Height, GetBackstageElement()?.Height);
    set => UpdateField(ref _Height, value);
  }

  private Int64? _Height;

  /// <summary>
  /// Preset profile type for the bevel, specifying the predefined bevel style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.BevelType.PresetProfileType))]
  public DMD.BevelPresets? PresetProfileType
  {
    get => GetValueProperty<DMD.BevelPresets>(ref _PresetProfileType, GetBackstageElement()?.PresetProfileType);
    set => UpdateField(ref _PresetProfileType, value);
  }

  private DMD.BevelPresets? _PresetProfileType;
}