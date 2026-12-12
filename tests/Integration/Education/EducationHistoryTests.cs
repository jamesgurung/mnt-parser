namespace MntParser.Tests.Integration.Education;

[Trait("Category", "Integration")]
[Trait("Feature", "Education")]
[Trait("Infrastructure", "InProcess")]
public class EducationHistoryTests
{
  [Fact]
  public void Parse_MultipleDegrees_AssociatesGradesAndDatesWithTheCorrectInstitution()
  {
    var pdf = ApplicationPdf.Create(
      "3. UNIVERSITY DEGREES & DIPLOMAS",
      "Institution: North University",
      "Course: Applied Physics",
      "Qualification: BSc",
      "Grade: First",
      "Start Date: September 2018 End Date: June 2021 (3 years)",
      "South University", "Institution:",
      "Secondary Science", "Course:",
      "PGCE", "Qualification:",
      "4. SECONDARY/FURTHER EDUCATION");

    var degrees = MntApplication.Parse(pdf).UniversityDegrees;

    Assert.Equal(["North University", "South University"], degrees.Select(degree => degree.Institution));
    Assert.Equal("Applied Physics", degrees[0].Course);
    Assert.Equal("BSc", degrees[0].Qualification);
    Assert.Equal("First", degrees[0].Grade);
    Assert.Equal("2018-09", degrees[0].StartDate);
    Assert.Equal("2021-06", degrees[0].EndDate);
    Assert.Equal("3 years", degrees[0].DurationText);
    Assert.Equal("Secondary Science", degrees[1].Course);
    Assert.Equal("PGCE", degrees[1].Qualification);
    Assert.Null(degrees[1].Grade);
    Assert.Null(degrees[1].StartDate);
  }

  [Fact]
  public void Parse_MultipleSchools_SeparatesExamGroupsAndKeepsOtherQualificationsWithinEachSchool()
  {
    var pdf = ApplicationPdf.Create(
      "4. SECONDARY/FURTHER EDUCATION",
      "School/College: North",
      "Community School",
      "Start Date: September 2011 End Date: June 2016 (5 years)",
      "GCSEs or Equivalent:",
      "English Language A*",
      "Combined Science 8 - 7",
      "Ungraded",
      "GCE 'A' Level or Equivalent:",
      "Other:",
      "Music certificate.",
      "School/College: South College",
      "GCSEs or Equivalent:",
      "GCE 'A' Level or Equivalent:",
      "Further Mathematics A",
      "Applied Science B, C",
      "Other:",
      "5. TRAINING & CONTINUED PROFESSIONAL DEVELOPMENT (CPD)");

    var schools = MntApplication.Parse(pdf).SecondaryEducationHistory;

    Assert.Equal(["North Community School", "South College"], schools.Select(school => school.SchoolCollege));
    Assert.Equal("2011-09", schools[0].StartDate);
    Assert.Equal("2016-06", schools[0].EndDate);
    Assert.Equal("5 years", schools[0].DurationText);
    Assert.Equal([("English Language", "A*"), ("Combined Science", "8 - 7")],
      schools[0].GcsesOrEquivalent.Select(result => (result.Subject, result.Grade)));
    Assert.Empty(schools[0].ALevelsOrEquivalent);
    Assert.Equal("Music certificate.", schools[0].Other);
    Assert.Empty(schools[1].GcsesOrEquivalent);
    Assert.Equal([("Further Mathematics", "A"), ("Applied Science", "B, C")],
      schools[1].ALevelsOrEquivalent.Select(result => (result.Subject, result.Grade)));
    Assert.Null(schools[1].Other);
  }
}
