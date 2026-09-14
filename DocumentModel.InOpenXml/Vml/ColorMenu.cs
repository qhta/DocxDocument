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
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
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
    get => GetProperty<VmlColor>(ref _StrokeColor, GetBackstageObject()?.StrokeColor);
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
    get => GetProperty<VmlColor>(ref _FillColor, GetBackstageObject()?.FillColor);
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
    get => GetProperty<VmlColor>(ref _ShadowColor, GetBackstageObject()?.ShadowColor);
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
    get => GetProperty<VmlColor>(ref _ExtrusionColor, GetBackstageObject()?.ExtrusionColor);
    set => SetProperty(ref _ExtrusionColor, value);
  }
  private VmlColor? _ExtrusionColor;
}