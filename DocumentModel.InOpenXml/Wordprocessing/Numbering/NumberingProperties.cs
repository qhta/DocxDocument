namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the numbering properties for a paragraph or list item in a WordprocessingML document.
/// This class provides properties for referencing numbering levels, numbering definition instances, previous numbering changes, and inserted numbering properties, enabling advanced list and outline numbering management and revision tracking.
/// </summary>
[OpenXmlType(typeof(DXW.NumberingProperties))]
[DataContract]
[XmlRoot("NumberingProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class NumberingProperties: ModelElement<DXW.NumberingProperties>
{
  /// <summary>
  /// Reference to the numbering level applied to the paragraph or list item.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.NumberingProperties.NumberingLevelReference))]
  public NumLevel? NumberingLevelReference
  {
    get => GetValueProperty<NumLevel>(ref _NumberingLevelReference, GetBackstageElement()?.NumberingLevelReference);
    set => UpdateField(ref _NumberingLevelReference, value);
  }

  private NumLevel? _NumberingLevelReference;

  /// <summary>
  /// Reference to the numbering definition instance used for the paragraph or list item.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.NumberingProperties.NumberingId))]
  public Int32? NumberingId
  {
    get => GetValueProperty<int>(ref _NumberingId, GetBackstageElement()?.NumberingId);
    set => UpdateField(ref _NumberingId, value);
  }

  private Int32? _NumberingId;

  /// <summary>
  /// Previous paragraph numbering properties, enabling tracking and management of numbering revisions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.NumberingProperties.NumberingChange))]
  public NumberingChange? NumberingChange
  {
    get => GetProperty<NumberingChange>(ref _NumberingChange, GetBackstageElement()?.NumberingChange);
    set => UpdateField(ref _NumberingChange, value);
  }

  private NumberingChange? _NumberingChange;

  /// <summary>
  /// Inserted numbering properties, used to track newly added numbering information as part of revisions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.NumberingProperties.Inserted))]
  public Inserted? Inserted
  {
    get => GetProperty<Inserted>(ref _Inserted, GetBackstageElement()?.Inserted);
    set => UpdateField(ref _Inserted, value);
  }

  private Inserted? _Inserted;
}