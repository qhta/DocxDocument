namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a custom XSL transform to use when saving a WordprocessingML document as an XML file.
/// This class extends <see cref = "ExternalFile"/> and provides a property for the local identifier of the XSL transform, enabling advanced customization of XML output through user-defined transformations.
/// </summary>
[OpenXmlType(typeof(DXW.SaveThroughXslt))]
[DataContract]
[XmlRoot("SaveThroughXslt", Namespace = "DocumentModel.Wordprocessing")]
public partial class SaveThroughXslt: ModelElement<DXW.SaveThroughXslt>
{
  /// <summary>
  /// Local identifier for the XSL transform, specifying the unique solution or transform to apply.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SaveThroughXslt.SolutionId))]
  public string? SolutionId
  {
    get => _SolutionId ??= (string?)GetProperty<string?>(GetBackstageElement()?.SolutionId);
    set => UpdateField(ref _SolutionId, value, nameof(SolutionId));
  }

  private string? _SolutionId;
}