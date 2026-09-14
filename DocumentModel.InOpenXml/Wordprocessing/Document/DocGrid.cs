namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the document grid settings for a section in a WordprocessingML document.
/// This class extends <see cref = "SectionPropertiesContent"/> and provides properties for grid type, line pitch, and character pitch, enabling advanced control over text layout, alignment, and grid-based formatting in East Asian and other grid-based document scenarios.
/// </summary>
[OpenXmlType(typeof(DXW.DocGrid))]
[DataContract]
[XmlRoot("DocGrid", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(PreviousSectionProperties))]
[ChildOf(typeof(SectionProperties))]
public partial class DocGrid: ModelElement<DXW.DocGrid>, ISectionPropertiesContent
{
  /// <summary>
  /// Document grid type, specifying the kind of grid used for text layout (e.g., none, lines, lines and characters, snap to characters).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocGrid.Type))]
  public DocGridType? Type
  {
    get => GetProperty<DocGridType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private DocGridType? _Type;

  /// <summary>
  /// Distance pitch for the document grid, specifying the vertical spacing between grid lines in twips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocGrid.LinePitch))]
  public Twips? LinePitch
  {
    get => GetProperty<Twips>(ref _LinePitch, GetBackstageObject()?.LinePitch);
    set => SetProperty(ref _LinePitch, value);
  }
  private Twips? _LinePitch;

  /// <summary>
  /// Character pitch for the document grid, specifying the horizontal spacing between grid characters in twips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocGrid.CharacterSpace))]
  public Twips? CharacterSpace
  {
    get => GetProperty<Twips>(ref _CharacterSpace, GetBackstageObject()?.CharacterSpace);
    set => SetProperty(ref _CharacterSpace, value);
  }
  private Twips? _CharacterSpace;
}