namespace DocumentModel.Drawings;

/// <summary>
/// Represents hidden line properties for a drawing element, including width, cap, compound type, alignment, fill, dash, join, end properties, and extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.GroupFill</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10D.HiddenFillProperties))]
[DataContract]
[XmlRoot("HiddenFillProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(ShapePropertiesExtension))]
public partial class HiddenFillProperties: ModelElement<DXO10D.HiddenFillProperties>
{
  /// <summary>
  /// Specifies the fill properties for the hidden line, which can be one of several types: BlipFill, GradientFill, GroupFill, NoFill, PatternFill, or SolidFill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipFill))]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.GroupFill))]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public Fill? Fill
  {
    get => GetProperty(ref _Fill);
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;
}

