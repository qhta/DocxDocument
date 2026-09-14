namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the end character properties for a structured document tag (SDT) in a Wordprocessing document.
/// This class provides a property for configuring run properties applied to the end character, enabling advanced formatting and appearance control for SDT delimiters.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.SdtEndCharProperties))]
[DataContract]
[XmlRoot("SdtEndCharProperties", Namespace = "DocumentModel.Wordprocessing")]
public class SdtEndCharProperties : RunProperties
{
}
