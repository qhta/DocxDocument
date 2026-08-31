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
    get => _ApplicationName ??= (string?)GetProperty<string?>(GetBackstageElement()?.ApplicationName);
    set => UpdateField(ref _ApplicationName, value, nameof(ApplicationName));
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
    get => _CheckStyle ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.CheckStyle);
    set => UpdateField(ref _CheckStyle, value, nameof(CheckStyle));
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
    get => _DllVersion ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.DllVersion);
    set => UpdateField(ref _DllVersion, value, nameof(DllVersion));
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
    get => _VendorID ??= (UInt16?)GetProperty<UInt16?>(GetBackstageElement()?.VendorID);
    set => UpdateField(ref _VendorID, value, nameof(VendorID));
  }
  private UInt16? _VendorID;

  /// <summary>
  ///   Specifies the language of the engine used to perform the grammatical content checking.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ActiveWritingStyle.Language))]
  public string? Language
  {
    get => _Language ??= (string?)GetProperty<string?>(GetBackstageElement()?.Language);
    set => UpdateField(ref _Language, value, nameof(Language));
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
    get => _NaturalLanguageGrammarCheck ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NaturalLanguageGrammarCheck);
    set => UpdateField(ref _NaturalLanguageGrammarCheck, value, nameof(NaturalLanguageGrammarCheck));
  }
  private bool? _NaturalLanguageGrammarCheck;
}