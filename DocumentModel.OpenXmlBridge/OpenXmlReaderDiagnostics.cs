namespace DocumentModel.OpenXmlBridge;

/// <summary>
/// Contains warnings collected during a read operation.
/// </summary>
public sealed class OpenXmlReaderDiagnostics
{
  private readonly List<OpenXmlReaderWarning> _warnings = new();

  /// <summary>
  /// Gets collected warnings from the last read operation.
  /// </summary>
  public IReadOnlyList<OpenXmlReaderWarning> Warnings => _warnings;

  /// <summary>
  /// Gets a value indicating whether any warnings were collected.
  /// </summary>
  public bool HasWarnings => _warnings.Count > 0;

  internal void AddWarning(string message, string? partName = null, string? elementName = null, Exception? exception = null)
  {
    _warnings.Add(new OpenXmlReaderWarning(message, partName, elementName, exception));
  }
}
