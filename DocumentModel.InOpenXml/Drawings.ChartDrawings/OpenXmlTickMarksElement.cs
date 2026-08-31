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
    get => _Type ??= (TickMarksType?)GetProperty<TickMarksType?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private TickMarksType? _Type;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.OpenXmlTickMarksElement.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}