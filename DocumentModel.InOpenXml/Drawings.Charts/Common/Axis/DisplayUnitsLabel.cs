namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Display Units Label.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Layout</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DisplayUnitsLabel))]
[DataContract]
[XmlRoot("DisplayUnitsLabel", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DisplayUnits))]
public partial class DisplayUnitsLabel : ModelElement<DXDC.DisplayUnitsLabel>
{
 /// <summary>
 ///   Layout.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXDC.DisplayUnitsLabel.Layout))]
 public Layout? Layout
 {
   get => GetProperty(ref _Layout, GetBackstageObject()?.Layout);
   set => SetProperty(ref _Layout, value);
 }
 private Layout? _Layout;

 /// <summary>
 ///   ChartText.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXDC.DisplayUnitsLabel.ChartText))]
 public ChartText? ChartText
 {
   get => GetProperty(ref _ChartText, GetBackstageObject()?.ChartText);
   set => SetProperty(ref _ChartText, value);
 }
 private ChartText? _ChartText;

 /// <summary>
 ///   ChartShapeProperties.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXDC.DisplayUnitsLabel.ChartShapeProperties))]
 public ChartShapeProperties? ChartShapeProperties
 {
   get => GetProperty(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
   set => SetProperty(ref _ChartShapeProperties, value);
 }
 private ChartShapeProperties? _ChartShapeProperties;

 /// <summary>
 ///   TextProperties.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXDC.DisplayUnitsLabel.TextProperties))]
 public TextProperties? TextProperties
 {
   get => GetProperty(ref _TextProperties, GetBackstageObject()?.TextProperties);
   set => SetProperty(ref _TextProperties, value);
 }
 private TextProperties? _TextProperties;
}
