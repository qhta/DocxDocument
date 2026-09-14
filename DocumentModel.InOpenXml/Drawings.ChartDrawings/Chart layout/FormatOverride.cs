namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents a single format override that applies custom formatting to a specific chart element.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.FormatOverride))]
[DataContract]
[XmlRoot("FormatOverride", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(FormatOverrides))]
public partial class FormatOverride: ModelElement<DXO16DCD.FormatOverride>
{
  /// <summary>
  /// Specifies the idx.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.FormatOverride.Idx))]
  public UInt32? Idx
  {
    get => GetProperty<uint>(ref _Idx, GetBackstageObject()?.Idx);
    set => SetProperty(ref _Idx, value);
  }
  private UInt32? _Idx;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.FormatOverride.ShapeProperties))]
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
  [OpenXmlProperty(nameof(DXO16DCD.FormatOverride.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
