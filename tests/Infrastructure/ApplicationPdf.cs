using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;

namespace MntParser.Tests.Infrastructure;

internal static class ApplicationPdf
{
  public static byte[] Create(params string[] lines) => CreatePages(lines);

  public static byte[] CreatePages(params string[][] pages)
  {
    using var pdf = new PdfDocumentBuilder();
    var font = pdf.AddStandard14Font(Standard14Font.Helvetica);
    foreach (var lines in pages)
    {
      var page = pdf.AddPage(1200, 840);
      for (var index = 0; index < lines.Length; index++)
      {
        // PdfPig concatenates text runs in content order without inserting spaces.
        if (lines[index].Length > 0)
          page.AddText(lines[index] + " ", 10, new(30, 800 - 14 * index), font);
      }
    }

    return pdf.Build();
  }
}
