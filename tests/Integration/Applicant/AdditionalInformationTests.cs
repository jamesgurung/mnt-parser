namespace MntParser.Tests.Integration.Applicant;

[Trait("Category", "Integration")]
[Trait("Feature", "Applicant")]
[Trait("Infrastructure", "InProcess")]
public sealed class AdditionalInformationTests
{
  [Theory]
  [InlineData("Example Academy", "Yes", "No", true, false)]
  [InlineData("Test Schools & Colleges Trust", "No", "Yes", false, true)]
  public void Parse_OrganisationSpecificQuestions_MatchesEachDeclaration(
    string organisation, string related, string employed, bool expectedRelated, bool expectedEmployed)
  {
    var pdf = ApplicationPdf.Create(
      "10. ADDITIONAL INFORMATION",
      "Are you, to your knowledge, related to or have a personal relationship with any governor, academy trustee,",
      $"member, local governor, pupil or employee at {organisation} or any member schools within the academy trust?: {related}",
      $"Are you, or have you previously been, employed/engaged by {organisation} or any member schools",
      $"whether as an employee, agency worker or otherwise within the academy trust?: {employed}",
      "Do you hold any other appointment that would continue if you were appointed to this job?: No",
      "Are you required to provide notice for your current employment?: Yes",
      "DISCLOSURE AND BARRING AND CHILDCARE DISQUALIFICATION");

    var answers = MntApplication.Parse(pdf).AdditionalInformation;

    Assert.Equal(expectedRelated, answers.RelatedToOrganisation);
    Assert.Equal(expectedEmployed, answers.PreviouslyEmployedByOrganisation);
    Assert.False(answers.HoldsOtherAppointment);
    Assert.True(answers.RequiresNotice);
  }

  [Fact]
  public void Parse_PartialDeclarations_IgnoresQuestionsBeyondDisclosureHeading()
  {
    var pdf = ApplicationPdf.Create(
      "10. ADDITIONAL INFORMATION",
      "Do you hold any other appointment that would continue if you were appointed to this job?: Yes",
      "DISCLOSURE AND BARRING AND CHILDCARE DISQUALIFICATION",
      "Are you required to provide notice for your current employment?: No");

    var answers = MntApplication.Parse(pdf).AdditionalInformation;

    Assert.Null(answers.RelatedToOrganisation);
    Assert.Null(answers.PreviouslyEmployedByOrganisation);
    Assert.True(answers.HoldsOtherAppointment);
    Assert.Null(answers.RequiresNotice);
  }
}
