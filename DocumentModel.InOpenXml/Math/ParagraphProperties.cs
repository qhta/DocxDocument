namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties of the math paragraph oMathPara, including justification jc.
/// </summary>
[OpenXmlType(typeof(DXM.ParagraphProperties))]
[DataContract]
[XmlRoot("ParagraphProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Paragraph))]
public partial class ParagraphProperties: ModelElement<DXM.ParagraphProperties>
{
  /// <summary>
  ///   Justification.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.ParagraphProperties.Justification))]
  public MathJustification? Justification
  {
    get => GetProperty<MathJustification>(ref _Justification, GetBackstageObject()?.Justification);
    set => SetProperty(ref _Justification, value);
  }
  private MathJustification? _Justification;
}