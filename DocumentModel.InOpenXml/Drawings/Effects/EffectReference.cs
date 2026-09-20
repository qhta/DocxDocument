namespace DocumentModel.Drawings;

/// <summary>
/// Represents a reference to various color models and color types used in drawing effects.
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
[OpenXmlType(typeof(DXD.EffectReference))]
[DataContract]
[XmlRoot("EffectReference", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.Style))]
[ChildOf(typeof(DMD.Diagrams.Style))]
[ChildOf(typeof(DMDO.ShapeStyle))]
[ChildOf(typeof(DMD.Pictures.ShapeStyle))]
[ChildOf(typeof(ShapeStyle))]
[ChildOf(typeof(DMWD.ShapeStyle))]
public partial class EffectReference: ModelElement<DXD.EffectReference>
{
  /// <summary>
  ///   Index into the style matrix for the line style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectReference.Index))]
  public int? StyleMatrixIndex
  {
    get => GetProperty(ref _StyleMatrixIndex, GetBackstageObject()?.Index);
    set => SetProperty(ref _StyleMatrixIndex, value);
  }
  private int? _StyleMatrixIndex;

  /// <summary>
  /// RGB color model using percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectReference.RgbColorModelPercentage))]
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

