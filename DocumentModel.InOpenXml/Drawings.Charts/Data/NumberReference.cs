namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a reference to numeric values for a chart, including formula, numbering cache, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.NumberReference))]
[DataContract]
[XmlRoot("NumberReference", Namespace = "DocumentModel.Drawings.Charts")]
public partial class NumberReference: ModelElement<DXDC.NumberReference>
{
  /// <summary>
  ///   Formula used to reference the numeric values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberReference.Formula))]
  public string? Formula
  {
    get => _Formula ??= GetStringProperty(GetBackstageElement()?.Formula);
    set => UpdateStringField(ref _Formula, value, nameof(Formula));
  }

  private string? _Formula;

  /// <summary>
  ///   Numbering cache containing the referenced numeric values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberReference.NumberingCache))]
  public NumberingCache? NumberingCache
  {
    get => GetProperty<NumberingCache>(ref _NumberingCache, GetBackstageElement()?.NumberingCache);
    set => UpdateField(ref _NumberingCache, value, nameof(NumberingCache));
  }

  private NumberingCache? _NumberingCache;

  /// <summary>
  ///   Extension list for additional number reference properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumRefExtensionList))]
  public NumRefExtension? NumRefExtension
  {
    get => GetElement<NumRefExtension, DXDC.NumRefExtensionList>(ref _NumRefExtension, GetBackstageElement());
    set => UpdateField(ref _NumRefExtension, value, nameof(NumRefExtension));
  }

  private NumRefExtension? _NumRefExtension;
}