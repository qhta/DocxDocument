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
    get => _Extension ??= (ExtensionHandlingBehavior?)GetProperty<ExtensionHandlingBehavior?>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Fill Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.FillExtendedProperties.Type))]
  public FillKind? Type
  {
    get => _Type ??= (FillKind?)GetProperty<FillKind?>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private FillKind? _Type;
}