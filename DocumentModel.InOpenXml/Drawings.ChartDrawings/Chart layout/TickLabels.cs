namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the TickLabels Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.TickLabels))]
[DataContract]
[XmlRoot("TickLabels", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Axis))]
public partial class TickLabels: ModelElement<DXO16DCD.TickLabels>
{
  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.TickLabels.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}