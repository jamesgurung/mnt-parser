using System.Text;
using UglyToad.PdfPig.Core;

namespace MntParser.Tests.Integration.Documents;

[Trait("Category", "Integration")]
[Trait("Feature", "Documents")]
[Trait("Infrastructure", "InProcess")]
public class DocumentTests
{
  [Theory]
  [InlineData("")]
  [InlineData("plain text")]
  [InlineData("%PDF-1.7")]
  public void Parse_InvalidDocument_PropagatesPdfFormatError(string input)
  {
    var bytes = Encoding.ASCII.GetBytes(input);

    Assert.Throws<PdfDocumentFormatException>(() => MntApplication.Parse(bytes));
  }

  [Theory]
  [InlineData("")]
  [InlineData("Unrelated document")]
  public void Parse_NoApplicationSections_ReturnsEmptyRecordsAndUnknownAnswers(string text)
  {
    var pdf = ApplicationPdf.Create(text);

    var document = MntApplication.Parse(pdf);

    Assert.Null(document.Applicant.FirstName);
    Assert.Null(document.Applicant.RequiresUkSponsorship);
    Assert.Empty(document.EmploymentHistory);
    Assert.Empty(document.EmploymentGaps.Gaps);
    Assert.Null(document.EmploymentGaps.AdditionalReasons);
    Assert.Empty(document.UniversityDegrees);
    Assert.Empty(document.SecondaryEducationHistory);
    Assert.Empty(document.TrainingAndCpd);
    Assert.Empty(document.ProfessionalBodiesMembership);
    Assert.Null(document.SupportingStatement);
    Assert.Null(document.PartTimeOrJobShare);
    Assert.Null(document.TeacherStatus.QualifiedTeacherStatus);
    Assert.Null(document.AdditionalInformation.RequiresNotice);
  }

  [Fact]
  public void Parse_PersonalDetailsAcrossPages_RemovesHeadersAndFootersFromFieldValues()
  {
    var pdf = ApplicationPdf.CreatePages(
      ["9. PERSONAL DETAILS", "First Name(s): Alex", "CANDIDATE REFERENCE: EDV/2026/TEST/01-01", "Page 1 of 2"],
      ["Generated on: 1 July 2026 EDV/2026/TEST/01-01", "Last Name(s): Example", "TEACHER STATUS"]);

    var applicant = MntApplication.Parse(pdf).Applicant;

    Assert.Equal("Alex", applicant.FirstName);
    Assert.Equal("Example", applicant.LastName);
  }

  [Fact]
  public void Parse_SupportingStatementAcrossPages_JoinsWrappedTextAndExcludesReferees()
  {
    var pdf = ApplicationPdf.CreatePages(
      ["7. SUPPORTING STATEMENT", "I teach mathematics", "to pupils", "Page 1 of 2"],
      [
        "CANDIDATE REFERENCE: EDV/2026/TEST/01-01", "of all ages.", "",
        "I also run", "a chess club.", "8. REFEREES", "Referee details."
      ]);

    var document = MntApplication.Parse(pdf);

    Assert.Equal("I teach mathematics to pupils of all ages.\n\nI also run a chess club.", document.SupportingStatement);
  }

  [Fact]
  public void Parse_MissingRefereesHeading_StopsAtNextNumberedSection()
  {
    var pdf = ApplicationPdf.Create(
      "7. SUPPORTING STATEMENT", "I mentor new teachers.", "9. PERSONAL DETAILS", "First Name(s): Sam");

    var document = MntApplication.Parse(pdf);

    Assert.Equal("I mentor new teachers.", document.SupportingStatement);
    Assert.Equal("Sam", document.Applicant.FirstName);
  }
}
