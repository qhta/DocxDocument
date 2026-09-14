namespace DocumentModel.Drawings;

/// <summary>
///   This element provides an override for the color mapping in a document. When defined, this color mapping is used in place of the already defined color mapping, or master color mapping.
///   This color mapping is defined in the same manner as the other mappings within this document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.OverrideColorMapping))]
[DataContract]
[XmlRoot("OverrideColorMapping", Namespace = "DocumentModel.Drawings")]
public partial class OverrideColorMapping: ModelElement<DXD.OverrideColorMapping> //: ExtendableElement
{
  /// <summary>
  ///   Specifies the color to use for the background.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Background1))]
  public ColorType? Background1
  {
    get => GetProperty<ColorType>(ref _Background1, GetBackstageObject()?.Background1);
    set => SetProperty(ref _Background1, value);
  }
  private ColorType? _Background1;

  /// <summary>
  ///   Specifies the color to use for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Text1))]
  public ColorType? Text1
  {
    get => GetProperty<ColorType>(ref _Text1, GetBackstageObject()?.Text1);
    set => SetProperty(ref _Text1, value);
  }
  private ColorType? _Text1;

  /// <summary>
  ///   Specifies the color to use for the background (secondary).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Background2))]
  public ColorType? Background2
  {
    get => GetProperty<ColorType>(ref _Background2, GetBackstageObject()?.Background2);
    set => SetProperty(ref _Background2, value);
  }
  private ColorType? _Background2;

  /// <summary>
  ///   Specifies the color to use for the text (secondary).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Text2))]
  public ColorType? Text2
  {
    get => GetProperty<ColorType>(ref _Text2, GetBackstageObject()?.Text2);
    set => SetProperty(ref _Text2, value);
  }
  private ColorType? _Text2;

  /// <summary>
  ///   Specifies the color to use for the accent 1.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Accent1))]
  public ColorType? Accent1
  {
    get => GetProperty<ColorType>(ref _Accent1, GetBackstageObject()?.Accent1);
    set => SetProperty(ref _Accent1, value);
  }
  private ColorType? _Accent1;

  /// <summary>
  ///   Specifies the color to use for the accent 2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Accent2))]
  public ColorType? Accent2
  {
    get => GetProperty<ColorType>(ref _Accent2, GetBackstageObject()?.Accent2);
    set => SetProperty(ref _Accent2, value);
  }
  private ColorType? _Accent2;

  /// <summary>
  ///   Specifies the color to use for the accent 3.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Accent3))]
  public ColorType? Accent3
  {
    get => GetProperty<ColorType>(ref _Accent3, GetBackstageObject()?.Accent3);
    set => SetProperty(ref _Accent3, value);
  }
  private ColorType? _Accent3;

  /// <summary>
  ///   Specifies the color to use for the accent 4.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Accent4))]
  public ColorType? Accent4
  {
    get => GetProperty<ColorType>(ref _Accent4, GetBackstageObject()?.Accent4);
    set => SetProperty(ref _Accent4, value);
  }
  private ColorType? _Accent4;

  /// <summary>
  ///   Specifies the color to use for the accent 5.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Accent5))]
  public ColorType? Accent5
  {
    get => GetProperty<ColorType>(ref _Accent5, GetBackstageObject()?.Accent5);
    set => SetProperty(ref _Accent5, value);
  }
  private ColorType? _Accent5;

  /// <summary>
  ///   Specifies the color to use for the accent 6.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Accent6))]
  public ColorType? Accent6
  {
    get => GetProperty<ColorType>(ref _Accent6, GetBackstageObject()?.Accent6);
    set => SetProperty(ref _Accent6, value);
  }
  private ColorType? _Accent6;

  /// <summary>
  ///   Specifies the color to use for hyperlinks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.Hyperlink))]
  public ColorType? Hyperlink
  {
    get => GetProperty<ColorType>(ref _Hyperlink, GetBackstageObject()?.Hyperlink);
    set => SetProperty(ref _Hyperlink, value);
  }
  private ColorType? _Hyperlink;

  /// <summary>
  ///   Specifies the color to use for followed hyperlinks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OverrideColorMapping.FollowedHyperlink))]
  public ColorType? FollowedHyperlink
  {
    get => GetProperty<ColorType>(ref _FollowedHyperlink, GetBackstageObject()?.FollowedHyperlink);
    set => SetProperty(ref _FollowedHyperlink, value);
  }
  private ColorType? _FollowedHyperlink;
}
