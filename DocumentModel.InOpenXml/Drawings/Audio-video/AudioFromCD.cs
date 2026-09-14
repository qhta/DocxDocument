namespace DocumentModel.Drawings;

/// <summary>
/// Represents audio sourced from a CD, including start and end times and optional extension data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.AudioFromCD))]
[DataContract]
[XmlRoot("AudioFromCD", Namespace = "DocumentModel.Drawings")]
public partial class AudioFromCD: ModelElement<DXD.AudioFromCD>
{
  /// <summary>
  /// Start time of the audio segment from the CD.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AudioFromCD.StartTime))]
  public AudioCDTimeType? StartTime
  {
    get => GetProperty<AudioCDTimeType>(ref _StartTime, GetBackstageObject()?.StartTime);
    set => SetProperty(ref _StartTime, value);
  }
  private AudioCDTimeType? _StartTime;

  /// <summary>
  /// End time of the audio segment from the CD.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AudioFromCD.EndTime))]
  public AudioCDTimeType? EndTime
  {
    get => GetProperty<AudioCDTimeType>(ref _EndTime, GetBackstageObject()?.EndTime);
    set => SetProperty(ref _EndTime, value);
  }
  private AudioCDTimeType? _EndTime;
}
