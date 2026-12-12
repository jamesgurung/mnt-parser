using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Graphics.Operations.PathPainting;
using UglyToad.PdfPig.Writer;

namespace MntParser.Tests.Integration.Documents;

[Trait("Category", "Integration")]
[Trait("Feature", "Documents")]
[Trait("Infrastructure", "InProcess")]
public class PageLayoutTests
{
  [Fact]
  public void Parse_TextDrawnOutOfOrder_ReconstructsLinesByPosition()
  {
    using var pdf = new PdfDocumentBuilder();
    var font = pdf.AddStandard14Font(Standard14Font.Helvetica);
    var page = pdf.AddPage(600, 800);
    page.AddText("8. REFEREES", 10, new(30, 650), font);
    page.AddText("a reading club.", 10, new(90, 681), font);
    page.AddText("7. SUPPORTING STATEMENT", 10, new(30, 700), font);
    page.AddText("I lead", 10, new(30, 680), font);

    var document = MntApplication.Parse(pdf.Build());

    Assert.Equal("I lead a reading club.", document.SupportingStatement);
  }

  [Theory]
  [InlineData(20, 643, 4, "- Plan lessons")]
  [InlineData(20, 643, 10, "Plan lessons")]
  [InlineData(20, 620, 4, "Plan lessons")]
  [InlineData(80, 643, 4, "Plan lessons")]
  public void Parse_DrawnCircle_OnlyTreatsSmallMarksBesideTextAsBullets(int x, int y, int diameter, string expected)
  {
    using var pdf = new PdfDocumentBuilder();
    var font = pdf.AddStandard14Font(Standard14Font.Helvetica);
    var page = pdf.AddPage(600, 800);
    page.AddText("2. EMPLOYMENT HISTORY", 10, new(30, 700), font);
    page.AddText("Employer: Example School", 10, new(30, 680), font);
    page.AddText("Main Duties:", 10, new(30, 660), font);
    page.DrawCircle(new(x, y), diameter, lineWidth: 1, fill: true);
    // Application forms draw filled bullets without the outline added by DrawCircle.
    var operations = page.CurrentStream.Operations;
    operations[operations.IndexOf(FillPathEvenOddRuleAndStroke.Value)] = FillPathEvenOddRule.Value;
    page.AddText("Plan lessons", 10, new(30, 640), font);

    var document = MntApplication.Parse(pdf.Build());

    Assert.Equal(expected, Assert.Single(document.EmploymentHistory).MainDuties);
  }
}
