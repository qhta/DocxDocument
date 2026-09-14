namespace DocumentModel.Drawings;

/// <summary>
///   Represents a text run, including character properties and the text string.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.RunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Run))]
[DataContract]
[XmlRoot("Run", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Paragraph))]
public partial class Run: ModelElement<DXD.Run>
{
  /// <summary>
  ///   Character properties applied to the text run.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Run.RunProperties))]
  public RunProperties? RunProperties
  {
    get => GetProperty<RunProperties>(ref _RunProperties, GetBackstageObject()?.RunProperties);
    set => SetProperty(ref _RunProperties, value);
  }
  private RunProperties? _RunProperties;

  /// <summary>
  ///   Text string content of the run.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Run.Text))]
  public string? Text
  {
    get => GetProperty(ref _Text, GetBackstageObject()?.Text);
    set => SetProperty(ref _Text, value);
  }
  private string? _Text;
}
