namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies a paper size.
/// </summary>
/// <remarks>
/// See `https://learn.microsoft.com/en-us/dotnet/api/microsoft.office.interop.word.wdpapersize?view=office-pia` for Office interop details.
/// </remarks>
public enum PaperSize
{
  /// <summary>
  /// Letter dimensions.
  /// </summary>
  Letter = 1,
  /// <summary>
  /// Small letter dimensions.
  /// </summary>
  LetterSmall = 2,
  /// <summary>
  /// Tabloid dimensions.
  /// </summary>
  Tabloid = 3,
  /// <summary>
  /// Ledger dimensions.
  /// </summary>
  Ledger = 4,
  /// <summary>
  /// Legal dimensions.
  /// </summary>
  Legal = 5,
  /// <summary>
  /// Statement dimensions.
  /// </summary>
  Statement = 6,
  /// <summary>
  /// Executive dimensions.
  /// </summary>
  Executive = 7,
  /// <summary>
  /// A3 dimensions.
  /// </summary>
  A3 = 8,
  /// <summary>
  /// A4 dimensions.
  /// </summary>
  A4 = 9,
  /// <summary>
  /// Small A4 dimensions.
  /// </summary>
  A4Small = 10,
  /// <summary>
  /// A5 dimensions.
  /// </summary>
  A5 = 11,
  /// <summary>
  /// B4 dimensions.
  /// </summary>
  B4 = 12,
  /// <summary>
  /// B5 dimensions.
  /// </summary>
  B5 = 13,
  /// <summary>
  /// Folio dimensions.
  /// </summary>
  Folio = 14,
  /// <summary>
  /// Quarto dimensions.
  /// </summary>
  Quarto = 15,
  /// <summary>
  /// 10 x 14 inch paper size.
  /// </summary>
  Size10x14 = 16,
  /// <summary>
  /// 11 x 17 inch paper size.
  /// </summary>
  Size11x17 = 17,
  /// <summary>
  /// Note dimensions.
  /// </summary>
  Note = 18,
  /// <summary>
  /// Envelope, size 9.
  /// </summary>
  Envelope9 = 19,
  /// <summary>
  /// Legal envelope, size 10.
  /// </summary>
  Envelope10 = 20,
  /// <summary>
  /// Envelope, size 11.
  /// </summary>
  Envelope11 = 21,
  /// <summary>
  /// Envelope, size 12.
  /// </summary>
  Envelope12 = 22,
  /// <summary>
  /// Envelope, size 14.
  /// </summary>
  Envelope14 = 23,
  /// <summary>
  /// C sheet dimensions.
  /// </summary>
  CSheet = 24,
  /// <summary>
  /// D sheet dimensions.
  /// </summary>
  DSheet = 25,
  /// <summary>
  /// E sheet dimensions.
  /// </summary>
  ESheet = 26,
  /// <summary>
  /// DL envelope.
  /// </summary>
  EnvelopeDL = 27,
  /// <summary>
  /// C5 envelope.
  /// </summary>
  EnvelopeC5 = 28,
  /// <summary>
  /// C3 envelope.
  /// </summary>
  EnvelopeC3 = 29,
  /// <summary>
  /// C4 envelope.
  /// </summary>
  EnvelopeC4 = 30,
  /// <summary>
  /// C6 envelope.
  /// </summary>
  EnvelopeC6 = 31,
  /// <summary>
  /// C65 envelope.
  /// </summary>
  EnvelopeC65 = 32,
  /// <summary>
  /// B4 envelope.
  /// </summary>
  EnvelopeB4 = 33,
  /// <summary>
  /// B5 envelope.
  /// </summary>
  EnvelopeB5 = 34,
  /// <summary>
  /// B6 envelope.
  /// </summary>
  EnvelopeB6 = 35,
  /// <summary>
  /// Italian envelope.
  /// </summary>
  EnvelopeItaly = 36,
  /// <summary>
  /// Monarch envelope.
  /// </summary>
  EnvelopeMonarch = 37,
  /// <summary>
  /// Personal envelope.
  /// </summary>
  EnvelopePersonal = 38,
  /// <summary>
  /// United States fanfold dimensions.
  /// </summary>
  FanfoldUS = 39,
  /// <summary>
  /// German standard fanfold dimensions.
  /// </summary>
  FanfoldStdGerman = 40,
  /// <summary>
  /// German legal fanfold dimensions.
  /// </summary>
  FanfoldLegalGerman = 41,
  /// <summary>
  /// Custom paper size.
  /// </summary>
  Custom = 256
}
