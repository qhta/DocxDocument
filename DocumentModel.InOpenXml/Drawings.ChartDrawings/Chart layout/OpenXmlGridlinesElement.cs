namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the OpenXmlGridlinesElement Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.OpenXmlGridlinesElement))]
[DataContract]
[XmlRoot("OpenXmlGridlinesElement", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class OpenXmlGridlinesElement: ModelElement<DXO16DCD.OpenXmlGridlinesElement>
{
  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.OpenXmlGridlinesElement.ShapeProperties))]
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
  [OpenXmlProperty(nameof(DXO16DCD.OpenXmlGridlinesElement.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
