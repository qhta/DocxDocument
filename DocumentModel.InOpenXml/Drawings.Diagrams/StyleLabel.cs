namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   GroupStyle Label.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Scene3D</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.Shape3D</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.Style</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.TextProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.StyleLabel))]
[DataContract]
[XmlRoot("StyleLabel", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(StyleDefinition))]
public partial class StyleLabel: ModelElement<DXDD.StyleLabel>
{
  /// <summary>
  ///   GroupStyle Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   3-D Scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Scene3D))]
  public Scene3D? Scene3D
  {
    get => GetProperty<Scene3D>(ref _Scene3D, GetBackstageObject()?.Scene3D);
    set => SetProperty(ref _Scene3D, value);
  }
  private Scene3D? _Scene3D;

  /// <summary>
  ///   3-D Shape Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Shape3D))]
  public Shape3D? Shape3D
  {
    get => GetProperty<Shape3D>(ref _Shape3D, GetBackstageObject()?.Shape3D);
    set => SetProperty(ref _Shape3D, value);
  }
  private Shape3D? _Shape3D;

  /// <summary>
  ///   Text Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetProperty<TextProperties>(ref _TextProperties, GetBackstageObject()?.TextProperties);
    set => SetProperty(ref _TextProperties, value);
  }
  private TextProperties? _TextProperties;

  /// <summary>
  ///   Shape GroupStyle.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.Style))]
  public Style? Style
  {
    get => GetProperty<Style>(ref _Style, GetBackstageObject()?.Style);
    set => SetProperty(ref _Style, value);
  }
  private Style? _Style;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.StyleLabel.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
