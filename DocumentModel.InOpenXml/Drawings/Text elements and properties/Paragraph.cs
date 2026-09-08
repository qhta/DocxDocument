namespace DocumentModel.Drawings;
/// <summary>
///   Represents a text paragraph, including properties, runs, breaks, fields, math, and end run formatting.
/// </summary>
[OpenXmlType(typeof(DXD.Paragraph))]
[DataContract]
[XmlRoot("Paragraph", Namespace = "DocumentModel.Drawings")]
public partial class Paragraph : ModelElement<DXD.Paragraph>
{
 /// <summary>
 ///   Properties for the text paragraph.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.Paragraph.ParagraphProperties))]
 public ParagraphProperties? ParagraphProperties { get => GetProperty<ParagraphProperties>(ref _ParagraphProperties, GetBackstageElement()?.ParagraphProperties); set => UpdateField(ref _ParagraphProperties, value); }
 private ParagraphProperties? _ParagraphProperties;

 /// <summary>
 ///   Text run within the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Run))]
 public Run? Run { get => _Run; set => UpdateField(ref _Run, value); }
 private Run? _Run;

 /// <summary>
 ///   Distance break within the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Break))]
 public Break? Break { get => _Break; set => UpdateField(ref _Break, value); }
 private Break? _Break;

 /// <summary>
 ///   Field element within the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Field))]
 public Field? Field { get => _Field; set => UpdateField(ref _Field, value); }
 private Field? _Field;

 /// <summary>
 ///   Indicates whether the paragraph contains mathematical text.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXO10D.TextMath))]
 public bool? TextMath { get => _TextMath; set => UpdateField(ref _TextMath, value); }
 private bool? _TextMath;

 /// <summary>
 ///   Formatting properties for the last run in the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.EndParagraphRunProperties))]
 public EndParagraphRunProperties? EndParagraphRunProperties { get => _EndParagraphRunProperties; set => UpdateField(ref _EndParagraphRunProperties, value); }
 private EndParagraphRunProperties? _EndParagraphRunProperties;
}