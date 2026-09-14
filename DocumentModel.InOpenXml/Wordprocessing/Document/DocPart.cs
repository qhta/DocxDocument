namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a glossary document entry (DocPart) in a WordprocessingML document.
/// This class extends <see cref = "DMPack.OpenXmlPart"/> and provides properties for entry properties and content, enabling advanced management, organization, and reuse of document parts such as building blocks, autotext, and other glossary entries.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DocPartProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.DocPart))]
[DataContract]
[XmlRoot("DocPart", Namespace = "DocumentModel.Wordprocessing")]
public partial class DocPart: ModelElement<DXW.DocPart>
{
  /// <summary>
  /// Properties of the glossary document entry, specifying metadata and configuration for the entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPart.DocPartProperties))]
  public DocPartProperties? DocPartProperties
  {
    get => GetProperty<DocPartProperties>(ref _DocPartProperties, GetBackstageObject()?.DocPartProperties);
    set => SetProperty(ref _DocPartProperties, value);
  }
  private DocPartProperties? _DocPartProperties;

  /// <summary>
  /// Contents of the glossary document entry, containing the actual content or body of the entry.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPart.DocPartBody))]
  public DocPartBody? DocPartBody
  {
    get => GetProperty<DocPartBody>(ref _DocPartBody, GetBackstageObject()?.DocPartBody);
    set => SetProperty(ref _DocPartBody, value);
  }
  private DocPartBody? _DocPartBody;
}
