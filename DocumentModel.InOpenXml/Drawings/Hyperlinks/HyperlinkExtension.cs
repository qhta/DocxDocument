namespace DocumentModel.Drawings;
/// <summary>
///   Represents an extension for hyperlink formatting in a drawing object, specifying additional hyperlink properties such as UriString and color.
/// </summary>
[OpenXmlType(typeof(DXD.HyperlinkExtension))]
[DataContract]
[XmlRoot("HyperlinkExtension", Namespace = "DocumentModel.Drawings")]
public partial class HyperlinkExtension : ModelElement<DXD.HyperlinkExtension>
{
  /// <summary>
  ///   Color type for the hyperlink.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorType))]
  public HyperlinkColor? HyperlinkColor
  {
    get => GetElement<HyperlinkColor?, DXD.ColorType>(ref _HyperlinkColor, GetBackstageElement());
    set => SetProperty(ref _HyperlinkColor, value);
  }
  private HyperlinkColor? _HyperlinkColor;
}