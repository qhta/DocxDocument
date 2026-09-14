namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a bar chart series, providing additional formatting, filtering, and labeling options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CategoryFilterExceptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabelsRange</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredCategoryTitle</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredSeriesTitle</description></item>
/// <item><description>DocumentModel.Drawings.Charts.InvertSolidFillFormat</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.BarSerExtension))]
[DataContract]
[XmlRoot("BarSerExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class BarSerExtension : Extension<DXDC.BarSerExtension>
{
 /// <summary>
 ///   Invert solid fill format for the series.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO10DC.InvertSolidFillFormat))]
 public InvertSolidFillFormat? InvertSolidFillFormat
 {
   get => GetElement<InvertSolidFillFormat?, DXO10DC.InvertSolidFillFormat>(ref _InvertSolidFillFormat, GetBackstageObject());
   set => SetProperty(ref _InvertSolidFillFormat, value);
 }
 private InvertSolidFillFormat? _InvertSolidFillFormat;

 /// <summary>
 ///   Filtered title for the series.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredSeriesTitle))]
 public FilteredSeriesTitle? FilteredSeriesTitle
 {
   get => GetElement<FilteredSeriesTitle?, DXO13DC.FilteredSeriesTitle>(ref _FilteredSeriesTitle, GetBackstageObject());
   set => SetProperty(ref _FilteredSeriesTitle, value);
 }
 private FilteredSeriesTitle? _FilteredSeriesTitle;

 /// <summary>
 ///   Filtered title for the category.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredCategoryTitle))]
 public FilteredCategoryTitle? FilteredCategoryTitle
 {
   get => GetElement<FilteredCategoryTitle?, DXO13DC.FilteredCategoryTitle>(ref _FilteredCategoryTitle, GetBackstageObject());
   set => SetProperty(ref _FilteredCategoryTitle, value);
 }
 private FilteredCategoryTitle? _FilteredCategoryTitle;

 /// <summary>
 ///   Data labels range for the series.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.DataLabelsRange))]
 public DataLabelsRange? DataLabelsRange
 {
   get => GetElement<DataLabelsRange?, DXO13DC.DataLabelsRange>(ref _DataLabelsRange, GetBackstageObject());
   set => SetProperty(ref _DataLabelsRange, value);
 }
 private DataLabelsRange? _DataLabelsRange;

 /// <summary>
 ///   Exceptions for category filters applied to the series.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.CategoryFilterExceptions))]
 public CategoryFilterExceptions? CategoryFilterExceptions
 {
   get => GetElement<CategoryFilterExceptions?, DXO13DC.CategoryFilterExceptions>(ref _CategoryFilterExceptions, GetBackstageObject());
   set => SetProperty(ref _CategoryFilterExceptions, value);
 }
 private CategoryFilterExceptions? _CategoryFilterExceptions;
}
