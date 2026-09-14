using DocumentModel.Wordprocessing;

namespace DocumentModel.Math;

/// <summary>
///   This element specifies a run of mathematical text.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.RunProperties</description></item>
/// <item><description>DocumentModel.Math.Text</description></item>
/// <item><description>DocumentModel.Wordprocessing.AnnotationReferenceMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.Break</description></item>
/// <item><description>DocumentModel.Wordprocessing.CarriageReturn</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.ContinuationSeparatorMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.DayLong</description></item>
/// <item><description>DocumentModel.Wordprocessing.DayShort</description></item>
/// <item><description>DocumentModel.Wordprocessing.DeletedFieldCode</description></item>
/// <item><description>DocumentModel.Wordprocessing.DeletedText</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawing</description></item>
/// <item><description>DocumentModel.Wordprocessing.EmbeddedObject</description></item>
/// <item><description>DocumentModel.Wordprocessing.EndnoteReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.EndnoteReferenceMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.FieldChar</description></item>
/// <item><description>DocumentModel.Wordprocessing.FieldCode</description></item>
/// <item><description>DocumentModel.Wordprocessing.FootnoteReference</description></item>
/// <item><description>DocumentModel.Wordprocessing.FootnoteReferenceMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.LastRenderedPageBreak</description></item>
/// <item><description>DocumentModel.Wordprocessing.MonthLong</description></item>
/// <item><description>DocumentModel.Wordprocessing.MonthShort</description></item>
/// <item><description>DocumentModel.Wordprocessing.NoBreakHyphen</description></item>
/// <item><description>DocumentModel.Wordprocessing.PageNumber</description></item>
/// <item><description>DocumentModel.Wordprocessing.Picture</description></item>
/// <item><description>DocumentModel.Wordprocessing.PositionalTab</description></item>
/// <item><description>DocumentModel.Wordprocessing.Ruby</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.RunText</description></item>
/// <item><description>DocumentModel.Wordprocessing.SeparatorMark</description></item>
/// <item><description>DocumentModel.Wordprocessing.SoftHyphen</description></item>
/// <item><description>DocumentModel.Wordprocessing.SymbolChar</description></item>
/// <item><description>DocumentModel.Wordprocessing.TabChar</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.YearLong</description></item>
/// <item><description>DocumentModel.Wordprocessing.YearShort</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Run))]
[DataContract]
[XmlRoot("Run", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Base))]
[ChildOf(typeof(Degree))]
[ChildOf(typeof(Denominator))]
[ChildOf(typeof(FunctionName))]
[ChildOf(typeof(Limit))]
[ChildOf(typeof(Numerator))]
[ChildOf(typeof(OfficeMath))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(SubArgument))]
[ChildOf(typeof(SuperArgument))]
[ChildOf(typeof(DMW.BidirectionalEmbedding))]
[ChildOf(typeof(DMW.BidirectionalOverride))]
[ChildOf(typeof(DMW.Hyperlink))]
[ChildOf(typeof(DMW.HyperlinkRuby))]
[ChildOf(typeof(DMW.Paragraph))]
[ChildOf(typeof(DMW.RubyBase))]
[ChildOf(typeof(DMW.RunTrackChangeType))]
[ChildOf(typeof(DMW.SimpleField))]
[ChildOf(typeof(DMW.SimpleFieldRuby))]
public partial class Run: ModelElement<DXM.Run>, IBidirectionalContent, IMathArgumentContent, IChildItem<OfficeMath>,
  IMathParagraphContent
{
  /// <summary>
  ///   Run Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Run.MathRunProperties))]
  public RunProperties? MathRunProperties
  {
    get => GetProperty<RunProperties>(ref _MathRunProperties, GetBackstageObject()?.MathRunProperties);
    set => SetProperty(ref _MathRunProperties, value);
  }
  private RunProperties? _MathRunProperties;

  /// <summary>
  ///   Run Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Run.RunProperties))]
  public Wordprocessing.RunProperties? RunProperties
  {
    get => GetProperty<Wordprocessing.RunProperties>(ref _RunProperties, GetBackstageObject()?.RunProperties);
    set => SetProperty(ref _RunProperties, value);
  }
  private Wordprocessing.RunProperties? _RunProperties;
}
