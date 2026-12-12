using System.Text.RegularExpressions;

namespace MntParser.Tests.Unit.Fields;

[Trait("Category", "Unit")]
[Trait("Feature", "Fields")]
public partial class OrderedFieldParserTests
{
  [Fact]
  public void Parse_SplitLabelsAndValues_RecognisesLabelsAndPreservesWordBoundaries()
  {
    const string section = "First\nNAME : Jo   Anne  La st Name:\tVan\r\nDyke";

    var fields = OrderedFieldParser.Parse(section, "First Name:", "Middle Name:", "Last Name:");

    Assert.Equal("Jo Anne", fields["first name:"]);
    Assert.DoesNotContain("Middle Name:", fields);
    Assert.Equal("Van Dyke", fields["Last Name:"]);
  }

  [Fact]
  public void Parse_AdjacentAndTrailingLabels_RecordsEmptyAnswersAsNull()
  {
    var fields = OrderedFieldParser.Parse("Title: Name: Alex Preferred Name:   ", "Title:", "Name:", "Preferred Name:");

    Assert.Null(fields["Title:"]);
    Assert.Equal("Alex", fields["Name:"]);
    Assert.Null(fields["Preferred Name:"]);
  }

  [Fact]
  public void Parse_EarlierOccurrenceOfLaterLabel_OnlyMatchesInRequestedOrder()
  {
    var fields = OrderedFieldParser.Parse("Grade: previous Course: Maths Grade: A", "Course:", "Grade:");

    Assert.Equal("Maths", fields["Course:"]);
    Assert.Equal("A", fields["Grade:"]);
  }

  [Theory]
  [InlineData("Worked at Example School?: Yes Reason: Summer cover", "Yes", "Summer cover")]
  [InlineData("WORKED AT\nNorth Academy ?: Reason:", null, null)]
  public void ParseRegex_VariableOrganisationName_SeparatesAnswersByMatchedLabel(string section, string? answer, string? reason)
  {
    var fields = OrderedFieldParser.ParseRegex(section, ("Employed", EmploymentLabel()), ("Reason", ReasonLabel()));

    Assert.Equal(answer, fields["employed"]);
    Assert.Equal(reason, fields["Reason"]);
  }

  [GeneratedRegex(@"Workedat.+?\?:", RegexOptions.IgnoreCase)]
  private static partial Regex EmploymentLabel();

  [GeneratedRegex("Reason:")]
  private static partial Regex ReasonLabel();
}
