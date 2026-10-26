namespace DocumentModel.Drawings;
/// <summary>
///   Scheme Color
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
[OpenXmlEnumType(typeof(DXD.SchemeColorValues))]
[OpenXmlEnumType(typeof(DXW.ThemeColorValues))]
[OpenXmlEnumType(typeof(DXO10W.SchemeColorValues))]
public enum SchemeColors
{
  /// <summary>
  ///   GroupStyle Color.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.PhColor))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.None))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.AutoColor))]
  Auto = 0,
  /// <summary>
  ///   Dark Color 1.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Dark1))]
  [OpenXmlEnumValue(nameof(DXW.ThemeColorValues.Dark1))]
  [OpenXmlEnumValue(nameof(DXO10W.SchemeColorValues.MainDarkColor1))]
  Dark1 = 1,
  /// <summary>
  ///   Light Color 1.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Light1))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Light1))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.MainLightColor1))]
  Light1 = 2,
  /// <summary>
  ///   Dark Color 2.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Dark2))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Dark2))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.MainDarkColor2))]
  Dark2 = 3,
  /// <summary>
  ///   Light Color 2.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Light2))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Light2))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.MainLightColor2))]
  Light2 = 4,
  /// <summary>
  ///   Accent Color 1.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Accent1))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Accent1))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.ExtraSchemeColor1))]
  Accent1 = 5,
  /// <summary>
  ///   Accent Color 2.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Accent2))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Accent2))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.ExtraSchemeColor2))]
  Accent2 = 6,
  /// <summary>
  ///   Accent Color 3.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Accent3))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Accent3))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.ExtraSchemeColor3))]
  Accent3 = 7,
  /// <summary>
  ///   Accent Color 4.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Accent4))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Accent4))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.ExtraSchemeColor4))]
  Accent4 = 8,
  /// <summary>
  ///   Accent Color 5.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Accent5))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Accent5))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.ExtraSchemeColor5))]
  Accent5 = 9,
  /// <summary>
  ///   Accent Color 6.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Accent6))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Accent6))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.ExtraSchemeColor6))]
  Accent6 = 10,
  /// <summary>
  ///   Hyperlink Color.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Hyperlink))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Hyperlink))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.HyperlinkColor))]
  Hyperlink = 11,
  /// <summary>
  ///   Followed IHyperlink Color.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.FollowedHyperlink))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.FollowedHyperlink))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.FollowedHyperlinkColor))]
  FollowedHyperlink = 12,
  /// <summary>
  ///   Text Color 1.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Text1))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Text1))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.TextColor))]
  Text1 = 17,
  /// <summary>
  ///   Background Color 2.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Background1))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Background1))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.BackgroundColor))]
  Background1 = 18,
  /// <summary>
  ///   Text Color 2.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Text2))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Text2))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.AdditionalTextColor))]
  Text2 = 19,
  /// <summary>
  ///   Background Color 1.
  /// </summary>
  [OpenXmlEnumValue(typeof(DXD.SchemeColorValues), nameof(DXD.SchemeColorValues.Background2))]
  [OpenXmlEnumValue(typeof(DXW.ThemeColorValues), nameof(DXW.ThemeColorValues.Background2))]
  [OpenXmlEnumValue(typeof(DXO10W.SchemeColorValues), nameof(DXO10W.SchemeColorValues.AdditionalBackgroundColor))]
  Background2 = 20,

}
