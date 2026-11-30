namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of category filter exceptions for a chart.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CategoryFilterException</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13DC.CategoryFilterExceptions))]
[DataContract]
[XmlRoot("CategoryFilterExceptions", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaSerExtension))]
[ChildOf(typeof(BarSerExtension))]
[ChildOf(typeof(BubbleSerExtension))]
[ChildOf(typeof(LineSerExtension))]
[ChildOf(typeof(PieSerExtension))]
[ChildOf(typeof(RadarSerExtension))]
[ChildOf(typeof(ScatterSerExtension))]
[ChildOf(typeof(SurfaceSerExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class CategoryFilterExceptions : ModelElementCollection<CategoryFilterException, DXO13DC.CategoryFilterExceptions, DXO13DC.CategoryFilterException>
{
}
