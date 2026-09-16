using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the OpenXmlTickMarksElement Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.OpenXmlTickMarksElement))]
[DataContract]
[XmlRoot("OpenXmlTickMarksElement", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class OpenXmlTickMarksElement: ModelElement<DXO16DCD.OpenXmlTickMarksElement>
{
  /// <summary>
  /// Specifies the type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.OpenXmlTickMarksElement.Type))]
  public TickMarksType? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private TickMarksType? _Type;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.OpenXmlTickMarksElement.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
