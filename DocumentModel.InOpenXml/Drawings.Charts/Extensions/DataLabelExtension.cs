namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a single data label.
///   This extension allows custom properties for individual data labels.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabelFieldTable</description></item>
/// <item><description>DocumentModel.Drawings.ChartsStyle.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DLblExtension))]
[DataContract]
[XmlRoot("DataLabelExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DataLabelExtension : Extension<DXDC.DLblExtension>
{
 /// <summary>
 ///   Data Label Field Table, defining custom fields for the data label.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.DataLabelFieldTable))]
 public DataLabelFieldTable? DataLabelFieldTable
 {
   get => GetElement(ref _DataLabelFieldTable, GetBackstageObject(), typeof(DXO13DC.DataLabelFieldTable));
   set => SetProperty(ref _DataLabelFieldTable, value);
 }
 private DataLabelFieldTable? _DataLabelFieldTable;

 /// <summary>
 ///   Indicates whether there is an exception for saving.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.ExceptionForSave))]
 public bool? ExceptionForSave
 {
   get => GetElement(ref _ExceptionForSave, GetBackstageObject(), typeof(DXO13DC.ExceptionForSave));
   set => SetProperty(ref _ExceptionForSave, value);
 }
 private bool? _ExceptionForSave;

 /// <summary>
 ///   Indicates whether the data labels range is shown.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.ShowDataLabelsRange))]
 public bool? ShowDataLabelsRange
 {
   get => GetElement(ref _ShowDataLabelsRange, GetBackstageObject(), typeof(DXO13DC.ShowDataLabelsRange));
   set => SetProperty(ref _ShowDataLabelsRange, value);
 }
 private bool? _ShowDataLabelsRange;

 /// <summary>
 ///   Shape properties for the data label.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.ShapeProperties))]
 public ShapeProperties? ShapeProperties
 {
   get => GetElement(ref _ShapeProperties, GetBackstageObject(), typeof(DXO13DC.ShapeProperties));
   set => SetProperty(ref _ShapeProperties, value);
 }
 private ShapeProperties? _ShapeProperties;

 /// <summary>
 ///   Layout configuration for the data label.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.Layout))]
 [OpenXmlType(typeof(DXO13DC.Layout))]
 public Layout? Layout
 {
   get => GetElement(ref _Layout, GetBackstageObject(), typeof(DXO13DC.Layout));
   set => SetProperty(ref _Layout, value);
 }
 private Layout? _Layout;
}
