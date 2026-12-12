namespace MntParser;

/// <summary>An application record with a start month, an end month and a stated duration.</summary>
public interface IDateRangeTarget
{
  /// <summary>Gets or sets the start month in <c>yyyy-MM</c> format.</summary>
  string? StartDate { get; set; }
  /// <summary>Gets or sets the end month in <c>yyyy-MM</c> format, or <see langword="null"/> for an ongoing or unknown end date.</summary>
  string? EndDate { get; set; }
  /// <summary>Gets or sets the duration as stated on the form.</summary>
  string? DurationText { get; set; }
}

/// <summary>The sections extracted from an application form.</summary>
public sealed class ExtractedApplicationDocument
{
  /// <summary>Gets the applicant's name and sponsorship details.</summary>
  public ApplicantRecord Applicant { get; init; } = new();
  /// <summary>Gets the jobs in the applicant's employment history.</summary>
  public List<EmploymentRecord> EmploymentHistory { get; init; } = [];
  /// <summary>Gets the gaps in employment and any additional explanations.</summary>
  public EmploymentGapSection EmploymentGaps { get; init; } = new();
  /// <summary>Gets the applicant's university degrees and diplomas.</summary>
  public List<UniversityDegreeRecord> UniversityDegrees { get; init; } = [];
  /// <summary>Gets the applicant's secondary and further education records.</summary>
  public List<SecondaryEducationRecord> SecondaryEducationHistory { get; init; } = [];
  /// <summary>Gets the applicant's training and continuing professional development records.</summary>
  public List<TrainingRecord> TrainingAndCpd { get; init; } = [];
  /// <summary>Gets the applicant's professional body memberships.</summary>
  public List<ProfessionalBodyMembershipRecord> ProfessionalBodiesMembership { get; init; } = [];
  /// <summary>Gets the supporting statement with blank lines between paragraphs.</summary>
  public string? SupportingStatement { get; init; }
  /// <summary>Gets whether the applicant is applying for part-time work or a job share.</summary>
  public bool? PartTimeOrJobShare { get; init; }
  /// <summary>Gets the applicant's teaching qualifications and regulatory declarations.</summary>
  public TeacherStatusRecord TeacherStatus { get; init; } = new();
  /// <summary>Gets the applicant's declarations about the organisation and other work commitments.</summary>
  public AdditionalInformationRecord AdditionalInformation { get; init; } = new();
}

/// <summary>Personal details extracted from the application.</summary>
public sealed class ApplicantRecord
{
  /// <summary>Gets or sets the applicant's title.</summary>
  public string? Title { get; set; }
  /// <summary>Gets or sets the applicant's first name or names.</summary>
  public string? FirstName { get; set; }
  /// <summary>Gets or sets the applicant's surname or surnames.</summary>
  public string? LastName { get; set; }
  /// <summary>Gets or sets the applicant's preferred name.</summary>
  public string? PreferredName { get; set; }
  /// <summary>Gets or sets whether the applicant requires sponsorship to work in the UK.</summary>
  public bool? RequiresUkSponsorship { get; set; }
}

/// <summary>A job in the applicant's employment history.</summary>
public sealed class EmploymentRecord : IDateRangeTarget
{
  /// <summary>Gets or sets the name of the employer.</summary>
  public string? Employer { get; set; }
  /// <summary>Gets or sets the job title.</summary>
  public string? JobTitle { get; set; }
  /// <summary>Gets or sets the main duties with list items marked by a leading hyphen.</summary>
  public string? MainDuties { get; set; }
  /// <summary>Gets or sets the applicant's reason for leaving the job.</summary>
  public string? ReasonForLeaving { get; set; }
  /// <summary>Gets or sets the stated salary as text, including any currency symbol.</summary>
  public string? SalaryText { get; set; }
  /// <summary>Gets or sets the start month in <c>yyyy-MM</c> format.</summary>
  public string? StartDate { get; set; }
  /// <summary>Gets or sets the end month in <c>yyyy-MM</c> format, or <see langword="null"/> for an ongoing or unknown end date.</summary>
  public string? EndDate { get; set; }
  /// <summary>Gets or sets the duration as stated on the form.</summary>
  public string? DurationText { get; set; }
}

/// <summary>The employment gaps and explanations reported on the form.</summary>
public sealed class EmploymentGapSection
{
  /// <summary>Gets the individual gaps in the applicant's employment history.</summary>
  public List<EmploymentGap> Gaps { get; init; } = [];
  /// <summary>Gets or sets the applicant's additional explanation of gaps in employment.</summary>
  public string? AdditionalReasons { get; set; }
}

/// <summary>A gap in the applicant's employment history.</summary>
public sealed class EmploymentGap : IDateRangeTarget
{
  /// <summary>Gets or sets the start month in <c>yyyy-MM</c> format.</summary>
  public string? StartDate { get; set; }
  /// <summary>Gets or sets the end month in <c>yyyy-MM</c> format.</summary>
  public string? EndDate { get; set; }
  /// <summary>Gets or sets the duration as stated on the form.</summary>
  public string? DurationText { get; set; }
  /// <summary>Gets or sets the description that follows the word <c>between</c> in the gap details.</summary>
  public string? BetweenDescription { get; set; }
  /// <summary>Gets or sets the applicant's explanation for the gap.</summary>
  public string? Reason { get; set; }
}

/// <summary>A university degree or diploma.</summary>
public sealed class UniversityDegreeRecord : IDateRangeTarget
{
  /// <summary>Gets or sets the name of the institution.</summary>
  public string? Institution { get; set; }
  /// <summary>Gets or sets the course name.</summary>
  public string? Course { get; set; }
  /// <summary>Gets or sets the qualification listed for the course.</summary>
  public string? Qualification { get; set; }
  /// <summary>Gets or sets the grade or classification.</summary>
  public string? Grade { get; set; }
  /// <summary>Gets or sets the start month in <c>yyyy-MM</c> format.</summary>
  public string? StartDate { get; set; }
  /// <summary>Gets or sets the end month in <c>yyyy-MM</c> format, or <see langword="null"/> for an ongoing or unknown end date.</summary>
  public string? EndDate { get; set; }
  /// <summary>Gets or sets the duration as stated on the form.</summary>
  public string? DurationText { get; set; }
}

/// <summary>A school or college attended by the applicant and the results listed for it.</summary>
public sealed class SecondaryEducationRecord : IDateRangeTarget
{
  /// <summary>Gets or sets the name of the school or college.</summary>
  public string? SchoolCollege { get; set; }
  /// <summary>Gets or sets the GCSE results or their equivalents.</summary>
  public IReadOnlyList<AcademicResultRecord> GcsesOrEquivalent { get; set; } = [];
  /// <summary>Gets or sets the A level results or their equivalents.</summary>
  public IReadOnlyList<AcademicResultRecord> ALevelsOrEquivalent { get; set; } = [];
  /// <summary>Gets or sets the text under the school's or college's <c>Other</c> heading.</summary>
  public string? Other { get; set; }
  /// <summary>Gets or sets the start month in <c>yyyy-MM</c> format.</summary>
  public string? StartDate { get; set; }
  /// <summary>Gets or sets the end month in <c>yyyy-MM</c> format, or <see langword="null"/> for an ongoing or unknown end date.</summary>
  public string? EndDate { get; set; }
  /// <summary>Gets or sets the duration as stated on the form.</summary>
  public string? DurationText { get; set; }
}

/// <summary>A subject and its grade or grades.</summary>
public sealed class AcademicResultRecord
{
  /// <summary>Gets the subject name.</summary>
  public string? Subject { get; init; }
  /// <summary>Gets the grade, grade range or list of grades as text.</summary>
  public string? Grade { get; init; }
}

/// <summary>A training course or continuing professional development activity.</summary>
public sealed class TrainingRecord
{
  /// <summary>Gets or sets the course or activity title.</summary>
  public string? Title { get; set; }
  /// <summary>Gets or sets the organisation that provided the training.</summary>
  public string? OrganisingBody { get; set; }
  /// <summary>Gets or sets the qualification listed for the training.</summary>
  public string? Qualification { get; set; }
  /// <summary>Gets or sets the training month in <c>yyyy-MM</c> format.</summary>
  public string? Date { get; set; }
}

/// <summary>Membership of a professional body.</summary>
public sealed class ProfessionalBodyMembershipRecord
{
  /// <summary>Gets or sets the name of the professional body.</summary>
  public string? ProfessionalBody { get; set; }
  /// <summary>Gets or sets the level of membership.</summary>
  public string? MembershipLevel { get; set; }
  /// <summary>Gets or sets the membership date in <c>yyyy-MM-dd</c> or <c>yyyy-MM</c> format, or the extracted text if unrecognised.</summary>
  public string? Date { get; set; }
}

/// <summary>The applicant's teaching status, qualifications and regulatory declarations.</summary>
public sealed class TeacherStatusRecord
{
  /// <summary>Gets or sets the qualified teacher status response, falling back to the work eligibility section.</summary>
  public string? QualifiedTeacherStatus { get; set; }
  /// <summary>Gets or sets the teacher reference number.</summary>
  public string? TeacherReferenceNumber { get; set; }
  /// <summary>Gets or sets the date the applicant attained qualified teacher status in <c>yyyy-MM-dd</c> or <c>yyyy-MM</c> format.</summary>
  public string? DateAttained { get; set; }
  /// <summary>Gets or sets the expected completion date in <c>yyyy-MM-dd</c> or <c>yyyy-MM</c> format.</summary>
  public string? ExpectedDateOfCompletion { get; set; }
  /// <summary>Gets or sets whether the applicant completed the statutory induction period.</summary>
  public bool? CompletedStatutoryInduction { get; set; }
  /// <summary>Gets or sets the applicant's response about recognition of an overseas teaching qualification in England.</summary>
  public string? OverseasQualificationRecognised { get; set; }
  /// <summary>Gets or sets whether the applicant is subject to a teacher prohibition order or interim prohibition order.</summary>
  public bool? SubjectToTeacherProhibitionOrder { get; set; }
  /// <summary>Gets or sets whether the applicant is subject to a General Teaching Council sanction or restriction.</summary>
  public bool? SubjectToTeachingCouncilSanction { get; set; }
}

/// <summary>The applicant's declarations about personal connections and work commitments.</summary>
public sealed class AdditionalInformationRecord
{
  /// <summary>Gets or sets whether the applicant has a family or personal connection to someone in the organisation.</summary>
  public bool? RelatedToOrganisation { get; set; }
  /// <summary>Gets or sets whether the organisation currently employs or engages the applicant or has done so in the past.</summary>
  public bool? PreviouslyEmployedByOrganisation { get; set; }
  /// <summary>Gets or sets whether the applicant would continue to hold another appointment if offered the job.</summary>
  public bool? HoldsOtherAppointment { get; set; }
  /// <summary>Gets or sets whether the applicant must give notice to their current employer.</summary>
  public bool? RequiresNotice { get; set; }
}

sealed class PdfPageContent
{
  public int Number { get; init; }
  public string ReadOrderText { get; init; } = string.Empty;
  public string ContentText { get; init; } = string.Empty;
  public IReadOnlyList<DocumentLine> Lines { get; init; } = [];
}

sealed class DocumentLine
{
  public int PageNumber { get; init; }
  public double Y { get; init; }
  public string Text { get; init; } = string.Empty;
}

sealed class PositionedWord(string text, double y, double x)
{
  public string Text { get; } = text;
  public double X { get; } = x;
  public double Y { get; } = y;
}
