namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the Protection Class.
/// </summary>
[OpenXmlType(typeof(DXDC.Protection))]
[DataContract]
[XmlRoot("Protection", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ChartSpace))]
public partial class Protection: ModelElement<DXDC.Protection>
{
  /// <summary>
  ///   Chart Object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Protection.ChartObject))]
  public bool? ChartObject
  {
    get => GetProperty<bool>(ref _ChartObject, GetBackstageObject()?.ChartObject);
    set => SetProperty(ref _ChartObject, value);
  }
  private bool? _ChartObject;

  /// <summary>
  ///   Data Cannot Be Changed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Protection.Data))]
  public bool? Data
  {
    get => GetProperty<bool>(ref _Data, GetBackstageObject()?.Data);
    set => SetProperty(ref _Data, value);
  }
  private bool? _Data;

  /// <summary>
  ///   Formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Protection.Formatting))]
  public bool? Formatting
  {
    get => GetProperty<bool>(ref _Formatting, GetBackstageObject()?.Formatting);
    set => SetProperty(ref _Formatting, value);
  }
  private bool? _Formatting;

  /// <summary>
  ///   Selection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Protection.Selection))]
  public bool? Selection
  {
    get => GetProperty<bool>(ref _Selection, GetBackstageObject()?.Selection);
    set => SetProperty(ref _Selection, value);
  }
  private bool? _Selection;
}