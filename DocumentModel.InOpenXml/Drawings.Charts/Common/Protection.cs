namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the Protection Class.
/// </summary>
[OpenXmlType(typeof(DXDC.Protection))]
[DataContract]
[XmlRoot("Protection", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Protection: ModelElement<DXDC.Protection>
{
  /// <summary>
  ///   Chart Object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Protection.ChartObject))]
  public bool? ChartObject
  {
    get => GetValueProperty<bool>(ref _ChartObject, GetBackstageElement()?.ChartObject);
    set => UpdateField(ref _ChartObject, value);
  }

  private bool? _ChartObject;

  /// <summary>
  ///   Data Cannot Be Changed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Protection.Data))]
  public bool? Data
  {
    get => GetValueProperty<bool>(ref _Data, GetBackstageElement()?.Data);
    set => UpdateField(ref _Data, value);
  }

  private bool? _Data;

  /// <summary>
  ///   Formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Protection.Formatting))]
  public bool? Formatting
  {
    get => GetValueProperty<bool>(ref _Formatting, GetBackstageElement()?.Formatting);
    set => UpdateField(ref _Formatting, value);
  }

  private bool? _Formatting;

  /// <summary>
  ///   Selection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Protection.Selection))]
  public bool? Selection
  {
    get => GetValueProperty<bool>(ref _Selection, GetBackstageElement()?.Selection);
    set => UpdateField(ref _Selection, value);
  }

  private bool? _Selection;
}