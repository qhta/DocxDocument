namespace DocumentModel.Drawings;


/// <summary>
/// Generic effect element in DrawingML, providing type-safe access to the underlying OpenXml element of type T.
/// </summary>
/// <typeparam name="T">The type of the underlying OpenXml element.</typeparam>
public class ColorEffect<T>: Effect, IColorHolder
  where T: DX.OpenXmlElement
{
  /// <summary>
  /// Gets the specific OpenXml element type associated with this fill formatting instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  public override Type BackstageObjectType => typeof(T);


  /// <summary>
  /// Gets the color type of the held color, or null if no color is held. This property provides a convenient way to access the specific color model (e.g., RGB, HSL, System, Preset, Scheme) of the color contained within this instance.
  /// </summary>
  [DataMember]
  [XmlIgnore]
  [JsonIgnore]
  [OpenXmlLoadData(nameof(IColorHolder.LoadColorFromOpenXml))]
  [OpenXmlUpdateData(nameof(IColorHolder.UpdateColorInOpenXml))]
  public ColorType? Color
  {
    get => GetProperty(ref _Color);
    set => SetProperty(ref _Color, value);
  }
  private ColorType? _Color;
}

