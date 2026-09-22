namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a surface chart series, providing additional filtering and labeling options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CategoryFilterExceptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredCategoryTitle</description></item>
/// <item><description>DocumentModel.Drawings.Charts.FilteredSeriesTitle</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.SurfaceSerExtension))]
[DataContract]
[XmlRoot("SurfaceSerExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class SurfaceSerExtension : Extension<DXDC.SurfaceSerExtension>
{
 /// <summary>
 ///   Filtered title for the series.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredSeriesTitle))]
 public FilteredSeriesTitle? FilteredSeriesTitle
 {
   get => GetProperty(ref _FilteredSeriesTitle);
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
   get => GetProperty(ref _FilteredCategoryTitle);
   set => SetProperty(ref _FilteredCategoryTitle, value);
 }
 private FilteredCategoryTitle? _FilteredCategoryTitle;

 /// <summary>
 ///   Exceptions for category filters applied to the series.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.CategoryFilterExceptions))]
 public CategoryFilterExceptions? CategoryFilterExceptions
 {
   get => GetProperty(ref _CategoryFilterExceptions);
   set => SetProperty(ref _CategoryFilterExceptions, value);
 }
 private CategoryFilterExceptions? _CategoryFilterExceptions;
}
