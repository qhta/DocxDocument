namespace DocumentModel.Drawings;

/// <summary>
/// Represents an audio CD time type, specifying the track number and time position on an audio CD.
/// </summary>
[OpenXmlType(typeof(DXD.AudioCDTimeType))]
[DataContract]
[XmlRoot("AudioCDTimeType", Namespace = "DocumentModel.Drawings")]
public partial class AudioCDTimeType: ModelElement<DXD.AudioCDTimeType>
{
  /// <summary>
  /// Track number on the audio CD.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AudioCDTimeType.Track))]
  public Byte? Track
  {
    get => _Track ??= (Byte?)GetProperty<Byte?>(GetBackstageElement()?.Track);
    set => UpdateField(ref _Track, value, nameof(Track));
  }

  private Byte? _Track;

  /// <summary>
  /// Time position on the audio CD, typically in milliseconds or frames.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AudioCDTimeType.Time))]
  public UInt32? Time
  {
    get => _Time ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Time);
    set => UpdateField(ref _Time, value, nameof(Time));
  }

  private UInt32? _Time;
}