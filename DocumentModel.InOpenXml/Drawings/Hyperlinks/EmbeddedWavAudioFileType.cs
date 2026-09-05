namespace DocumentModel.Drawings;

/// <summary>
///   Represents an embedded WAV audio file in a drawing object.
/// </summary>
[OpenXmlType(typeof(DXD.EmbeddedWavAudioFileType))]
[DataContract]
[XmlRoot("EmbeddedWavAudioFileType", Namespace = "DocumentModel.Drawings")]
public partial class EmbeddedWavAudioFileType: ModelElement<DXD.EmbeddedWavAudioFileType>
{
  /// <summary>
  ///   Relationship ID that references the embedded audio file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EmbeddedWavAudioFileType.Embed))]
  public string? Embed
  {
    get => GetStringProperty(ref _Embed, GetBackstageElement()?.Embed);
    set => UpdateStringField(ref _Embed, value);
  }

  private string? _Embed;

  /// <summary>
  ///   Name of the sound.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EmbeddedWavAudioFileType.Name))]
  public string? Name
  {
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }

  private string? _Name;

  /// <summary>
  ///   Determines whether it is a recognized Built-In Sound.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EmbeddedWavAudioFileType.BuiltIn))]
  public bool? BuiltIn
  {
    get => GetValueProperty<bool>(ref _BuiltIn, GetBackstageElement()?.BuiltIn);
    set => UpdateField(ref _BuiltIn, value);
  }

  private bool? _BuiltIn;
}