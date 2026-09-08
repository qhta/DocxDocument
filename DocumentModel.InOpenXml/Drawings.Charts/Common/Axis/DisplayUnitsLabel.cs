namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Display Units Label.
/// </summary>
[OpenXmlType(typeof(DXDC.DisplayUnitsLabel))]
[DataContract]
[XmlRoot("DisplayUnitsLabel", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DisplayUnitsLabel : ModelElement<DXDC.DisplayUnitsLabel>
{
 /// <summary>
 ///   Layout.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXDC.DisplayUnitsLabel.Layout))]
 public Layout? Layout
 {
   get => GetProperty(ref _Layout, GetBackstageElement()?.Layout);
   set => UpdateField(ref _Layout, value);
 }
 private Layout? _Layout;

 /// <summary>
 ///   ChartText.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXDC.DisplayUnitsLabel.ChartText))]
 public ChartText? ChartText
 {
   get => GetProperty(ref _ChartText, GetBackstageElement()?.ChartText);
   set => UpdateField(ref _ChartText, value);
 }
 private ChartText? _ChartText;

 /// <summary>
 ///   ChartShapeProperties.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXDC.DisplayUnitsLabel.ChartShapeProperties))]
 public ChartShapeProperties? ChartShapeProperties
 {
   get => GetProperty(ref _ChartShapeProperties, GetBackstageElement()?.ChartShapeProperties);
   set => UpdateField(ref _ChartShapeProperties, value);
 }
 private ChartShapeProperties? _ChartShapeProperties;

 /// <summary>
 ///   TextProperties.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXDC.DisplayUnitsLabel.TextProperties))]
 public TextProperties? TextProperties
 {
   get => GetProperty(ref _TextProperties, GetBackstageElement()?.TextProperties);
   set => UpdateField(ref _TextProperties, value);
 }
 private TextProperties? _TextProperties;
}