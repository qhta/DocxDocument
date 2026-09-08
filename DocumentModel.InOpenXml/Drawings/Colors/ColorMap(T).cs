namespace DocumentModel.Drawings;
/// <summary>
/// Defines the color map for drawing elements.
/// </summary>
public abstract partial class ColorMap<T> : ModelElement<T> where T : DX.OpenXmlElement
{
  /// <summary>
  /// Background 1 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Background1))]
  public ColorSchemes? Background1
  {
    get => GetProperty(ref _Background1, GetBackstageElement(), "Background1");
    set => UpdateField(ref _Background1, value);
  }
  private ColorSchemes? _Background1;

  /// <summary>
  /// Text 1 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Text1))]
  public ColorSchemes? Text1
  {
    get => GetProperty(ref _Text1, GetBackstageElement(), "Text1");
    set => UpdateField(ref _Text1, value);
  }
  private ColorSchemes? _Text1;

  /// <summary>
  /// Background 2 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Background2))]
  public ColorSchemes? Background2
  {
    get => GetProperty(ref _Background2, GetBackstageElement(), "Background2");
    set => UpdateField(ref _Background2, value);
  }
  private ColorSchemes? _Background2;

  /// <summary>
  /// Text 2 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Text2))]
  public ColorSchemes? Text2
  {
    get => GetProperty(ref _Text2, GetBackstageElement(), "Text2");
    set => UpdateField(ref _Text2, value);
  }
  private ColorSchemes? _Text2;

  /// <summary>
  /// Accent 1 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Accent1))]
  public ColorSchemes? Accent1
  {
    get => GetProperty(ref _Accent1, GetBackstageElement(), "Accent1");
    set => UpdateField(ref _Accent1, value);
  }
  private ColorSchemes? _Accent1;

  /// <summary>
  /// Accent 2 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Accent2))]
  public ColorSchemes? Accent2
  {
    get => GetProperty(ref _Accent2, GetBackstageElement(), "Accent2");
    set => UpdateField(ref _Accent2, value);
  }
  private ColorSchemes? _Accent2;

  /// <summary>
  /// Accent 3 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Accent3))]
  public ColorSchemes? Accent3
  {
    get => GetProperty(ref _Accent3, GetBackstageElement(), "Accent3");
    set => UpdateField(ref _Accent3, value);
  }
  private ColorSchemes? _Accent3;

  /// <summary>
  /// Accent 4 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Accent4))]
  public ColorSchemes? Accent4
  {
    get => GetProperty(ref _Accent4, GetBackstageElement(), "Accent4");
    set => UpdateField(ref _Accent4, value);
  }
  private ColorSchemes? _Accent4;

  /// <summary>
  /// Accent 5 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Accent5))]
  public ColorSchemes? Accent5
  {
    get => GetProperty(ref _Accent5, GetBackstageElement(), "Accent5");
    set => UpdateField(ref _Accent5, value);
  }
  private ColorSchemes? _Accent5;

  /// <summary>
  /// Accent 6 color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Accent6))]
  public ColorSchemes? Accent6
  {
    get => GetProperty(ref _Accent6, GetBackstageElement(), "Accent6");
    set => UpdateField(ref _Accent6, value);
  }
  private ColorSchemes? _Accent6;

  /// <summary>
  /// Hyperlink color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.Hyperlink))]
  public ColorSchemes? Hyperlink
  {
    get => GetProperty(ref _Hyperlink, GetBackstageElement(), "Hyperlink");
    set => UpdateField(ref _Hyperlink, value);
  }
  private ColorSchemes? _Hyperlink;

  /// <summary>
  /// Followed hyperlink color mapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorMap.FollowedHyperlink))]
  public ColorSchemes? FollowedHyperlink
  {
    get => GetProperty(ref _FollowedHyperlink, GetBackstageElement(), "FollowedHyperlink");
    set => UpdateField(ref _FollowedHyperlink, value);
  }
  private ColorSchemes? _FollowedHyperlink;
}

/// <summary>
/// Specific DXD.ColorMap mapping type.
/// </summary>
[OpenXmlType(typeof(DXD.ColorMap))]
[DataContract]
[XmlRoot("ColorMap", Namespace = "DocumentModel.Drawings")]
public class ColorMap : ColorMap<DXD.ColorMap>
{
}