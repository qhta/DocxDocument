namespace DocumentModel.Wordprocessing;

/// <summary>
///   This element specifies information about the parameters of the grammar checking 
///   which was performed on the contents of the current WordprocessingML document. 
/// </summary>
[OpenXmlType(typeof(DXW.ActiveWritingStyle))]
[DataContract]
[XmlRoot("ActiveWritingStyle", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DocumentSettings))]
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
    get => GetProperty(ref _ApplicationName, GetBackstageObject()?.ApplicationName);
    set => SetProperty(ref _ApplicationName, value);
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
    get => GetProperty<bool>(ref _CheckStyle, GetBackstageObject()?.CheckStyle);
    set => SetProperty(ref _CheckStyle, value);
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
    get => GetProperty<int>(ref _DllVersion, GetBackstageObject()?.DllVersion);
    set => SetProperty(ref _DllVersion, value);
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
    get => GetProperty<UInt16>(ref _VendorID, GetBackstageObject()?.VendorID);
    set => SetProperty(ref _VendorID, value);
  }
  private UInt16? _VendorID;

  /// <summary>
  ///   Specifies the language of the engine used to perform the grammatical content checking.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ActiveWritingStyle.Language))]
  public string? Language
  {
    get => GetProperty(ref _Language, GetBackstageObject()?.Language);
    set => SetProperty(ref _Language, value);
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
    get => GetProperty<bool>(ref _NaturalLanguageGrammarCheck, GetBackstageObject()?.NaturalLanguageGrammarCheck);
    set => SetProperty(ref _NaturalLanguageGrammarCheck, value);
  }
  private bool? _NaturalLanguageGrammarCheck;
}