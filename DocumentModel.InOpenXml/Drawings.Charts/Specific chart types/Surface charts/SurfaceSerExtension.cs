namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a surface chart series, providing additional filtering and labeling options.
/// </summary>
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
   get => GetElement<FilteredSeriesTitle?, DXO13DC.FilteredSeriesTitle>(ref _FilteredSeriesTitle, GetBackstageElement());
   set => UpdateField(ref _FilteredSeriesTitle, value);
 }
 private FilteredSeriesTitle? _FilteredSeriesTitle;

 /// <summary>
 ///   Filtered title for the category.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredCategoryTitle))]
 public FilteredCategoryTitle? FilteredCategoryTitle
 {
   get => GetElement<FilteredCategoryTitle?, DXO13DC.FilteredCategoryTitle>(ref _FilteredCategoryTitle, GetBackstageElement());
   set => UpdateField(ref _FilteredCategoryTitle, value);
 }
 private FilteredCategoryTitle? _FilteredCategoryTitle;

 /// <summary>
 ///   Exceptions for category filters applied to the series.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.CategoryFilterExceptions))]
 public CategoryFilterExceptions? CategoryFilterExceptions
 {
   get => GetElement<CategoryFilterExceptions?, DXO13DC.CategoryFilterExceptions>(ref _CategoryFilterExceptions, GetBackstageElement());
   set => UpdateField(ref _CategoryFilterExceptions, value);
 }
 private CategoryFilterExceptions? _CategoryFilterExceptions;
}