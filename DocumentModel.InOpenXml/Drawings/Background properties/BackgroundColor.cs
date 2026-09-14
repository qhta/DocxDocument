namespace DocumentModel.Drawings;
/// <summary>
/// Represents the background color, supporting multiple color models and types for flexible color specification.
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
[OpenXmlType(typeof(DXD.BackgroundColor))]
[DataContract]
[XmlRoot("BackgroundColor", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(PatternFill))]
public partial class BackgroundColor : ColorHolder<DXD.BackgroundColor>
{

}
