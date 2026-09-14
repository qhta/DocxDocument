namespace DocumentModel.Drawings;

/// <summary>
/// Color change effect for drawing elements.
/// </summary>
[OpenXmlType(typeof(DXD.ColorChange))]
[DataContract]
[XmlRoot("ColorChange", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class ColorChange: ModelElement<DXD.ColorChange>
{
  /// <summary>
  /// Consider alpha values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorChange.UseAlpha))]
  public bool? UseAlpha
  {
    get => GetProperty<bool>(ref _UseAlpha, GetBackstageObject()?.UseAlpha);
    set => SetProperty(ref _UseAlpha, value);
  }
  private bool? _UseAlpha;

  /// <summary>
  /// Change color from.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorChange.ColorFrom))]
  public AnyColor? ColorFrom
  {
    get => GetProperty<AnyColor>(ref _ColorFrom, GetBackstageObject()?.ColorFrom);
    set => SetProperty(ref _ColorFrom, value);
  }
  private AnyColor? _ColorFrom;

  /// <summary>
  /// Change color to.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ColorChange.ColorTo))]
  public AnyColor? ColorTo
  {
    get => GetProperty<AnyColor>(ref _ColorTo, GetBackstageObject()?.ColorTo);
    set => SetProperty(ref _ColorTo, value);
  }
  private AnyColor? _ColorTo;
}