namespace DocumentModel.Drawings;
/// <summary>
/// Represents a text line break within a drawing, optionally including run properties for the break.
/// </summary>
[OpenXmlType(typeof(DXW.Break))]
[DataContract]
[XmlRoot("Break", Namespace = "DocumentModel.Drawings")]
public partial class Break : ModelElement<DXD.Break>
{
  /// <summary>
  /// Text run properties applied to the break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunProperties))]
  public RunProperties? RunProperties
  {
    get => GetElement<RunProperties?, DXW.RunProperties>(ref _RunProperties, GetBackstageElement());
    set => UpdateField(ref _RunProperties, value);
  }
  private RunProperties? _RunProperties;
}