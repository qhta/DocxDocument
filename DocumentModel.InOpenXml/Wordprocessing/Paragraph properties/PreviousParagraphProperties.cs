namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the previous version of paragraph properties, used in <see cref = "ParagraphPropertiesChange"/>.
/// This class extends <see cref = "AbstractParagraphProperties"/> and is used to store the state of paragraph formatting before a tracked change, enabling comparison and revision management in WordprocessingML documents.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.FrameProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.NumberingProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.ParagraphBorders</description></item>
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.Tabs</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.PreviousParagraphProperties))]
[DataContract]
[XmlRoot("PreviousParagraphProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(NumberingLevel))]
public partial class PreviousParagraphProperties : BaseParagraphProperties<DXW.PreviousParagraphProperties>
{
  /// <summary>
  /// GroupStyle ID of the paragraph style used to format the contents of this paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PreviousParagraphProperties.ParagraphStyleId))]
  public string? ParagraphStyleId
  {
    get => GetProperty(ref _ParagraphStyleId, GetBackstageObject()?.ParagraphStyleId);
    set => SetProperty(ref _ParagraphStyleId, value);
  }
  private string? _ParagraphStyleId;
}
