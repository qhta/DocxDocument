namespace DocumentModel.Drawings;
/// <summary>
/// Represents a text line break within a drawing, optionally including run properties for the break.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.RunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Break))]
[DataContract]
[XmlRoot("Break", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Paragraph))]
public partial class Break : ModelElement<DXD.Break>
{
  /// <summary>
  /// Text run properties applied to the break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunProperties))]
  public RunProperties? RunProperties
  {
    get => GetElement<RunProperties?, DXW.RunProperties>(ref _RunProperties, GetBackstageObject());
    set => SetProperty(ref _RunProperties, value);
  }
  private RunProperties? _RunProperties;
}
