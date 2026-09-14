namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha replace effect, which sets the alpha channel of an image or shape to a specified value.
/// </summary>
[OpenXmlType(typeof(DXD.AlphaReplace))]
[DataContract]
[XmlRoot("AlphaReplace", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class AlphaReplace : ModelElement<DXD.AlphaReplace>
{
  /// <summary>
  /// Alpha value to be applied, replacing the existing alpha channel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaReplace.Alpha))]
  public Int32? Alpha
  {
    get => GetProperty<int>(ref _Alpha, GetBackstageObject()?.Alpha);
    set => SetProperty(ref _Alpha, value);
  }
  private Int32? _Alpha;
}