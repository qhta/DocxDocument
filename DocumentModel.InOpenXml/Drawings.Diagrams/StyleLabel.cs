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
    get => _Name ??= GetObjectProperty<string>(GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  ///   3-D Scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Scene3D))]
  public Scene3D? Scene3D
  {
    get => _Scene3D ??= (Scene3D?)GetProperty<Scene3D?>(GetBackstageElement()?.Scene3D);
    set => UpdateField(ref _Scene3D, value, nameof(Scene3D));
  }

  private Scene3D? _Scene3D;

  /// <summary>
  ///   3-D Shape Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Shape3D))]
  public Shape3D? Shape3D
  {
    get => _Shape3D ??= (Shape3D?)GetProperty<Shape3D?>(GetBackstageElement()?.Shape3D);
    set => UpdateField(ref _Shape3D, value, nameof(Shape3D));
  }

  private Shape3D? _Shape3D;

  /// <summary>
  ///   Text Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.TextProperties))]
  public TextProperties? TextProperties
  {
    get => _TextProperties ??= (TextProperties?)GetProperty<TextProperties?>(GetBackstageElement()?.TextProperties);
    set => UpdateField(ref _TextProperties, value, nameof(TextProperties));
  }

  private TextProperties? _TextProperties;

  /// <summary>
  ///   Shape GroupStyle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Style))]
  public Style? Style
  {
    get => _Style ??= (Style?)GetProperty<Style?>(GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value, nameof(Style));
  }

  private Style? _Style;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}