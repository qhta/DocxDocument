namespace DocumentModel.Drawings;

/// <summary>
/// Color change effect for drawing elements.
/// </summary>
[OpenXmlType(typeof(DXD.ColorChange))]
[DataContract]
[XmlRoot("ColorChange", Namespace = "DocumentModel.Drawings")]
public partial class ColorChange: ModelElement<DXD.ColorChange>
{
  /// <summary>
  /// Consider alpha values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorChange.UseAlpha))]
  public bool? UseAlpha
  {
    get => GetValueProperty<bool>(ref _UseAlpha, GetBackstageElement()?.UseAlpha);
    set => UpdateField(ref _UseAlpha, value);
  }

  private bool? _UseAlpha;

  /// <summary>
  /// Change color from.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorChange.ColorFrom))]
  public AnyColor? ColorFrom
  {
    get => GetProperty<AnyColor>(ref _ColorFrom, GetBackstageElement()?.ColorFrom);
    set => UpdateField(ref _ColorFrom, value);
  }

  private AnyColor? _ColorFrom;

  /// <summary>
  /// Change color to.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorChange.ColorTo))]
  public AnyColor? ColorTo
  {
    get => GetProperty<AnyColor>(ref _ColorTo, GetBackstageElement()?.ColorTo);
    set => UpdateField(ref _ColorTo, value);
  }

  private AnyColor? _ColorTo;
}