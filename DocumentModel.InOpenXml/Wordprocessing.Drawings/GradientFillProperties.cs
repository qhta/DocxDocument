namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the properties for a gradient fill applied to a drawing element in a Wordprocessing document.
/// This class provides configuration for gradient stops, linear shading, and path shading, enabling advanced gradient effects and color transitions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.LinearShadeProperties</description></item>
/// <item><description>DocumentModel.Drawings.PathShadeProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.LinearShadeProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.PathShadeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.GradientFillProperties))]
[DataContract]
[XmlRoot("GradientFillProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(FillTextEffect))]
public partial class GradientFillProperties: ModelElement<DXO10W.GradientFillProperties>
{
  /// <summary>
  /// The list of gradient stops, defining the colors and positions used in the gradient fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.GradientFillProperties.GradientStopList))]
  public GradientStopList? GradientStopList
  {
    get => GetProperty(ref _GradientStopList, GetBackstageObject()?.GradientStopList);
    set => SetProperty(ref _GradientStopList, value);
  }
  private GradientStopList? _GradientStopList;

  /// <summary>
  /// Properties for linear shading, specifying the direction and behavior of a linear gradient fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.LinearShadeProperties))]
  public LinearShadeProperties? LinearShadeProperties
  {
    get => GetElement(ref _LinearShadeProperties, GetBackstageObject(), typeof(DXO10W.LinearShadeProperties));
    set => SetProperty(ref _LinearShadeProperties, value);
  }
  private LinearShadeProperties? _LinearShadeProperties;

  /// <summary>
  /// Properties for path shading, specifying the shape and behavior of a path-based gradient fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.PathShadeProperties))]
  public PathShadeProperties? PathShadeProperties
  {
    get => GetElement(ref _PathShadeProperties, GetBackstageObject(), typeof(DXO10W.PathShadeProperties));
    set => SetProperty(ref _PathShadeProperties, value);
  }
  private PathShadeProperties? _PathShadeProperties;
}

