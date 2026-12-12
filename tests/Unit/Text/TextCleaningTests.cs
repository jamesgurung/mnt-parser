namespace MntParser.Tests.Unit.Text;

[Trait("Category", "Unit")]
[Trait("Feature", "Text")]
public class TextCleaningTests
{
  [Theory]
  [InlineData(null, "")]
  [InlineData(" \t\r\n", "")]
  [InlineData("  Led\r\nclubs ,\t  trips\u00ADand visits ! ", "Led clubs, trips and visits!")]
  [InlineData("English ( GCSE ) [ A* ]", "English (GCSE) [A*]")]
  [InlineData("\uFB01rst \uFB02oor", "first floor")]
  [InlineData("quali\u00B4\u00BC\u00FCed", "qualified")]
  [InlineData("Teacher\u00D4\u00C7\u00D6s \u00D4\u00C7\u00A3guide\u00D4\u00C7\u00A5", "Teacher's \"guide\"")]
  [InlineData("\u00C2\u00A310\u00D4\u00C7\u00F6\u252C\u00FA20", "£10-£20")]
  public void NormalizeInline_PdfText_CleansSpacingAndEncodedCharacters(string? value, string expected)
  {
    var result = TextCleaning.NormalizeInline(value);

    Assert.Equal(expected, result);
  }

  [Fact]
  public void NormalizeParagraphText_LargeLineGap_SeparatesParagraphsAndJoinsWrappedWords()
  {
    DocumentLine[] lines =
    [
      Line("I supported cross-", 700),
      Line("curricular planning", 688),
      Line(", including trips.", 676),
      Line("I led a club", 652),
      Line("for new pupils.", 640)
    ];

    var result = TextCleaning.NormalizeParagraphText(lines);

    Assert.Equal("I supported cross-curricular planning, including trips.\n\nI led a club for new pupils.", result);
  }

  [Fact]
  public void NormalizeParagraphText_HeadingBetweenSentences_KeepsHeadingSeparate()
  {
    DocumentLine[] lines = [Line("I mentor staff.", 700), Line("Skills and Experience", 686), Line("I teach maths.", 672)];

    var result = TextCleaning.NormalizeParagraphText(lines);

    Assert.Equal("I mentor staff.\n\nSkills and Experience\n\nI teach maths.", result);
  }

  [Theory]
  [InlineData("I taught", "English for two years.", "I taught English for two years.")]
  [InlineData("I taught English.", "I also ran a club.", "I taught English.\n\nI also ran a club.")]
  [InlineData("I worked with Dr.", "and Mrs. Example.", "I worked with Dr. and Mrs. Example.")]
  public void NormalizeParagraphText_PageBreak_SplitsOnlyAtLikelyParagraphBoundary(string before, string after, string expected)
  {
    DocumentLine[] lines = [Line(before, 50), Line(after, 750, page: 2)];

    var result = TextCleaning.NormalizeParagraphText(lines);

    Assert.Equal(expected, result);
  }

  [Theory]
  [InlineData("•")]
  [InlineData("-")]
  [InlineData("*")]
  [InlineData("1.")]
  [InlineData("a)")]
  public void NormalizeStructuredText_WrappedListItems_NormalisesMarkersAndSpacing(string marker)
  {
    DocumentLine[] lines =
    [
      Line("My duties included:", 700),
      Line($"{marker} Planning lessons", 685),
      Line("for all ages", 670),
      Line("• Coaching colleagues", 655),
      Line("I also ran a club.", 625)
    ];

    var result = TextCleaning.NormalizeStructuredText(lines);

    Assert.Equal("My duties included:\n\n- Planning lessons for all ages\n- Coaching colleagues\n\nI also ran a club.", result);
  }

  [Fact]
  public void NormalizeParagraphText_ListMarkersInProse_PreservesOriginalMarkers()
  {
    DocumentLine[] lines = [Line("I taught", 700), Line("1. Maths", 686), Line("2. Science", 672)];

    var result = TextCleaning.NormalizeParagraphText(lines);

    Assert.Equal("I taught 1. Maths 2. Science", result);
  }

  [Fact]
  public void NormalizeText_BlankLines_ReturnsNullForBothBlockFormats()
  {
    DocumentLine[] lines = [Line(" ", 700), Line("\t", 686)];

    Assert.Null(TextCleaning.NormalizeParagraphText(lines));
    Assert.Null(TextCleaning.NormalizeStructuredText(lines));
  }

  private static DocumentLine Line(string text, int y, int page = 1) => new() { Text = text, Y = y, PageNumber = page };
}
