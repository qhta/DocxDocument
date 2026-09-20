namespace DocumentModel.Drawings;

/// <summary>
///   Represents a reference to a font, including its identifier and color information in various color models.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HslColor</description></item>
/// <item><description>DocumentModel.Drawings.PresetColor</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelHex</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelPercentage</description></item>
/// <item><description>DocumentModel.Drawings.SchemeColor</description></item>
/// <item><description>DocumentModel.Drawings.SystemColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.FontReference))]
[DataContract]
[XmlRoot("FontReference", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.Style))]
[ChildOf(typeof(DMD.Diagrams.Style))]
[ChildOf(typeof(DMDO.ShapeStyle))]
[ChildOf(typeof(DMD.Pictures.ShapeStyle))]
[ChildOf(typeof(ShapeStyle))]
[ChildOf(typeof(DMWD.ShapeStyle))]
public partial class FontReference: ModelElement<DXD.FontReference>
{
  /// <summary>
  ///   Identifier for the font collection index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontReference.Index))]
  public FontCollectionIndex? Index
  {
    get => GetProperty(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private FontCollectionIndex? _Index;

  /// <summary>
  ///   Color specified using the RGB color model with percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontReference.RgbColorModelPercentage))]
  [OpenXmlElement(typeof(DXD.HslColor))]
  [OpenXmlElement(typeof(DXD.PresetColor))]
  [OpenXmlElement(typeof(DXD.RgbColorModelHex))]
  [OpenXmlElement(typeof(DXD.RgbColorModelPercentage))]
  [OpenXmlElement(typeof(DXD.SchemeColor))]
  [OpenXmlElement(typeof(DXD.SystemColor))]
  public Color? Color
  {
    get => GetElement(ref _Color, GetBackstageObject(), 
      typeof(DXD.HslColor),
      typeof(DXD.PresetColor),
      typeof(DXD.RgbColorModelHex),
      typeof(DXD.RgbColorModelPercentage),
      typeof(DXD.SchemeColor),
      typeof(DXD.SystemColor));
    set => SetProperty(ref _Color, value);
  }
  private Color? _Color;
}

