namespace DocumentModel.Drawings;

/// <summary>
///   Represents a text run, including character properties and the text string.
/// </summary>
[OpenXmlType(typeof(DXD.Run))]
[DataContract]
[XmlRoot("Run", Namespace = "DocumentModel.Drawings")]
public partial class Run: ModelElement<DXD.Run>
{
  /// <summary>
  ///   Character properties applied to the text run.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Run.RunProperties))]
  public RunProperties? RunProperties
  {
    get => _RunProperties ??= (RunProperties?)GetProperty<RunProperties?>(GetBackstageElement()?.RunProperties);
    set => UpdateField(ref _RunProperties, value, nameof(RunProperties));
  }

  private RunProperties? _RunProperties;

  /// <summary>
  ///   Text string content of the run.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Run.Text))]
  public string? Text
  {
    get => _Text ??= (string?)GetProperty<string?>(GetBackstageElement()?.Text);
    set => UpdateField(ref _Text, value, nameof(Text));
  }

  private string? _Text;
}