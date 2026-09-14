using DocumentModel.Wordprocessing;

namespace DocumentModel.Vml;

/// <summary>
///   Embedded OLE Object.
/// </summary>
[OpenXmlType(typeof(DXVO.OleObject))]
[DataContract]
[XmlRoot("OleObject", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMW.EmbeddedObject))]
[ChildOf(typeof(DMW.Picture))]
public partial class OleObject: ModelElement<DXVO.OleObject>, IEmbeddedObjectContent
{
  /// <summary>
  ///   OLE Object Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.Type))]
  public OleType? Type
  {
    get => GetProperty<OleType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private OleType? _Type;

  /// <summary>
  ///   OLE Object Application
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.ProgId))]
  public string? ProgId
  {
    get => GetProperty(ref _ProgId, GetBackstageObject()?.ProgId);
    set => SetProperty(ref _ProgId, value);
  }
  private string? _ProgId;

  /// <summary>
  ///   OLE Object Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.ShapeId))]
  public string? ShapeId
  {
    get => GetProperty(ref _ShapeId, GetBackstageObject()?.ShapeId);
    set => SetProperty(ref _ShapeId, value);
  }
  private string? _ShapeId;

  /// <summary>
  ///   OLE Object Representation
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.DrawAspect))]
  public OleDrawAspect? DrawAspect
  {
    get => GetProperty<OleDrawAspect>(ref _DrawAspect, GetBackstageObject()?.DrawAspect);
    set => SetProperty(ref _DrawAspect, value);
  }
  private OleDrawAspect? _DrawAspect;

  /// <summary>
  ///   OLE Object Unique ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.ObjectId))]
  public string? ObjectId
  {
    get => GetProperty(ref _ObjectId, GetBackstageObject()?.ObjectId);
    set => SetProperty(ref _ObjectId, value);
  }
  private string? _ObjectId;

  /// <summary>
  ///   Relationship
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   OLE Update Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.UpdateMode))]
  public OleUpdateMode? UpdateMode
  {
    get => GetProperty<OleUpdateMode>(ref _UpdateMode, GetBackstageObject()?.UpdateMode);
    set => SetProperty(ref _UpdateMode, value);
  }
  private OleUpdateMode? _UpdateMode;

  /// <summary>
  ///   Embedded Object Alternate Image Request.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.LinkType))]
  public string? LinkType
  {
    get => GetProperty(ref _LinkType, GetBackstageObject()?.LinkType);
    set => SetProperty(ref _LinkType, value);
  }
  private string? _LinkType;

  /// <summary>
  ///   Embedded Object Cannot Be Refreshed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.LockedField))]
  public string? LockedField
  {
    get => GetProperty(ref _LockedField, GetBackstageObject()?.LockedField);
    set => SetProperty(ref _LockedField, value);
  }
  private string? _LockedField;

  /// <summary>
  ///   WordprocessingML Field Switches.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.OleObject.FieldCodes))]
  public string? FieldCodes
  {
    get => GetProperty(ref _FieldCodes, GetBackstageObject()?.FieldCodes);
    set => SetProperty(ref _FieldCodes, value);
  }
  private string? _FieldCodes;
}