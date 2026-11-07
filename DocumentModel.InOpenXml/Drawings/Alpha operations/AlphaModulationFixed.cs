namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha modulation effect with a fixed amount, used to adjust the transparency of an image or shape.
/// It applies a blanket opacity scale across an entire image block or complex shape stack. It is treated as an image filter.
/// </summary>
[OpenXmlType(typeof(DXD.AlphaModulationFixed))]
[DataContract]
[XmlRoot("AlphaModulationFixed", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class AlphaModulationFixed : Effect<DXD.AlphaModulationFixed>
{
  /// <summary>
  /// Fixed amount by which the alpha channel is modulated.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaModulationFixed.Amount))]
  public Percentage? Amount
  {
    get => GetProperty(ref _Amount);
    set => SetProperty(ref _Amount, value);
  }
  private Percentage? _Amount;
}
