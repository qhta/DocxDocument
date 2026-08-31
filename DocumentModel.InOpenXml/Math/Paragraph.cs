namespace DocumentModel.Math;
/// <summary>
///   This element specifies a math paragraph, or display math zone, 
///   that contains one or more oMath elements that are in display mode. 
///   The oMath containers of a display math zone are not themselves considered inline math zones.
/// </summary>
[OpenXmlType(typeof(DXM.Paragraph))]
[XmlRoot("Paragraph", Namespace = "DocumentModel.Math")]
[DataContract]
public partial class Paragraph : ModelElementWithItems<DXM.Paragraph>, ICommonMathContent
{

  /// <summary>
  ///   Office Math Paragraph Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Paragraph.ParagraphProperties))]
  public ParagraphProperties? ParagraphProperties
  {
    get => _ParagraphProperties ??= (ParagraphProperties?)GetProperty<ParagraphProperties?>(GetBackstageElement()?.ParagraphProperties);
    set => UpdateField(ref _ParagraphProperties, value, nameof(ParagraphProperties));
  }
  private ParagraphProperties? _ParagraphProperties;

}