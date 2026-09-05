namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   GroupStyle Label.
/// </summary>
[OpenXmlType(typeof(DXDD.StyleLabel))]
[DataContract]
[XmlRoot("StyleLabel", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class StyleLabel: ModelElement<DXDD.StyleLabel>
{
  /// <summary>
  ///   GroupStyle Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Name))]
  public string? Name
  {
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }

  private string? _Name;

  /// <summary>
  ///   3-D Scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Scene3D))]
  public Scene3D? Scene3D
  {
    get => GetProperty<Scene3D>(ref _Scene3D, GetBackstageElement()?.Scene3D);
    set => UpdateField(ref _Scene3D, value);
  }

  private Scene3D? _Scene3D;

  /// <summary>
  ///   3-D Shape Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Shape3D))]
  public Shape3D? Shape3D
  {
    get => GetProperty<Shape3D>(ref _Shape3D, GetBackstageElement()?.Shape3D);
    set => UpdateField(ref _Shape3D, value);
  }

  private Shape3D? _Shape3D;

  /// <summary>
  ///   Text Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetProperty<TextProperties>(ref _TextProperties, GetBackstageElement()?.TextProperties);
    set => UpdateField(ref _TextProperties, value);
  }

  private TextProperties? _TextProperties;

  /// <summary>
  ///   Shape GroupStyle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Style))]
  public Style? Style
  {
    get => GetProperty<Style>(ref _Style, GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value);
  }

  private Style? _Style;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}