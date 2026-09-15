namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the end character properties for a structured document tag (SDT) in a Wordprocessing document.
/// This class provides a property for configuring run properties applied to the end character, enabling advanced formatting and appearance control for SDT delimiters.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RunProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableStyleRunProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.SdtEndCharProperties))]
[DataContract]
[XmlRoot("SdtEndCharProperties", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(SdtBlock))]
[ChildOf(typeof(SdtCell))]
[ChildOf(typeof(SdtRow))]
[ChildOf(typeof(SdtRun))]
[ChildOf(typeof(SdtRunRuby))]
public class SdtEndCharProperties : ModelElement<DXW.SdtEndCharProperties>
{
  /// <summary>
  /// Gets or sets the run properties applied to the end character of the structured document tag (SDT).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunProperties))]
  public RunProperties? RunProperties
  {
    get => GetElement<RunProperties, DXW.RunProperties>(ref _RunProperties, GetBackstageObject());
    set => SetProperty(ref _RunProperties, value);
  }

  private RunProperties? _RunProperties;
}
