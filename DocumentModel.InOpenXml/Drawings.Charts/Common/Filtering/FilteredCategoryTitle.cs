namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a filtered category title for a chart, including the axis data source type.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredCategoryTitle))]
[DataContract]
[XmlRoot("FilteredCategoryTitle", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaSerExtension))]
[ChildOf(typeof(BarSerExtension))]
[ChildOf(typeof(BubbleSerExtension))]
[ChildOf(typeof(LineSerExtension))]
[ChildOf(typeof(PieSerExtension))]
[ChildOf(typeof(RadarSerExtension))]
[ChildOf(typeof(ScatterSerExtension))]
[ChildOf(typeof(SurfaceSerExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class FilteredCategoryTitle : ModelElement<DXO13DC.FilteredCategoryTitle>
{
 /// <summary>
 ///   Axis data source type associated with the filtered category title.
 /// </summary>
 [DataMember]
 [OpenXmlType(typeof(DXO13DC.AxisDataSourceType))]
 [OpenXmlProperty(nameof(DXO13DC.FilteredCategoryTitle.AxisDataSourceType))]
 public AxisDataSourceType? AxisDataSourceType
 {
   get => GetProperty(ref _AxisDataSourceType, GetBackstageObject()?.AxisDataSourceType);
   set => SetProperty(ref _AxisDataSourceType, value);
 }
 private AxisDataSourceType? _AxisDataSourceType;
}