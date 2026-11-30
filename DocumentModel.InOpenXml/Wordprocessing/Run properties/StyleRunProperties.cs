namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents run properties that are declared within a style definition in a WordprocessingML document.
/// This class extends <see cref = "ExtBaseRunProperties"/> and is used to specify character-level formatting that is applied through styles, enabling consistent and reusable text formatting across the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.EastAsianLayout</description></item>
/// <item><description>DocumentModel.Wordprocessing.FitText</description></item>
/// <item><description>DocumentModel.Wordprocessing.Languages</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunFonts</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunPropertiesChange</description></item>
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.Underline</description></item>
/// <item><description>DocumentModel.Wordprocessing.WordColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.StyleRunProperties))]
[DataContract]
[XmlRoot("StyleRunProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Style))]
[ChildOf(typeof(StyleDefinitions))]
public partial class StyleRunProperties : ExtBaseRunProperties<DXW.StyleRunProperties>
{
}
