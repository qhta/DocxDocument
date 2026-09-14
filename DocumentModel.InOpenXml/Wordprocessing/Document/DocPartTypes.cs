namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents entry types for a glossary document entry (DocPart) in a WordprocessingML document.
/// This class provides properties for specifying whether the entry is of all types and for defining a specific document part type, enabling advanced classification and filtering of building blocks, autotext, and other reusable document content.
/// </summary>
[OpenXmlType(typeof(DXW.DocPartTypes))]
[DataContract]
[XmlRoot("DocPartTypes", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocPartProperties))]
public partial class DocPartTypes: ValueCollection<DocPartType, DXW.DocPartTypes, DXW.DocPartType>
{
  /// <summary>
  /// Indicates whether the entry is of all types.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocPartTypes.All))]
  public bool? All
  {
    get => GetProperty<bool>(ref _All, GetBackstageObject(), "All");
    set => SetProperty(ref _All, value);
  }
  private bool? _All;
}