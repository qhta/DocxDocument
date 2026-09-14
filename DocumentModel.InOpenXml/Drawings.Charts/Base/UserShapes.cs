using DocumentFormat.OpenXml.EMMA;

using DocumentModel.Drawings.ChartDrawing;

namespace DocumentModel.Drawings.Charts;

/// <summary>
///   User Shapes.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawing.AbsoluteAnchorSize</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawing.RelativeAnchorSize</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.UserShapes))]
[DataContract]
[XmlRoot("UserShapes", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class UserShapes: ModelElement<DXDC.UserShapes>
{
  /// <summary>
  /// Relative Anchor Size of the user shape, defining how the shape's size is determined relative to its anchor point.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.RelativeAnchorSize))]
  public RelativeAnchorSize? RelativeAnchorSize
  {
    get => GetElement<RelativeAnchorSize, DXDCD.RelativeAnchorSize>(ref _RelativeAnchorSize, GetBackstageObject());
    set => SetProperty(ref _RelativeAnchorSize, value);
  }
  private RelativeAnchorSize? _RelativeAnchorSize;

  /// <summary>
  /// Absolute Anchor Size of the user shape, specifying the shape's size in absolute terms regardless of its anchor point.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.AbsoluteAnchorSize))]
  public AbsoluteAnchorSize? AbsoluteAnchorSize
  {
    get => GetElement<AbsoluteAnchorSize, DXDCD.AbsoluteAnchorSize>(ref _AbsoluteAnchorSize, GetBackstageObject());
    set => SetProperty(ref _AbsoluteAnchorSize, value);
  }
  private AbsoluteAnchorSize? _AbsoluteAnchorSize;
}
