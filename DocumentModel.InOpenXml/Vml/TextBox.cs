namespace DocumentModel.Vml;

/// <summary>
/// Represents a VML text box element with styling and content properties.
/// </summary>
[OpenXmlType(typeof(DXV.TextBox))]
[DataContract]
[XmlRoot("TextBox", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeDefaults))]
[ChildOf(typeof(ShapeType))]
[DirectAccess]
public partial class TextBox: ModelElement<DXV.TextBox>
{
  /// <summary>
  /// Unique identifier for the text box.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextBox.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// CSS-style string specifying shape styling properties for the text box.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextBox.Style))]
  public string? Style
  {
    get => GetProperty(ref _Style, GetBackstageObject()?.Style);
    set => SetProperty(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  /// Inset margin values for the text box content.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextBox.Inset))]
  public string? Inset
  {
    get => GetProperty(ref _Inset, GetBackstageObject()?.Inset);
    set => SetProperty(ref _Inset, value);
  }
  private string? _Inset;

  /// <summary>
  /// Indicates whether single-click selection is enabled for the text box.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextBox.SingleClick))]
  public bool? SingleClick
  {
    get => GetProperty(ref _SingleClick, GetBackstageObject()?.SingleClick);
    set => SetProperty(ref _SingleClick, value);
  }
  private bool? _SingleClick;

  /// <summary>
  /// Content of the text box, including paragraphs and runs.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TextBoxContent))]
  public DMW.TextBoxContent? TextBoxContent
  {
    get => GetElement(ref _TextBoxContent, GetBackstageObject(), typeof(DXW.TextBoxContent));
    set => SetProperty(ref _TextBoxContent, value);
  }
  private DMW.TextBoxContent? _TextBoxContent;

  ///// <summary>
  ///// Updates the content of the text box element with the current TextBoxContent.
  ///// </summary>
  ///// <param name="element">The OpenXmlElement representing the text box.</param>
  //public void UpdateContent(DX.OpenXmlElement element)
  //{
  //  if (TextBoxContent is not null && element is DXV.TextBox textBoxElement)
  //  {
  //    textBoxElement.InnerXml = TextBoxContent.ToString() ?? string.Empty;
  //  }
  //}

  ///// <summary>
  ///// Loads the content of the text box element into the TextBoxContent property.
  ///// </summary>
  ///// <param name="element">The OpenXmlElement representing the text box.</param>
  //public void LoadContent(DX.OpenXmlElement element)
  //{
  //  if (element is DXV.TextBox textBoxElement)
  //  {
  //    TextBoxContent = TextBoxContent.Parse(textBoxElement.InnerXml);
  //  }
  //}
}
