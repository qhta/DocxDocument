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
 public FilteredSeriesTitle? FilteredSeriesTitle { get => _FilteredSeriesTitle; set => UpdateField(ref _FilteredSeriesTitle, value); }
 private FilteredSeriesTitle? _FilteredSeriesTitle;

 /// <summary>
 ///   Filtered title for the category.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredCategoryTitle))]
 public FilteredCategoryTitle? FilteredCategoryTitle { get => _FilteredCategoryTitle; set => UpdateField(ref _FilteredCategoryTitle, value); }
 private FilteredCategoryTitle? _FilteredCategoryTitle;

 /// <summary>
 ///   Exceptions for category filters applied to the series.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.CategoryFilterExceptions))]
 public CategoryFilterExceptions? CategoryFilterExceptions { get => _CategoryFilterExceptions; set => UpdateField(ref _CategoryFilterExceptions, value); }
 private CategoryFilterExceptions? _CategoryFilterExceptions;
}