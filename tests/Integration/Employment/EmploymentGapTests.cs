namespace MntParser.Tests.Integration.Employment;

[Trait("Category", "Integration")]
[Trait("Feature", "Employment")]
[Trait("Infrastructure", "InProcess")]
public class EmploymentGapTests
{
  [Fact]
  public void Parse_MultipleGaps_SeparatesDateRangesDescriptionsAndReasons()
  {
    var pdf = ApplicationPdf.Create(
      "GAPS IN EMPLOYMENT HISTORY",
      "January 2018 to March 2018",
      "(2 months between North and South)",
      "I cared for",
      "a relative.",
      "to",
      "May 2019 June 2019",
      "(1 month between South and East)",
      "I travelled.",
      "Additional reasons for any gaps in your employment history:",
      "I also studied part time.",
      "3. UNIVERSITY DEGREES & DIPLOMAS",
      "Institution: Example University");

    var section = MntApplication.Parse(pdf).EmploymentGaps;

    Assert.Equal(["2018-01", "2019-05"], section.Gaps.Select(gap => gap.StartDate));
    Assert.Equal("2018-03", section.Gaps[0].EndDate);
    Assert.Equal("2 months", section.Gaps[0].DurationText);
    Assert.Equal("North and South", section.Gaps[0].BetweenDescription);
    Assert.Equal("I cared for a relative.", section.Gaps[0].Reason);
    Assert.Equal("2019-06", section.Gaps[1].EndDate);
    Assert.Equal("1 month", section.Gaps[1].DurationText);
    Assert.Equal("South and East", section.Gaps[1].BetweenDescription);
    Assert.Equal("I travelled.", section.Gaps[1].Reason);
    Assert.Equal("I also studied part time.", section.AdditionalReasons);
  }

  [Fact]
  public void Parse_NoGapsHeading_ReadsAdditionalReasonsUntilUniversitySection()
  {
    var pdf = ApplicationPdf.Create(
      "2. EMPLOYMENT HISTORY",
      "Any additional gaps not shown above, please give start date, end date and reason:",
      "I took a career break",
      "for family reasons.",
      "3. UNIVERSITY DEGREES & DIPLOMAS",
      "Institution: Example University");

    var section = MntApplication.Parse(pdf).EmploymentGaps;

    Assert.Empty(section.Gaps);
    Assert.Equal("I took a career break for family reasons.", section.AdditionalReasons);
  }
}
