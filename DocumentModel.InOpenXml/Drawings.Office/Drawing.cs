namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the Drawing Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Office.ShapeTree</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.Drawing))]
[DataContract]
[XmlRoot("Drawing", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class Drawing: ModelElement<DXOD.Drawing>
{
  /// <summary>
  ///   ShapeTree.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.Drawing.ShapeTree))]
  public ShapeTree? ShapeTree
  {
    get => GetProperty<ShapeTree>(ref _ShapeTree, GetBackstageObject()?.ShapeTree);
    set => SetProperty(ref _ShapeTree, value);
  }
  private ShapeTree? _ShapeTree;
}
