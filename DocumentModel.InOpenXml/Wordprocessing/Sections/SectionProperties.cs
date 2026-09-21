namespace DocumentModel.Wordprocessing;
/// <summary>
/// Defines the section properties for a section of the document.
/// If it occurs as the last body element, then it specifies the properties of the last section of the document.
/// For any other section the properties are stored as a child element of the paragraph element corresponding to the last paragraph in the given section.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DocGrid</description></item>
/// <item><description>DocumentModel.Wordprocessing.EndnoteProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.FooterReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.FootnoteProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.HeaderReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.LineNumberType</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageBorders</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageMargin</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageNumberType</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageSize</description></item>
/// <item><description>DocumentModel.Wordprocessing.PaperSource</description></item>
/// <item><description>DocumentModel.Wordprocessing.PrinterSettingsReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.SectionPropertiesChange</description></item>
/// <item><description>DocumentModel.Wordprocessing.TextColumns</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.SectionProperties))]
[DataContract]
[XmlRoot("SectionProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(AbstractBody<>))]
[ChildOf(typeof(ParagraphProperties))]
public partial class SectionProperties : BaseSectionProperties<DXW.SectionProperties>
{
  /// <summary>
  /// Collection of header references associated with the current instance.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXW.HeaderReference))]
  public HeaderReferences? HeaderReferences
  {
    get => GetElementCollection<HeaderReferences, DXW.HeaderReference>(ref _HeaderReferences, GetBackstageObject());
    set => SetProperty(ref _HeaderReferences, value);
  }
  private HeaderReferences? _HeaderReferences;

  /// <summary>
  /// Collection of header references associated with the current instance.
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXW.FooterReference))]
  public FooterReferences? FooterReferences 
  { 
    get => GetElementCollection<FooterReferences, DXW.FooterReference>(ref _FooterReferences, GetBackstageObject()); 
    set => SetProperty(ref _FooterReferences, value);
  }
  private FooterReferences? _FooterReferences;

  /// <summary>
  /// Change information for the section properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SectionPropertiesChange))]
  public SectionPropertiesChange? SectionPropertiesChange
  {
    get => GetElement(ref _SectionPropertiesChange, GetBackstageObject(), typeof(DXW.SectionPropertiesChange));
    set => SetProperty(ref _SectionPropertiesChange, value);
  }
  private SectionPropertiesChange? _SectionPropertiesChange;
}
