namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the MinorGridlinesGridlines Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.MinorGridlinesGridlines))]
[DataContract]
[XmlRoot("MinorGridlinesGridlines", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Axis))]
public partial class MinorGridlinesGridlines: ModelElement<DXO16DCD.MinorGridlinesGridlines>
{
  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MinorGridlinesGridlines.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.MinorGridlinesGridlines.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
