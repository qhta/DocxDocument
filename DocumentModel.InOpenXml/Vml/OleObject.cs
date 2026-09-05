using DocumentModel.Wordprocessing;

namespace DocumentModel.Vml;

/// <summary>
///   Embedded OLE Object.
/// </summary>
[OpenXmlType(typeof(DXVO.OleObject))]
[DataContract]
[XmlRoot("OleObject", Namespace = "DocumentModel.Vml")]
public partial class OleObject: ModelElement<DXVO.OleObject>, IEmbeddedObjectContent
{
  /// <summary>
  ///   OLE Object Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.Type))]
  public OleType? Type
  {
    get => GetValueProperty<OleType>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private OleType? _Type;

  /// <summary>
  ///   OLE Object Application
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.ProgId))]
  public string? ProgId
  {
    get => GetStringProperty(ref _ProgId, GetBackstageElement()?.ProgId);
    set => UpdateStringField(ref _ProgId, value);
  }

  private string? _ProgId;

  /// <summary>
  ///   OLE Object Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.ShapeId))]
  public string? ShapeId
  {
    get => GetStringProperty(ref _ShapeId, GetBackstageElement()?.ShapeId);
    set => UpdateStringField(ref _ShapeId, value);
  }

  private string? _ShapeId;

  /// <summary>
  ///   OLE Object Representation
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.DrawAspect))]
  public OleDrawAspect? DrawAspect
  {
    get => GetValueProperty<OleDrawAspect>(ref _DrawAspect, GetBackstageElement()?.DrawAspect);
    set => UpdateField(ref _DrawAspect, value);
  }

  private OleDrawAspect? _DrawAspect;

  /// <summary>
  ///   OLE Object Unique ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.ObjectId))]
  public string? ObjectId
  {
    get => GetStringProperty(ref _ObjectId, GetBackstageElement()?.ObjectId);
    set => UpdateStringField(ref _ObjectId, value);
  }

  private string? _ObjectId;

  /// <summary>
  ///   Relationship
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   OLE Update Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.UpdateMode))]
  public OleUpdateMode? UpdateMode
  {
    get => GetValueProperty<OleUpdateMode>(ref _UpdateMode, GetBackstageElement()?.UpdateMode);
    set => UpdateField(ref _UpdateMode, value);
  }

  private OleUpdateMode? _UpdateMode;

  /// <summary>
  ///   Embedded Object Alternate Image Request.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.LinkType))]
  public string? LinkType
  {
    get => GetStringProperty(ref _LinkType, GetBackstageElement()?.LinkType);
    set => UpdateStringField(ref _LinkType, value);
  }

  private string? _LinkType;

  /// <summary>
  ///   Embedded Object Cannot Be Refreshed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.LockedField))]
  public string? LockedField
  {
    get => GetStringProperty(ref _LockedField, GetBackstageElement()?.LockedField);
    set => UpdateStringField(ref _LockedField, value);
  }

  private string? _LockedField;

  /// <summary>
  ///   WordprocessingML Field Switches.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.FieldCodes))]
  public string? FieldCodes
  {
    get => GetStringProperty(ref _FieldCodes, GetBackstageElement()?.FieldCodes);
    set => UpdateStringField(ref _FieldCodes, value);
  }

  private string? _FieldCodes;
}