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
 public ParagraphProperties? ParagraphProperties
 {
   get => GetProperty<ParagraphProperties>(ref _ParagraphProperties, GetBackstageElement()?.ParagraphProperties);
   set => UpdateField(ref _ParagraphProperties, value);
 }
 private ParagraphProperties? _ParagraphProperties;

 /// <summary>
 ///   Text run within the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Run))]
 public Run? Run
 {
   get => GetElement<Run?, DXD.Run>(ref _Run, GetBackstageElement());
   set => UpdateField(ref _Run, value);
 }
 private Run? _Run;

 /// <summary>
 ///   Distance break within the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Break))]
 public Break? Break
 {
   get => GetElement<Break?, DXD.Break>(ref _Break, GetBackstageElement());
   set => UpdateField(ref _Break, value);
 }
 private Break? _Break;

 /// <summary>
 ///   Field element within the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Field))]
 public Field? Field
 {
   get => GetElement<Field?, DXD.Field>(ref _Field, GetBackstageElement());
   set => UpdateField(ref _Field, value);
 }
 private Field? _Field;

 /// <summary>
 ///   Indicates whether the paragraph contains mathematical text.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXO10D.TextMath))]
 public bool? TextMath
 {
   get => GetElement<bool?, DXO10D.TextMath>(ref _TextMath, GetBackstageElement());
   set => UpdateField(ref _TextMath, value);
 }
 private bool? _TextMath;

 /// <summary>
 ///   Formatting properties for the last run in the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.EndParagraphRunProperties))]
 public EndParagraphRunProperties? EndParagraphRunProperties
 {
   get => GetElement<EndParagraphRunProperties?, DXD.EndParagraphRunProperties>(ref _EndParagraphRunProperties, GetBackstageElement());
   set => UpdateField(ref _EndParagraphRunProperties, value);
 }
 private EndParagraphRunProperties? _EndParagraphRunProperties;
}