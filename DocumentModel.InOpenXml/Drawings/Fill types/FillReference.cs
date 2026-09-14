namespace DocumentModel.Drawings;
/// <summary>
///   Represents a fill color reference in DrawingML, allowing the specification of a fill color using various color models (RGB, HSL, system, scheme, or preset).
///   Enables advanced color referencing and theming for shapes, lines, and graphical elements in Office documents.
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
[OpenXmlType(typeof(DXD.FillReference))]
[DataContract]
[XmlRoot("FillReference", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.Style))]
[ChildOf(typeof(DMD.Diagrams.Style))]
[ChildOf(typeof(DMDO.ShapeStyle))]
[ChildOf(typeof(DMD.Pictures.ShapeStyle))]
[ChildOf(typeof(ShapeStyle))]
[ChildOf(typeof(DMWD.ShapeStyle))]
public partial class FillReference : ModelElement<DXD.FillReference>
{
  /// <summary>
  ///   Fill color specified using the RGB color model with percentage values for each channel.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorType))]
  public ColorType? Color
  {
    get => GetElement<ColorType?, DXD.ColorType>(ref _Color, GetBackstageObject());
    set => SetProperty(ref _Color, value);
  }
  private ColorType? _Color;
}
