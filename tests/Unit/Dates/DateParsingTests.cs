namespace MntParser.Tests.Unit.Dates;

[Trait("Category", "Unit")]
[Trait("Feature", "Dates")]
public class DateParsingTests
{
  [Theory]
  [InlineData("  February 2024  ", "2024-02")]
  [InlineData("december 2020", "2020-12")]
  [InlineData("January", null)]
  [InlineData("01/02/2024", null)]
  [InlineData(null, null)]
  public void ParseMonthYear_ApplicationDate_AcceptsOnlyMonthAndYear(string? value, string? expected)
  {
    var result = DateParsing.ParseMonthYear(value);

    Assert.Equal(expected, result);
  }

  [Theory]
  [InlineData("January 1st, 2023", "2023-01-01")]
  [InlineData("2nd March, 2020", "2020-03-02")]
  [InlineData(" June 23RD, 2022 ", "2022-06-23")]
  [InlineData("29th February, 2024", "2024-02-29")]
  [InlineData("03-04-2005", "2005-04-03")]
  [InlineData("7-9-2019", "2019-09-07")]
  [InlineData("15/02/24", "2024-02-15")]
  [InlineData("8/4/23", "2023-04-08")]
  [InlineData("02/03/2021", "2021-03-02")]
  [InlineData("1/7/2024", "2024-07-01")]
  [InlineData("November 2022", "2022-11")]
  public void ParseFlexibleDate_SupportedFormat_PreservesDatePrecision(string value, string expected)
  {
    var result = DateParsing.ParseFlexibleDate(value);

    Assert.Equal(expected, result);
  }

  [Theory]
  [InlineData(null)]
  [InlineData(" ")]
  [InlineData("29/02/2023")]
  [InlineData("Pending")]
  public void ParseFlexibleDate_MissingOrInvalidDate_ReturnsNull(string? value)
  {
    var result = DateParsing.ParseFlexibleDate(value);

    Assert.Null(result);
  }
}
