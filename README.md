# MNT Parser .NET SDK

Parse structured data from PDF application documents.

## Data model

### `ExtractedApplicationDocument`

| Property | Type |
| --- | --- |
| `Applicant` | `ApplicantRecord` |
| `EmploymentHistory` | `List<EmploymentRecord>` |
| `EmploymentGaps` | `EmploymentGapSection` |
| `UniversityDegrees` | `List<UniversityDegreeRecord>` |
| `SecondaryEducationHistory` | `List<SecondaryEducationRecord>` |
| `TrainingAndCpd` | `List<TrainingRecord>` |
| `ProfessionalBodiesMembership` | `List<ProfessionalBodyMembershipRecord>` |
| `SupportingStatement` | `string?` |
| `PartTimeOrJobShare` | `bool?` |
| `TeacherStatus` | `TeacherStatusRecord` |
| `AdditionalInformation` | `AdditionalInformationRecord` |

### `ApplicantRecord`

| Property | Type |
| --- | --- |
| `Title` | `string?` |
| `FirstName` | `string?` |
| `LastName` | `string?` |
| `PreferredName` | `string?` |
| `RequiresUkSponsorship` | `bool?` |

### `EmploymentRecord`

| Property | Type |
| --- | --- |
| `Employer` | `string?` |
| `JobTitle` | `string?` |
| `MainDuties` | `string?` |
| `ReasonForLeaving` | `string?` |
| `SalaryText` | `string?` |
| `StartDate` | `string?` |
| `EndDate` | `string?` |
| `DurationText` | `string?` |

### `EmploymentGapSection`

| Property | Type |
| --- | --- |
| `Gaps` | `List<EmploymentGap>` |
| `AdditionalReasons` | `string?` |

#### `EmploymentGap`

| Property | Type |
| --- | --- |
| `StartDate` | `string?` |
| `EndDate` | `string?` |
| `DurationText` | `string?` |
| `BetweenDescription` | `string?` |
| `Reason` | `string?` |

### `UniversityDegreeRecord`

| Property | Type |
| --- | --- |
| `Institution` | `string?` |
| `Course` | `string?` |
| `Qualification` | `string?` |
| `Grade` | `string?` |
| `StartDate` | `string?` |
| `EndDate` | `string?` |
| `DurationText` | `string?` |

### `SecondaryEducationRecord`

| Property | Type |
| --- | --- |
| `SchoolCollege` | `string?` |
| `GcsesOrEquivalent` | `IReadOnlyList<AcademicResultRecord>` |
| `ALevelsOrEquivalent` | `IReadOnlyList<AcademicResultRecord>` |
| `Other` | `string?` |
| `StartDate` | `string?` |
| `EndDate` | `string?` |
| `DurationText` | `string?` |

#### `AcademicResultRecord`

| Property | Type |
| --- | --- |
| `Subject` | `string?` |
| `Grade` | `string?` |

### `TrainingRecord`

| Property | Type |
| --- | --- |
| `Title` | `string?` |
| `OrganisingBody` | `string?` |
| `Qualification` | `string?` |
| `Date` | `string?` |

### `ProfessionalBodyMembershipRecord`

| Property | Type |
| --- | --- |
| `ProfessionalBody` | `string?` |
| `MembershipLevel` | `string?` |
| `Date` | `string?` |

### `TeacherStatusRecord`

| Property | Type |
| --- | --- |
| `QualifiedTeacherStatus` | `string?` |
| `TeacherReferenceNumber` | `string?` |
| `DateAttained` | `string?` |
| `ExpectedDateOfCompletion` | `string?` |
| `CompletedStatutoryInduction` | `bool?` |
| `OverseasQualificationRecognised` | `string?` |
| `SubjectToTeacherProhibitionOrder` | `bool?` |
| `SubjectToTeachingCouncilSanction` | `bool?` |

### `AdditionalInformationRecord`

| Property | Type |
| --- | --- |
| `RelatedToOrganisation` | `bool?` |
| `PreviouslyEmployedByOrganisation` | `bool?` |
| `HoldsOtherAppointment` | `bool?` |
| `RequiresNotice` | `bool?` |

### `IDateRangeTarget`

`EmploymentRecord`, `EmploymentGap`, `UniversityDegreeRecord` and `SecondaryEducationRecord` implement this interface. `EndDate` is `null` for an ongoing period marked `Present` or when the end date is unknown. `DurationText` preserves the stated duration.

| Property | Type |
| --- | --- |
| `StartDate` | `string?` |
| `EndDate` | `string?` |
| `DurationText` | `string?` |
