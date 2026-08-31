namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha modulation effect with a fixed amount, used to adjust the transparency of an image or shape.
/// </summary>
[OpenXmlType(typeof(DXD.AlphaModulationFixed))]
[DataContract]
[XmlRoot("AlphaModulationFixed", Namespace = "DocumentModel.Drawings")]
public partial class AlphaModulationFixed : ModelElement<DXD.AlphaModulationFixed>
{
  /// <summary>
  /// Fixed amount by which the alpha channel is modulated.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaModulationFixed.Amount))]
  public Int32? Amount
  {
    get => _Amount ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Amount);
    set => UpdateField(ref _Amount, value, nameof(Amount));
  }
  private Int32? _Amount;
}