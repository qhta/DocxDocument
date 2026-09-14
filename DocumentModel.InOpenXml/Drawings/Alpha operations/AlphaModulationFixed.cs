namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha modulation effect with a fixed amount, used to adjust the transparency of an image or shape.
/// </summary>
[OpenXmlType(typeof(DXD.AlphaModulationFixed))]
[DataContract]
[XmlRoot("AlphaModulationFixed", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class AlphaModulationFixed : ModelElement<DXD.AlphaModulationFixed>
{
  /// <summary>
  /// Fixed amount by which the alpha channel is modulated.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaModulationFixed.Amount))]
  public Int32? Amount
  {
    get => GetProperty<int>(ref _Amount, GetBackstageObject()?.Amount);
    set => SetProperty(ref _Amount, value);
  }
  private Int32? _Amount;
}