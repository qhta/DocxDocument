namespace DocumentModel.OpenXmlBridge;

/// <summary>
/// Represents a non-fatal issue encountered while parsing an Open XML package.
/// </summary>
public sealed class OpenXmlReaderWarning
{
  /// <summary>
  /// Initializes a new instance of the <see cref="OpenXmlReaderWarning"/> class.
  /// </summary>
  /// <param name="message">Warning message describing the issue.</param>
  /// <param name="partName">Optional part name where the warning occurred.</param>
  /// <param name="elementName">Optional XML element name associated with the warning.</param>
  /// <param name="exception">Optional exception associated with the warning.</param>
  public OpenXmlReaderWarning(string message, string? partName = null, string? elementName = null, Exception? exception = null)
  {
    Message = message;
    PartName = partName;
    ElementName = elementName;
    Exception = exception;
  }

  /// <summary>
  /// Gets the warning message.
  /// </summary>
  public string Message { get; }

  /// <summary>
  /// Gets the optional package part name related to the warning.
  /// </summary>
  public string? PartName { get; }

  /// <summary>
  /// Gets the optional XML element name related to the warning.
  /// </summary>
  public string? ElementName { get; }

  /// <summary>
  /// Gets the optional exception captured for the warning.
  /// </summary>
  public Exception? Exception { get; }
}
