namespace MntParser.Tests.Unit.Dates;

[Trait("Category", "Unit")]
[Trait("Feature", "Dates")]
public class DateRangeParsingTests
{
  [Theory]
  [InlineData("July 2021 June 2023 (2 years)", "2023-06", "2 years")]
  [InlineData("July 2021\nPRESENT ( 3 years  2 months )", null, "3 years 2 months")]
  public void ApplyMonthYearRange_CompleteRange_SetsDatesAndReportedDuration(string range, string? end, string duration)
  {
    var record = new EmploymentRecord { EndDate = "2022-01" };

    DateRangeParsing.ApplyMonthYearRange(record, range);

    Assert.Equal("2021-07", record.StartDate);
    Assert.Equal(end, record.EndDate);
    Assert.Equal(duration, record.DurationText);
  }

  [Theory]
  [InlineData(null)]
  [InlineData("  ")]
  [InlineData("September 2020 June 2023")]
  [InlineData("September 2020 (3 years)")]
  public void ApplyMonthYearRange_IncompleteRange_LeavesExistingValuesUntouched(string? range)
  {
    var record = new UniversityDegreeRecord { StartDate = "2018-09", EndDate = "2019-08", DurationText = "1 year" };

    DateRangeParsing.ApplyMonthYearRange(record, range);

    Assert.Equal("2018-09", record.StartDate);
    Assert.Equal("2019-08", record.EndDate);
    Assert.Equal("1 year", record.DurationText);
  }
}
