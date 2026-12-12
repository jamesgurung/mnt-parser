namespace MntParser.Tests.Integration.Employment;

[Trait("Category", "Integration")]
[Trait("Feature", "Employment")]
[Trait("Infrastructure", "InProcess")]
public class EmploymentHistoryTests
{
  [Fact]
  public void Parse_InlineEmploymentFields_JoinsWrappedTextAndSeparatesDutiesFromLeavingReason()
  {
    var pdf = ApplicationPdf.Create(
      "2. EMPLOYMENT HISTORY",
      "Employer: Example",
      "Community School",
      "Job Title: Science Teacher",
      "Main Duties:",
      "* Plan lessons",
      "for all year groups.",
      "* Run clubs.",
      "Reason for Leaving: Moving closer",
      "to home.",
      "Salary: #32,000",
      "Start Date: September 2020 End Date: August 2023 (3 years)",
      "GAPS IN EMPLOYMENT HISTORY");

    var document = MntApplication.Parse(pdf);

    var job = Assert.Single(document.EmploymentHistory);
    Assert.Equal("Example Community School", job.Employer);
    Assert.Equal("Science Teacher", job.JobTitle);
    Assert.Equal("- Plan lessons for all year groups.\n- Run clubs.", job.MainDuties);
    Assert.Equal("Moving closer to home.", job.ReasonForLeaving);
    Assert.Equal("\u00A332,000", job.SalaryText);
    Assert.Equal("2020-09", job.StartDate);
    Assert.Equal("2023-08", job.EndDate);
    Assert.Equal("3 years", job.DurationText);
  }

  [Fact]
  public void Parse_TrailingLabels_KeepsJobsInOrderAndMissingFieldsEmpty()
  {
    var pdf = ApplicationPdf.Create(
      "2. EMPLOYMENT HISTORY",
      "North School", "Employer:",
      "Tutor", "Job Title:",
      "September 2024 Present (2 years)", "Start Date: End Date:",
      "South School", "Employer:",
      "Learning Assistant", "Job Title:",
      "Hourly rate", "Salary:",
      "3. UNIVERSITY DEGREES & DIPLOMAS",
      "Employer: Outside the section");

    var jobs = MntApplication.Parse(pdf).EmploymentHistory;

    Assert.Equal(["North School", "South School"], jobs.Select(job => job.Employer));
    Assert.Equal("Tutor", jobs[0].JobTitle);
    Assert.Equal("2024-09", jobs[0].StartDate);
    Assert.Null(jobs[0].EndDate);
    Assert.Equal("2 years", jobs[0].DurationText);
    Assert.Null(jobs[0].SalaryText);
    Assert.Equal("Learning Assistant", jobs[1].JobTitle);
    Assert.Equal("Hourly rate", jobs[1].SalaryText);
    Assert.Null(jobs[1].StartDate);
  }

  [Fact]
  public void Parse_UnansweredFields_DoesNotReuseAnotherLabelAsAValue()
  {
    var pdf = ApplicationPdf.Create(
      "2. EMPLOYMENT HISTORY", "Employer:", "Job Title: Tutor", "Salary:", "Start Date: End Date:");

    var document = MntApplication.Parse(pdf);

    var job = Assert.Single(document.EmploymentHistory);
    Assert.Null(job.Employer);
    Assert.Equal("Tutor", job.JobTitle);
    Assert.Null(job.SalaryText);
    Assert.Null(job.StartDate);
    Assert.Null(job.EndDate);
  }

  [Fact]
  public void Parse_EmptyDutyList_DiscardsStandaloneMarkerAndPreservesReason()
  {
    var pdf = ApplicationPdf.Create(
      "2. EMPLOYMENT HISTORY",
      "Employer: North School",
      "Main Duties:",
      "-",
      "Relocation", "Reason for Leaving:");

    var document = MntApplication.Parse(pdf);

    var job = Assert.Single(document.EmploymentHistory);
    Assert.Null(job.MainDuties);
    Assert.Equal("Relocation", job.ReasonForLeaving);
  }
}
