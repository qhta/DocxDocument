namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a single column definition in a section of a Wordprocessing document.
/// This class provides properties for column width and spacing before the following column, enabling advanced configuration of multi-column layouts within document sections.
/// </summary>
[OpenXmlType(typeof(DXW.Column))]
[DataContract]
[XmlRoot("TextColumn", Namespace = "DocumentModel.Wordprocessing")]
public partial class TextColumn: ModelElement<DXW.Column>
{
  /// <summary>
  /// Column width, specifying the width of the column.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Column.Width))]
  public string? Width
  {
    get => GetStringProperty(ref _Width, GetBackstageElement()?.Width);
    set => UpdateStringField(ref _Width, value);
  }

  private string? _Width;

  /// <summary>
  /// Space before the following column, specifying the spacing between columns.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Column.Space))]
  public string? Space
  {
    get => GetStringProperty(ref _Space, GetBackstageElement()?.Space);
    set => UpdateStringField(ref _Space, value);
  }

  private string? _Space;
}