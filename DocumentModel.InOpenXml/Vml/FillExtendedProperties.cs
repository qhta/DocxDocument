namespace DocumentModel.Vml;

/// <summary>
///   Shape Fill Extended Properties.
/// </summary>
[OpenXmlType(typeof(DXVO.FillExtendedProperties))]
[DataContract]
[XmlRoot("FillExtendedProperties", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Fill))]
public partial class FillExtendedProperties: ModelElement<DXVO.FillExtendedProperties>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.FillExtendedProperties.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Fill Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.FillExtendedProperties.Type))]
  public FillKind? Type
  {
    get => GetProperty<FillKind>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private FillKind? _Type;
}