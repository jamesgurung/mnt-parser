namespace MntParser.Tests.Integration.Applicant;

[Trait("Category", "Integration")]
[Trait("Feature", "Applicant")]
[Trait("Infrastructure", "InProcess")]
public sealed class TeacherStatusTests
{
  [Theory]
  [InlineData("Qualified Teacher Status: Awarded", "Awarded")]
  [InlineData("Qualified Teacher Status:", "Pending")]
  [InlineData("", "Pending")]
  public void Parse_QualificationInWorkEligibility_UsesItOnlyWhenTeacherStatusHasNoAnswer(
    string statusField, string expected)
  {
    var pdf = ApplicationPdf.Create(
      "1. WORK ELIGIBILITY",
      "Qualified Teacher Status: Pending",
      "2. EMPLOYMENT HISTORY",
      "TEACHER STATUS",
      $"{statusField} Teacher Reference Number: 0000123",
      "DISABILITY AND ACCESSIBILITY");

    var status = MntApplication.Parse(pdf).TeacherStatus;

    Assert.Equal(expected, status.QualifiedTeacherStatus);
    Assert.Equal("0000123", status.TeacherReferenceNumber);
  }

  [Theory]
  [InlineData("Expected Date of Completion:")]
  [InlineData("Expected Completion:")]
  public void Parse_ExpectedCompletionLabelVariants_SeparatesAttainedAndExpectedDates(string label)
  {
    var pdf = ApplicationPdf.Create(
      "TEACHER STATUS",
      "Date of Completion: May 2023 Date Attained: 1st June, 2023",
      $"{label} September 2026",
      "DISABILITY AND ACCESSIBILITY");

    var status = MntApplication.Parse(pdf).TeacherStatus;

    Assert.Equal("2023-06-01", status.DateAttained);
    Assert.Equal("2026-09", status.ExpectedDateOfCompletion);
  }

  [Fact]
  public void Parse_TeachingDeclarations_KeepsRecognitionTextAndMapsYesNoAnswers()
  {
    var pdf = ApplicationPdf.Create(
      "TEACHER STATUS",
      "If you gained QTS after 7th May 1999, have you completed the statutory NQT / ECT induction period?: Yes",
      "If you have an overseas teaching qualification, has this been recognised as meeting the same standards",
      "as qualified teacher status in England?: Under review",
      "Are you subject to a teacher prohibition order, or an interim prohibition order, issued by the",
      "secretary of state, as a result of misconduct?: No",
      "Are you subject to a General Teaching Council sanction or restriction?: Yes",
      "DISABILITY AND ACCESSIBILITY");

    var status = MntApplication.Parse(pdf).TeacherStatus;

    Assert.True(status.CompletedStatutoryInduction);
    Assert.Equal("Under review", status.OverseasQualificationRecognised);
    Assert.False(status.SubjectToTeacherProhibitionOrder);
    Assert.True(status.SubjectToTeachingCouncilSanction);
  }
}
