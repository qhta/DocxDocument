namespace DocumentModel.Drawings;

/// <summary>
/// Represents background properties, including black and white rendering modes and target screen size for display.
/// </summary>
[OpenXmlType(typeof(DXO13D.BackgroundProperties))]
[DataContract]
[XmlRoot("BackgroundProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(NonVisualDrawingPropertiesExtension))]
[ChildOf(typeof(NonVisualDrawingPropertiesExtension<>))]
public partial class BackgroundProperties: ModelElement<DXO13D.BackgroundProperties>
{
  /// <summary>
  /// Gets or sets the black and white mode for background rendering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.BackgroundProperties.Mode))]
  public BlackWhiteMode? Mode
  {
    get => GetProperty<BlackWhiteMode>(ref _Mode, GetBackstageObject()?.Mode);
    set => SetProperty(ref _Mode, value);
  }
  private BlackWhiteMode? _Mode;

  /// <summary>
  /// Gets or sets the pure black and white mode for background rendering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.BackgroundProperties.Pure))]
  public BlackWhiteMode? Pure
  {
    get => GetProperty<BlackWhiteMode>(ref _Pure, GetBackstageObject()?.Pure);
    set => SetProperty(ref _Pure, value);
  }
  private BlackWhiteMode? _Pure;

  /// <summary>
  /// Gets or sets the normal black and white mode for background rendering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.BackgroundProperties.Normal))]
  public BlackWhiteMode? Normal
  {
    get => GetProperty<BlackWhiteMode>(ref _Normal, GetBackstageObject()?.Normal);
    set => SetProperty(ref _Normal, value);
  }
  private BlackWhiteMode? _Normal;

  /// <summary>
  /// Gets or sets the target screen size for which the background is optimized.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13D.BackgroundProperties.TargetScreenSize))]
  public TargetScreenSize? TargetScreenSize
  {
    get => GetProperty<TargetScreenSize>(ref _TargetScreenSize, GetBackstageObject()?.TargetScreenSize);
    set => SetProperty(ref _TargetScreenSize, value);
  }
  private TargetScreenSize? _TargetScreenSize;
}