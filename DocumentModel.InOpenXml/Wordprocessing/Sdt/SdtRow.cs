namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the presence of a structured document tag around a single table row.
/// This class represents a collection of structured document tag row content and provides properties for tag configuration and end character formatting, enabling advanced handling of structured document tags for table rows.
/// </summary>
[OpenXmlType(typeof(DXW.SdtRow))]
[DataContract]
[XmlRoot("SdtRow", Namespace = "DocumentModel.Wordprocessing")]
public partial class SdtRow: ModelElement<DXW.SdtRow>, IChildItem<Table>, ISdtRowContent
{
  /// <summary>
  /// Specifies the set of properties applied to this structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtRow.SdtProperties))]
  public SdtProperties? SdtProperties
  {
    get => GetProperty<SdtProperties>(ref _SdtProperties, GetBackstageObject()?.SdtProperties);
    set => SetProperty(ref _SdtProperties, value);
  }
  private SdtProperties? _SdtProperties;

  /// <summary>
  /// Specifies the properties applied to the physical character that delimits the end of a structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtRow.SdtEndCharProperties))]
  public SdtEndCharProperties? SdtEndCharProperties
  {
    get => GetProperty<SdtEndCharProperties>(ref _SdtEndCharProperties, GetBackstageObject()?.SdtEndCharProperties);
    set => SetProperty(ref _SdtEndCharProperties, value);
  }
  private SdtEndCharProperties? _SdtEndCharProperties;
}