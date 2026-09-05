namespace DocumentModel.Wordprocessing;

/// <summary>
///   This element specifies information about the parameters of the grammar checking 
///   which was performed on the contents of the current WordprocessingML document. 
/// </summary>
[OpenXmlType(typeof(DXW.ActiveWritingStyle))]
[DataContract]
[XmlRoot("ActiveWritingStyle", Namespace = "DocumentModel.Wordprocessing")]
public partial class ActiveWritingStyle : ModelElement<DXW.ActiveWritingStyle>
{
  /// <summary>
  ///   Specifies the name of the application which specified the grammatical settings 
  ///   contained on the attributes for this element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ActiveWritingStyle.ApplicationName))]
  public string? ApplicationName
  {
    get => GetStringProperty(ref _ApplicationName, GetBackstageElement()?.ApplicationName);
    set => UpdateStringField(ref _ApplicationName, value);
  }
  private string? _ApplicationName;

  /// <summary>
  ///   Specifies if the grammar content checking performed on this document 
  ///   included stylistic rules for the document content. 
  ///   If specified, applications which support this functionality shall check stylistic rules 
  ///   as well as grammatical ones when checking the grammatical content of this document. 
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ActiveWritingStyle.CheckStyle))]
  public bool? CheckStyle
  {
    get => GetValueProperty<bool>(ref _CheckStyle, GetBackstageElement()?.CheckStyle);
    set => UpdateField(ref _CheckStyle, value);
  }
  private bool? _CheckStyle;

  /// <summary>
  ///   Specifies the version of the engine that was used to check the grammatical content 
  ///   of the WordprocessingML document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ActiveWritingStyle.DllVersion))]
  public Int32? DllVersion
  {
    get => GetValueProperty<int>(ref _DllVersion, GetBackstageElement()?.DllVersion);
    set => UpdateField(ref _DllVersion, value);
  }
  private Int32? _DllVersion;

  /// <summary>
  ///   Specifies a value indicating a unique ID for the writing style engine 
  ///   that was used to check the grammatical content of the WordprocessingML document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ActiveWritingStyle.VendorID))]
  public UInt16? VendorID
  {
    get => GetValueProperty<UInt16>(ref _VendorID, GetBackstageElement()?.VendorID);
    set => UpdateField(ref _VendorID, value);
  }
  private UInt16? _VendorID;

  /// <summary>
  ///   Specifies the language of the engine used to perform the grammatical content checking.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ActiveWritingStyle.Language))]
  public string? Language
  {
    get => GetStringProperty(ref _Language, GetBackstageElement()?.Language);
    set => UpdateStringField(ref _Language, value);
  }
  private string? _Language;

  /// <summary>
  ///   Specifies whether the engine that was used to check the grammatical content 
  ///   of the WordprocessingML document performed natural language-based analysis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ActiveWritingStyle.NaturalLanguageGrammarCheck))]
  public bool? NaturalLanguageGrammarCheck
  {
    get => GetValueProperty<bool>(ref _NaturalLanguageGrammarCheck, GetBackstageElement()?.NaturalLanguageGrammarCheck);
    set => UpdateField(ref _NaturalLanguageGrammarCheck, value);
  }
  private bool? _NaturalLanguageGrammarCheck;
}