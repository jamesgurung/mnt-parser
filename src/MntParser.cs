using UglyToad.PdfPig;

namespace MntParser;

/// <summary>Extracts structured data from MNT application forms in PDF format.</summary>
public static class MntApplication
{
  /// <summary>Reads the application sections recognised in a PDF document.</summary>
  /// <param name="pdf">The complete contents of the PDF file.</param>
  /// <returns>The extracted application with empty collections for missing records and nulls for missing fields.</returns>
  public static ExtractedApplicationDocument Parse(ReadOnlyMemory<byte> pdf)
  {
    using var document = PdfDocument.Open(pdf);
    var pages = PdfPageReader.Read(document);

    return PdfApplicationExtractor.Extract(pages);
  }
}
