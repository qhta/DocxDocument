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
    get => _Markup ?? (bool?)GetProperty<bool?>(GetBackstageElement()?.Markup); 
    set => UpdateField(ref _Markup, value, nameof(Markup));
  }
  private bool? _Markup;

  /// <summary>
  /// Display comments in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RevisionView.Comments))]
  public bool? Comments 
  { 
    get => _Comments ?? (bool?)GetProperty<bool?>(GetBackstageElement()?.Comments); 
    set => UpdateField(ref _Comments, value, nameof(Comments));
  }
  private bool? _Comments;

  /// <summary>
  /// Display content revisions in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RevisionView.DisplayRevision))]
  public bool? DisplayRevision
  {
    get => _DisplayRevision ?? (bool?)GetProperty<bool?>(GetBackstageElement()?.DisplayRevision);
    set => UpdateField(ref _DisplayRevision, value, nameof(DisplayRevision));
  }
  private bool? _DisplayRevision;

  /// <summary>
  /// Display formatting revisions in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RevisionView.Formatting))]
  public bool? Formatting
  {
    get => _Formatting ?? (bool?)GetProperty<bool?>(GetBackstageElement()?.Formatting);
    set => UpdateField(ref _Formatting, value, nameof(Formatting));
  }
  private bool? _Formatting;

  /// <summary>
  /// Display ink annotations in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RevisionView.InkAnnotations))]
  public bool? InkAnnotations 
  {
    get => _InkAnnotations ?? (bool?)GetProperty<bool?>(GetBackstageElement()?.InkAnnotations);
    set => UpdateField(ref _InkAnnotations, value, nameof(InkAnnotations));
  }
  private bool? _InkAnnotations;
}
