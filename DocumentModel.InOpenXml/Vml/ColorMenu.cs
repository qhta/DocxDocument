namespace DocumentModel.Vml;

/// <summary>
///   UI Default Colors.
/// </summary>
[OpenXmlType(typeof(DXVO.ColorMenu))]
[DataContract]
[XmlRoot("ColorMenu", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(ShapeDefaults))]
public partial class ColorMenu: ModelElement<DXVO.ColorMenu>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ColorMenu.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty(ref _Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Default stroke color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ColorMenu.StrokeColor))]
  public VmlColor? StrokeColor
  {
    get => GetProperty(ref _StrokeColor);
    set => SetProperty(ref _StrokeColor, value);
  }
  private VmlColor? _StrokeColor;

  /// <summary>
  ///   Default fill color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ColorMenu.FillColor))]
  public VmlColor? FillColor
  {
    get => GetProperty(ref _FillColor);
    set => SetProperty(ref _FillColor, value);
  }
  private VmlColor? _FillColor;

  /// <summary>
  ///   Default shadow color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ColorMenu.ShadowColor))]
  public VmlColor? ShadowColor
  {
    get => GetProperty(ref _ShadowColor);
    set => SetProperty(ref _ShadowColor, value);
  }
  private VmlColor? _ShadowColor;

  /// <summary>
  ///   Default extrusion color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.ColorMenu.ExtrusionColor))]
  public VmlColor? ExtrusionColor
  {
    get => GetProperty(ref _ExtrusionColor);
    set => SetProperty(ref _ExtrusionColor, value);
  }
  private VmlColor? _ExtrusionColor;
}
