namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a cell-level structured document tag in a Wordprocessing document.
/// This class provides properties for SDT configuration and end character formatting, enabling advanced management and customization of structured document tags for table cells.
/// </summary>
[OpenXmlType(typeof(DXW.SdtCell))]
[DataContract]
[XmlRoot("SdtCell", Namespace = "DocumentModel.Wordprocessing")]
public partial class SdtCell: ModelElement<DXW.SdtCell>, IChildItem<TableRow>, ISdtCellContent
{
  /// <summary>
  /// Specifies the set of properties applied to this structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtCell.SdtProperties))]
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
  [OpenXmlProperty(nameof(DXW.SdtCell.SdtEndCharProperties))]
  public SdtEndCharProperties? SdtEndCharProperties
  {
    get => GetProperty<SdtEndCharProperties>(ref _SdtEndCharProperties, GetBackstageObject()?.SdtEndCharProperties);
    set => SetProperty(ref _SdtEndCharProperties, value);
  }
  private SdtEndCharProperties? _SdtEndCharProperties;
}