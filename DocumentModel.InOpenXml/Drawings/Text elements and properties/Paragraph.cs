namespace DocumentModel.Drawings;
/// <summary>
///   Represents a text paragraph, including properties, runs, breaks, fields, math, and end run formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Break</description></item>
/// <item><description>DocumentModel.Drawings.EndParagraphRunProperties</description></item>
/// <item><description>DocumentModel.Drawings.Field</description></item>
/// <item><description>DocumentModel.Drawings.ParagraphProperties</description></item>
/// <item><description>DocumentModel.Drawings.Run</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Paragraph))]
[DataContract]
[XmlRoot("Paragraph", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.TextBody))]
[ChildOf(typeof(DMD.ChartDrawings.RichTextBody))]
[ChildOf(typeof(DMD.ChartDrawings.TextBodyType))]
[ChildOf(typeof(DMD.ChartDrawings.TxPrTextBody))]
[ChildOf(typeof(DMD.Charts.RichText))]
[ChildOf(typeof(DMD.Charts.TextBodyType))]
[ChildOf(typeof(DMD.Charts.TextProperties))]
[ChildOf(typeof(DMD.Diagrams.TextBody))]
[ChildOf(typeof(DMDO.TextBody))]
public partial class Paragraph : ModelElement<DXD.Paragraph>
{
 /// <summary>
 ///   Properties for the text paragraph.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.Paragraph.ParagraphProperties))]
 public ParagraphProperties? ParagraphProperties
 {
   get => GetProperty(ref _ParagraphProperties);
   set => SetProperty(ref _ParagraphProperties, value);
 }
 private ParagraphProperties? _ParagraphProperties;

 /// <summary>
 ///   Text run within the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Run))]
 public Run? Run
 {
   get => GetProperty(ref _Run);
   set => SetProperty(ref _Run, value);
 }
 private Run? _Run;

 /// <summary>
 ///   Distance break within the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Break))]
 public Break? Break
 {
   get => GetProperty(ref _Break);
   set => SetProperty(ref _Break, value);
 }
 private Break? _Break;

 /// <summary>
 ///   Field element within the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Field))]
 public Field? Field
 {
   get => GetProperty(ref _Field);
   set => SetProperty(ref _Field, value);
 }
 private Field? _Field;

 /// <summary>
 ///   Indicates whether the paragraph contains mathematical text.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXO10D.TextMath))]
 public bool? TextMath
 {
   get => GetProperty(ref _TextMath);
   set => SetProperty(ref _TextMath, value);
 }
 private bool? _TextMath;

 /// <summary>
 ///   Formatting properties for the last run in the paragraph.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.EndParagraphRunProperties))]
 public EndParagraphRunProperties? EndParagraphRunProperties
 {
   get => GetProperty(ref _EndParagraphRunProperties);
   set => SetProperty(ref _EndParagraphRunProperties, value);
 }
 private EndParagraphRunProperties? _EndParagraphRunProperties;
}

