namespace DocumentModel.Drawings;
/// <summary>
/// Represents a set of color modification operations that can be applied to a base color.
/// These modifications include tinting, shading, alpha transparency, hue/saturation/luminance adjustments
/// and so on.
/// </summary>
public abstract partial class DrawingsColorBase<T> : Color where T : DX.OpenXmlElement
{
  /// <summary>
  ///  Specifies the OpenXmlElementTypes for the GradientFill class.
  /// </summary>
  protected override Type OpenXmlElementType => typeof(T);

  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override T? GetBackstageObject([CallerMemberName] string context = "")
  {
    var openXmlElement = base.GetBackstageObject(context) as T;
    if (openXmlElement == null)
    {
      var modelItemType = this.GetType();
      var openXmlItemType = OpenXmlElementType;
      if (openXmlItemType.IsAbstract)
        return null;
      openXmlElement = Activator.CreateInstance(openXmlItemType) as T;
      base.SetBackstageObject(openXmlElement);
    }
    return openXmlElement;
  }

  /// <summary>
  /// Collection of color transformation operations that can be applied to the base color.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  public ColorTransformations ColorTransformations => _ColorTransformations ??= new ColorTransformations(this);

  /// <summary>
  /// ColorTransformations as serialized, but ignored if null or empty.
  /// </summary>
  [XmlArray(null)]
  [JsonPropertyName(nameof(ColorTransformations))]
  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  public ColorTransformations? SerializedColorTransformations
  {
    get => _ColorTransformations is not null && _ColorTransformations.Any() ? _ColorTransformations : null;
    set => _ColorTransformations = value;
  }
  private ColorTransformations? _ColorTransformations;

  /// <summary>
  /// Adds a color transformation operation to the <see cref="ColorTransformations"/> collection.
  /// This method is needed by XmlSerialization
  /// </summary>
  /// <param name="transformation">The color transformation to add.</param>
  public void Add(ColorTransformation transformation)
  {
    ColorTransformations.Add(transformation);
  }

  /// <summary>
  /// Tint value to lighten the color.
  /// </summary>
  /// <remarks>
  /// <para>
  /// A tint value lightens the base color by mixing it with white. 
  /// Values range from 0 to 100,000, where:
  /// <list type="bullet">
  /// <item><description>0 or null = no tint applied (original color)</description></item>
  /// <item><description>50,000 = 50% tint (color mixed 50/50 with white)</description></item>
  /// <item><description>100,000 = 100% tint (fully white)</description></item>
  /// </list>
  /// </para>
  /// <para>
  /// If the value is <see langword="null"/>, no tint is applied. 
  /// Tint and shade are mutually exclusive; typically only one should be set.
  /// </para>
  /// </remarks>
  [XmlIgnore]
  [JsonIgnore]
  public Percentage? Tint
  {
    get => GetPercentage<DMD.Tint, DXD.Tint>();
    set => SetPercentage<DMD.Tint, DXD.Tint>(value);
  }

  /// <summary>
  /// Shade value to darken the color.
  /// </summary>
  /// <remarks>
  /// <para>
  /// A shade value darkens the base color by mixing it with black.
  /// Values range from 0 to 100,000, where:
  /// <list type="bullet">
  /// <item><description>0 or null = no shade applied (original color)</description></item>
  /// <item><description>50,000 = 50% shade (color mixed 50/50 with black)</description></item>
  /// <item><description>100,000 = 100% shade (fully black)</description></item>
  /// </list>
  /// </para>
  /// <para>
  /// Shade and tint are mutually exclusive; typically only one should be set.
  /// </para>
  /// </remarks>
  [XmlIgnore]
  [JsonIgnore]
  public Percentage? Shade
  {
    get => GetPercentage<DMD.Shade, DXD.Shade>();
    set => SetPercentage<DMD.Shade, DXD.Shade>(value);
  }

  /// <summary>
  /// Absolute alpha (transparency) value.
  /// </summary>
  /// <remarks>
  /// Specifies the opacity of the color where 0 is fully transparent and 100,000 is fully opaque (100%).
  /// Values between create semi-transparent colors. If null, full opacity (100,000) is assumed.
  /// </remarks>
  [XmlIgnore]
  [JsonIgnore]
  public Percentage? Alpha
  {
    get => GetPercentage<DMD.Alpha, DXD.Alpha>();
    set => SetPercentage<DMD.Alpha, DXD.Alpha>(value);
  }

  /// <summary>
  /// Gets the percentage value of a specific color transformation property from the <see cref="ColorTransformations"/> collection.
  /// </summary>
  /// <typeparam name="TTrans">The type of the color transformation element.</typeparam>
  /// <typeparam name="OpenXmlType">The type of the underlying OpenXML element representing the percentage transformation.</typeparam>
  /// <returns>The percentage value of the specified color transformation property, or <c>null</c> if not found.</returns>
  private Percentage? GetPercentage<TTrans, OpenXmlType>()
    where TTrans : PercentageTransformation<OpenXmlType>
    where OpenXmlType : DXD.PositiveFixedPercentageType

  {
    if (_ColorTransformations != null)
    {
      var transformation = _ColorTransformations?.FirstOrDefault(ct => ct is TTrans);
      if (transformation != null)
      {
        return ((IPercentageTransformation)transformation).Value;
      }
    }
    return null;
  }

  /// <summary>
  /// Sets the percentage value of a specific color transformation property in the <see cref="ColorTransformations"/> collection.
  /// </summary>
  /// <typeparam name="TTrans">The type of the color transformation element.</typeparam>
  /// <typeparam name="OpenXmlType">The type of the underlying OpenXML element representing the percentage transformation.</typeparam>
  /// <param name="value">The percentage value to set.</param>
  private void SetPercentage<TTrans, OpenXmlType>(Percentage? value)
    where TTrans : PercentageTransformation<OpenXmlType>, new()
    where OpenXmlType : DXD.PositiveFixedPercentageType
  {
    if (value is not null)
    {
      _ColorTransformations ??= new ColorTransformations(this);

      var transformation = new TTrans();
      ((IPercentageTransformation)transformation).Value = value.Value;
      ColorTransformations.Add(transformation);
    }
    else
    {
      if (_ColorTransformations != null)
      {
        var transformation = ColorTransformations.FirstOrDefault(ct => ct is TTrans);
        if (transformation != null)
        {
          ColorTransformations.Remove(transformation);
        }
      }
    }
  }

}
