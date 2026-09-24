namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the set of properties applied to a parent custom XML element in a WordprocessingML document.
/// This class extends <see cref = "ElementCollection{CustomXmlAttribute}"/> and provides a property for placeholder text, enabling advanced schema-based processing, annotation, and user guidance for custom XML markup.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.CustomXmlAttribute</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.CustomXmlProperties))]
[DataContract]
[XmlRoot("CustomXmlProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(CustomXmlBlock))]
[ChildOf(typeof(CustomXmlCell))]
[ChildOf(typeof(CustomXmlRow))]
public partial class CustomXmlProperties : ModelElementCollection<CustomXmlAttribute, DXW.CustomXmlProperties, DX.OpenXmlElement>
{
  /// <summary>
  /// Placeholder text displayed in place of the custom XML element when its contents are empty (i.e., no runs of text within the element).
  /// </summary>
  public string? CustomXmlPlaceholder
  {
    get => GetProperty(ref _CustomXmlPlaceholder);
    set => SetProperty(ref _CustomXmlPlaceholder, value);
  }
  private string? _CustomXmlPlaceholder;
}
