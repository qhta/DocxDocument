namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the visibility settings for annotation types in a Wordprocessing document.
/// This class provides properties for controlling the display of markup areas, comments, content revisions, formatting revisions, and ink annotations, enabling advanced configuration of revision and annotation visibility.
/// </summary>
[DataContract]
[XmlRoot("RevisionView", Namespace = "DocumentModel.Wordprocessing")]
public partial class RevisionView : ModelElement<DXW.RevisionView>
{
  /// <summary>
  /// Display visual indicator of the markup area.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RevisionView.Markup))]
  public bool? Markup 
  { 
    get => GetValueProperty<bool>(ref _Markup, GetBackstageElement()?.Markup); 
    set => UpdateField(ref _Markup, value);
  }
  private bool? _Markup;

  /// <summary>
  /// Display comments in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RevisionView.Comments))]
  public bool? Comments 
  { 
    get => GetValueProperty<bool>(ref _Comments, GetBackstageElement()?.Comments); 
    set => UpdateField(ref _Comments, value);
  }
  private bool? _Comments;

  /// <summary>
  /// Display content revisions in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RevisionView.DisplayRevision))]
  public bool? DisplayRevision
  {
    get => GetValueProperty<bool>(ref _DisplayRevision, GetBackstageElement()?.DisplayRevision);
    set => UpdateField(ref _DisplayRevision, value);
  }
  private bool? _DisplayRevision;

  /// <summary>
  /// Display formatting revisions in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RevisionView.Formatting))]
  public bool? Formatting
  {
    get => GetValueProperty<bool>(ref _Formatting, GetBackstageElement()?.Formatting);
    set => UpdateField(ref _Formatting, value);
  }
  private bool? _Formatting;

  /// <summary>
  /// Display ink annotations in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RevisionView.InkAnnotations))]
  public bool? InkAnnotations 
  {
    get => GetValueProperty<bool>(ref _InkAnnotations, GetBackstageElement()?.InkAnnotations);
    set => UpdateField(ref _InkAnnotations, value);
  }
  private bool? _InkAnnotations;
}
