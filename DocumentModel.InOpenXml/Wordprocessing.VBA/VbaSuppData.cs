namespace DocumentModel.Wordprocessing.VBA;

/// <summary>
/// Represents supplementary VBA data for a Wordprocessing document.
/// This class provides access to document events and additional macro data, enabling advanced automation and extensibility for VBA-enabled documents.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.VBA.DocEvents</description></item>
/// <item><description>DocumentModel.Wordprocessing.VBA.Mcds</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOW.VbaSuppData))]
[DataContract]
[XmlRoot("VbaSuppData", Namespace = "DocumentModel.Wordprocessing.VBA")]
public class VbaSuppData: ModelElement<DXOW.VbaSuppData>
{
  /// <summary>
  /// Document events associated with the VBA data, enabling event-driven automation and custom behaviors.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.VbaSuppData.DocEvents))]
  public DocEvents? DocEvents
  {
    get => GetProperty<DocEvents>(ref _DocEvents, GetBackstageObject()?.DocEvents);
    set => SetProperty(ref _DocEvents, value);
  }
  private DocEvents? _DocEvents;

  /// <summary>
  /// Additional macro data structures, providing extended information and configuration for VBA macros.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOW.VbaSuppData.Mcds))]
  public Mcds? Mcds
  {
    get => GetProperty<Mcds>(ref _Mcds, GetBackstageObject()?.Mcds);
    set => SetProperty(ref _Mcds, value);
  }
  private Mcds? _Mcds;
}
