namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
///    LineReference in ChartsStyle extends LineReference in Drawings with StyleColor.
/// </summary>
[OpenXmlType(typeof(DXO13DCS.LineReference))]
[DataContract]
[XmlRoot("LineReference", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class LineReference : DocumentModel.Drawings.LineReference
{
  /// <summary>
  /// The style color for the line reference, which can be used to specify a color from the chart's style. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DCS.StyleColor))]
  public StyleColor? StyleColor
  {
    get => GetElement<StyleColor?, DXO13DCS.StyleColor>(ref _StyleColor, GetBackstageElement());
    set => UpdateField(ref _StyleColor, value);
  }
  private StyleColor? _StyleColor;
}