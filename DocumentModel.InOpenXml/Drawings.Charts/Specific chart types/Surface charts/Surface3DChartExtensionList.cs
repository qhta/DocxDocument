namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of 3D surface chart extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.Surface3DChartExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Surface3DChartExtensionList))]
[DataContract]
[XmlRoot("Surface3DChartExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Surface3DChart))]
public partial class Surface3DChartExtensionList : ModelElementCollection<Surface3DChartExtension, DXDC.Surface3DChartExtensionList, DXDC.Surface3DChartExtension>
{
  /// <summary>
  ///   Collection of 3D surface chart extension items.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Surface3DChartExtension))]
  public Surface3DChartExtensions? Surface3DChartExtensions
  {
    get => GetElement<Surface3DChartExtensions?, DXDC.Surface3DChartExtension>(ref _Surface3DChartExtensions, GetBackstageObject());
    set => SetProperty(ref _Surface3DChartExtensions, value);
  }
  private Surface3DChartExtensions? _Surface3DChartExtensions;
}
