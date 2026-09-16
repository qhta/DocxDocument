namespace DocumentModel.Wordprocessing;

/// <summary>
///   Numbering Definitions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.AbstractNumbering</description></item>
/// <item><description>DocumentModel.Wordprocessing.NumberingInstance</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Numbering))]
[DataContract]
[XmlRoot("Numbering", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
public sealed partial class Numbering: ModelElement<DXW.Numbering>
{
  /// <summary>
  /// Default constructor.
  /// </summary>
  public Numbering() { }

  /// <summary>
  /// Initializing constructor.
  /// </summary>
  /// <param name = "document">The document to attach to.</param>
  public Numbering(Document document): this()
  {
    if (document.WordprocessingDocument != null)
      AttachAndLoad(document.WordprocessingDocument);
  }

  /// <summary>
  /// Attach this instance to the specified wordprocessingDocument. Data is loaded from the wordprocessingDocument's Numberings part.
  /// </summary>
  /// <param name = "wordprocessingDocument">Document to attach to.</param>
  public override void AttachAndLoad(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    base.AttachAndLoad(wordprocessingDocument);
    var numbering = wordprocessingDocument.GetNumbering();
    SetBackstageObject(numbering, "AttachAndLoad");
    LoadBackstageData("AttachAndLoad");
  }

  /// <summary>
  /// Attach this instance to the specified document. Data is stored to the document's Numberings part.
  /// </summary>
  /// <param name = "wordprocessingDocument">Document to attach to.</param>
  public override void AttachAndUpdate(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    base.AttachAndUpdate(wordprocessingDocument);
    var numbering = wordprocessingDocument.GetNumbering();
    SetBackstageObject(numbering, "AttachAndUpdate");
    UpdateData(numbering, "AttachAndUpdate");
  }

  /// <summary>
  /// Specifies to a consumer the progress in the last attempt made by the application to remove unused abstract numbering
  /// definitions from a given document. If a legacy document is opened by a consumer, it can choose to remove abstract
  /// numbering definition which are 'orphaned' (have no associated numbering definition instances). This element is used
  /// by those consumers to indicate their progress (if not complete) in reviewing existing abstract numbering definitions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NumberingIdMacAtCleanup))]
  public int? LastRevAbstractNumbering
  {
    get => GetElement(ref _lastRevAbstractNumbering, GetBackstageObject(), typeof(DXW.NumberingIdMacAtCleanup));
    set => SetProperty(ref _lastRevAbstractNumbering, value);
  }
  private int? _lastRevAbstractNumbering;

  /// <summary>
  /// Collection of abstract numbering definitions
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXW.AbstractNum))]
  public AbstractNumberings AbstractNumberings
  {
    get => _AbstractNumberings ??= new AbstractNumberings(this);
    set => AbstractNumberings.CopyFrom(value);
  }
  private AbstractNumberings? _AbstractNumberings;

  /// <summary>
  /// Collection of numbering instances definitions
  /// </summary>
  [DataMember]
  [OpenXmlElementCollection(typeof(DXW.NumberingInstance))]
  public NumberingInstances NumberingInstances
  {
    get => _NumberingInstances ??= new NumberingInstances(this);
    set => NumberingInstances.CopyFrom(value);
  }
  private NumberingInstances? _NumberingInstances;

  //  /// <summary>
  //  /// Collection of numbering picture bullets
  //  /// </summary>
  //  public NumberingPictureBullets? NumberingPictureBullets
  //  {
  //    get => _NumberingPictureBullets;
  //    set => SetProperty(ref _NumberingPictureBullets, value);
  //  }
  //  private NumberingPictureBullets? _NumberingPictureBullets;
}
