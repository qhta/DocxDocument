namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
///    FontReference in ChartsStyle extends FontReference in Drawings with StyleColor.
/// </summary>
[OpenXmlType(typeof(DXO13DCS.FontReference))]
[DataContract]
[XmlRoot("FontReference", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class FontReference : DocumentModel.Drawings.FontReference
{
  /// <summary>
  /// The style color for the font reference, which can be used to specify a color from the chart's style. 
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