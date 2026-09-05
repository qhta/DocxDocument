namespace DocumentModel.Vml;

/// <summary>
///   Shape Fill Extended Properties.
/// </summary>
[OpenXmlType(typeof(DXVO.FillExtendedProperties))]
[DataContract]
[XmlRoot("FillExtendedProperties", Namespace = "DocumentModel.Vml")]
public partial class FillExtendedProperties: ModelElement<DXVO.FillExtendedProperties>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.FillExtendedProperties.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Fill Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.FillExtendedProperties.Type))]
  public FillKind? Type
  {
    get => GetValueProperty<FillKind>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private FillKind? _Type;
}