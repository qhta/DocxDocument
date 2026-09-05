namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties of the math paragraph oMathPara, including justification jc.
/// </summary>
[OpenXmlType(typeof(DXM.ParagraphProperties))]
[DataContract]
[XmlRoot("ParagraphProperties", Namespace = "DocumentModel.Math")]
public partial class ParagraphProperties: ModelElement<DXM.ParagraphProperties>
{
  /// <summary>
  ///   Justification.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.ParagraphProperties.Justification))]
  public MathJustification? Justification
  {
    get => GetValueProperty<MathJustification>(ref _Justification, GetBackstageElement()?.Justification);
    set => UpdateField(ref _Justification, value);
  }

  private MathJustification? _Justification;
}