namespace MntParser.Tests.Unit.Fields;

[Trait("Category", "Unit")]
[Trait("Feature", "Fields")]
public class ValueParsingTests
{
  [Theory]
  [InlineData("Yes", true)]
  [InlineData("No", false)]
  [InlineData(" yEs,\nsubject to approval", true)]
  [InlineData("\tNO - already completed", false)]
  [InlineData("Unsure", null)]
  [InlineData(" \r\n", null)]
  [InlineData(null, null)]
  public void ParseYesNo_ApplicationAnswer_ReturnsNullableDecision(string? answer, bool? expected)
  {
    var result = ValueParsing.ParseYesNo(answer);

    Assert.Equal(expected, result);
  }
}
