namespace MntParser.Tests.Integration.Education;

[Trait("Category", "Integration")]
[Trait("Feature", "Education")]
[Trait("Infrastructure", "InProcess")]
public class ProfessionalDevelopmentTests
{
  [Fact]
  public void Parse_TrainingCourses_SeparatesCoursesAndLeavesInvalidMonthsUnset()
  {
    var pdf = ApplicationPdf.Create(
      "5. TRAINING & CONTINUED PROFESSIONAL DEVELOPMENT (CPD)",
      "Training Course/Title: First Aid",
      "Organising Body: Example Training",
      "Qualification: Certificate",
      "Date: May 2023",
      "Safeguarding", "Training Course/Title:",
      "South School", "Organising Body:",
      "Unknown", "Date:",
      "6. PROFESSIONAL BODIES MEMBERSHIP");

    var courses = MntApplication.Parse(pdf).TrainingAndCpd;

    Assert.Equal(["First Aid", "Safeguarding"], courses.Select(course => course.Title));
    Assert.Equal("Example Training", courses[0].OrganisingBody);
    Assert.Equal("Certificate", courses[0].Qualification);
    Assert.Equal("2023-05", courses[0].Date);
    Assert.Equal("South School", courses[1].OrganisingBody);
    Assert.Null(courses[1].Qualification);
    Assert.Null(courses[1].Date);
  }

  [Fact]
  public void Parse_LeadingMembershipLabels_JoinsWrappedNamesAndStopsAtNextBody()
  {
    var pdf = ApplicationPdf.Create(
      "6. PROFESSIONAL BODIES MEMBERSHIP",
      "Professional Body:", "Association of", "Science Tutors",
      "Membership Level:", "Fellow",
      "Date:", "3rd April, 2020",
      "Professional Body:", "Teaching Guild",
      "Membership Level:", "Associate",
      "Date:", "September 2022",
      "7. SUPPORTING STATEMENT",
      "I enjoy teaching.");

    var memberships = MntApplication.Parse(pdf).ProfessionalBodiesMembership;

    Assert.Equal([("Association of Science Tutors", "Fellow", "2020-04-03"), ("Teaching Guild", "Associate", "2022-09")],
      memberships.Select(record => (record.ProfessionalBody, record.MembershipLevel, record.Date)));
  }

  [Theory]
  [InlineData("14/06/2021", "2021-06-14")]
  [InlineData("Autumn 2021", "Autumn 2021")]
  public void Parse_TrailingMembershipLabels_NormalisesKnownDatesAndPreservesOtherText(string date, string expected)
  {
    var pdf = ApplicationPdf.Create(
      "6. PROFESSIONAL BODIES MEMBERSHIP",
      "Teaching Guild", "Professional Body:",
      "Member", "Membership Level:",
      date, "Date:");

    var document = MntApplication.Parse(pdf);

    var membership = Assert.Single(document.ProfessionalBodiesMembership);
    Assert.Equal("Teaching Guild", membership.ProfessionalBody);
    Assert.Equal("Member", membership.MembershipLevel);
    Assert.Equal(expected, membership.Date);
  }

  [Fact]
  public void Parse_InlineMembershipFields_KeepsDatesWithTheCorrectBody()
  {
    var pdf = ApplicationPdf.Create(
      "6. PROFESSIONAL BODIES MEMBERSHIP",
      "Professional Body: Example Institute", "Membership Level: Fellow", "Date: March 2022",
      "Professional Body: Teaching Guild", "Membership Level: Associate", "Date: June 2023");

    var memberships = MntApplication.Parse(pdf).ProfessionalBodiesMembership;

    Assert.Equal([("Example Institute", "Fellow", "2022-03"), ("Teaching Guild", "Associate", "2023-06")],
      memberships.Select(record => (record.ProfessionalBody, record.MembershipLevel, record.Date)));
  }

  [Fact]
  public void Parse_DateOnlyMembershipBeforeLeadingLabels_KeepsBothRecords()
  {
    var pdf = ApplicationPdf.Create(
      "6. PROFESSIONAL BODIES MEMBERSHIP",
      "Professional Body:", "Membership Level:", "Date:", "May 2024",
      "Professional Body:", "Teaching Guild", "Membership Level:", "Member", "Date:", "June 2023");

    var memberships = MntApplication.Parse(pdf).ProfessionalBodiesMembership;

    Assert.Equal([(null, null, "2024-05"), ("Teaching Guild", "Member", "2023-06")],
      memberships.Select(record => (record.ProfessionalBody, record.MembershipLevel, record.Date)));
  }

  [Fact]
  public void Parse_EmptyMembershipBeforeInlineFields_KeepsValuesWithTheNextBody()
  {
    var pdf = ApplicationPdf.Create(
      "6. PROFESSIONAL BODIES MEMBERSHIP",
      "Professional Body:", "Membership Level:", "Date:",
      "Professional Body: Teaching Guild", "Membership Level: Member", "Date: June 2023",
      "Example Institute", "Professional Body:", "Fellow", "Membership Level:", "May 2024", "Date:");

    var memberships = MntApplication.Parse(pdf).ProfessionalBodiesMembership;

    Assert.Equal([("Teaching Guild", "Member", "2023-06"), ("Example Institute", "Fellow", "2024-05")],
      memberships.Select(record => (record.ProfessionalBody, record.MembershipLevel, record.Date)));
  }

  [Fact]
  public void Parse_EmptyAndIncompleteMemberships_ReturnsOnlyPopulatedRecordsWithAllLabels()
  {
    var pdf = ApplicationPdf.Create(
      "6. PROFESSIONAL BODIES MEMBERSHIP",
      "Professional Body:", "Membership Level:", "Date:",
      "Professional Body:", "Teaching Guild",
      "Membership Level:", "Member",
      "Date:", "June 2023",
      "Professional Body:", "Incomplete");

    var document = MntApplication.Parse(pdf);

    var membership = Assert.Single(document.ProfessionalBodiesMembership);
    Assert.Equal("Teaching Guild", membership.ProfessionalBody);
    Assert.Equal("Member", membership.MembershipLevel);
    Assert.Equal("2023-06", membership.Date);
  }
}
