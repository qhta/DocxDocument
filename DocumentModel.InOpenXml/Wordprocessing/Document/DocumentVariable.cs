namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a document variable with a name and a string value in a WordprocessingML document.
/// This class extends <see cref = "CollectionItem"/> and provides properties for the variable name and value, enabling advanced storage and retrieval of custom metadata or automation variables within the document.
/// </summary>
[OpenXmlType(typeof(DXW.DocumentVariable))]
[DataContract]
[XmlRoot("DocumentVariable", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentVariables))]
public partial class DocumentVariable: ModelElement<DXW.DocumentVariable>
{
  /// <summary>
  /// Name of the document variable, specifying the unique identifier for the variable.
  /// </summary>
  [XmlAttribute]
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentVariable.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Value of the document variable, specified as a string.
  /// </summary>
  [XmlAttribute]
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentVariable.Val))]
  public string? Value
  {
    get => GetProperty(ref _value, GetBackstageObject()?.Val);
    set => SetProperty(ref _value, value);
  }
  private string? _value;
}