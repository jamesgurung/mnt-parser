namespace MntParser.Tests.Integration.Applicant;

[Trait("Category", "Integration")]
[Trait("Feature", "Applicant")]
[Trait("Infrastructure", "InProcess")]
public sealed class PersonalDetailsTests
{
  [Fact]
  public void Parse_PersonalDetailsWithMiddleAndFormerNames_KeepsNamesSeparate()
  {
    var pdf = ApplicationPdf.Create(
      "9. PERSONAL DETAILS",
      "Title: Mx First Name(s): Alex Jo Middle Name(s): Sam",
      "Last Name(s): Example-Smith Former Name(s): Test Preferred Name(s): Lex",
      "Current Address: Example Street",
      "TEACHER STATUS");

    var applicant = MntApplication.Parse(pdf).Applicant;

    Assert.Equal("Mx", applicant.Title);
    Assert.Equal("Alex Jo", applicant.FirstName);
    Assert.Equal("Example-Smith", applicant.LastName);
    Assert.Equal("Lex", applicant.PreferredName);
  }

  [Theory]
  [InlineData("Yes", "No", true, false)]
  [InlineData("No", "Yes", false, true)]
  [InlineData("", "", null, null)]
  public void Parse_WorkingAndSponsorshipQuestions_MapsAnswersIndependently(
    string jobShare, string sponsorship, bool? expectedJobShare, bool? expectedSponsorship)
  {
    var pdf = ApplicationPdf.Create(
      "FLEXIBLE WORKING",
      $"Are you applying to do this job on a part-time/job share basis?: {jobShare}",
      "Part 2: Personal Information & Declaration",
      "9. PERSONAL DETAILS",
      "First Name(s): Alex Last Name(s): Example Preferred Name(s):",
      $"Do you require sponsorship to work in the UK?: {sponsorship}",
      "TEACHER STATUS");

    var document = MntApplication.Parse(pdf);

    Assert.Equal(expectedJobShare, document.PartTimeOrJobShare);
    Assert.Equal(expectedSponsorship, document.Applicant.RequiresUkSponsorship);
    Assert.Null(document.Applicant.PreferredName);
  }
}
