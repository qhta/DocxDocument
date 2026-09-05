namespace DocumentModel.Vml;

/// <summary>
/// Represents a VML text box element with styling and content properties.
/// </summary>
[OpenXmlType(typeof(DXV.TextBox))]
[DataContract]
[XmlRoot("TextBox", Namespace = "DocumentModel.Vml")]
public partial class TextBox: ModelElement<DXV.TextBox>
{
  /// <summary>
  /// Unique identifier for the text box.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextBox.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  /// CSS-style string specifying shape styling properties for the text box.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextBox.Style))]
  public string? Style
  {
    get => GetStringProperty(ref _Style, GetBackstageElement()?.Style);
    set => UpdateStringField(ref _Style, value);
  }

  private string? _Style;

  /// <summary>
  /// Inset margin values for the text box content.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextBox.Inset))]
  public string? Inset
  {
    get => GetStringProperty(ref _Inset, GetBackstageElement()?.Inset);
    set => UpdateStringField(ref _Inset, value);
  }

  private string? _Inset;

  /// <summary>
  /// Indicates whether single-click selection is enabled for the text box.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextBox.SingleClick))]
  public bool? SingleClick
  {
    get => GetValueProperty<bool>(ref _SingleClick, GetBackstageElement()?.SingleClick);
    set => UpdateField(ref _SingleClick, value);
  }

  private bool? _SingleClick;

  /// <summary>
  /// Content of the text box, including paragraphs and runs.
  /// </summary>
  [XmlIgnore]
  [OpenXmlUpdateData(nameof(UpdateContent))]
  [OpenXmlLoadData(nameof(LoadContent))]
  public TextBoxContent? TextBoxContent
  {
    get => _TextBoxContent;
    set => UpdateField(ref _TextBoxContent, value);
  }

  private TextBoxContent? _TextBoxContent;

  /// <summary>
  /// Updates the content of the text box element with the current TextBoxContent.
  /// </summary>
  /// <param name="element">The OpenXmlElement representing the text box.</param>
  public void UpdateContent(DX.OpenXmlElement element)
  {
    if (TextBoxContent is not null && element is DXV.TextBox textBoxElement)
    {
      textBoxElement.InnerXml = TextBoxContent.ToString() ?? string.Empty;
    }
  }

  /// <summary>
  /// Loads the content of the text box element into the TextBoxContent property.
  /// </summary>
  /// <param name="element">The OpenXmlElement representing the text box.</param>
  public void LoadContent(DX.OpenXmlElement element)
  {
    if (element is DXV.TextBox textBoxElement)
    {
      TextBoxContent = TextBoxContent.Parse(textBoxElement.InnerXml);
    }
  }
}