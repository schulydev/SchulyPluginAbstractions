namespace Schuly.Plugin.Abstractions
{
    public sealed record SchoolRecord(string Name, string? Website = null, string? LogoUrl = null);

    public sealed record StudentRecord
    {
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? Email { get; init; }
        public string? PrivateEmail { get; init; }
        public string? PhoneNumber { get; init; }
        public string? Street { get; init; }
        public string? City { get; init; }
        public string? Zip { get; init; }
        public DateOnly? Birthday { get; init; }
        public DateOnly? EntryDate { get; init; }
        public DateOnly? LeaveDate { get; init; }
        public string? ProfilePictureUrl { get; init; }
    }

    public enum AgendaKind
    {
        Event = 0,
        Lesson = 1,
        Test = 2,
        Holiday = 3,
    }

    /// <summary>A timetable entry. A date-only entry (e.g. a holiday) starts at UTC midnight of its day.</summary>
    public sealed record AgendaRecord(string ExternalId, AgendaKind Kind, string Title, DateTimeOffset Start, DateTimeOffset? End = null, string? Place = null, string? Description = null);

    /// <summary>A grade for one exam. <see cref="Subject"/> becomes the class, <see cref="ExamName"/> the exam within it.</summary>
    public sealed record GradeRecord(string ExternalId, string Subject, string ExamName, decimal Score, decimal Weight = 1, DateOnly? ExamDate = null)
    {
        /// <summary>The class average the school reports for the exam, when it publishes one.</summary>
        public decimal? ClassAverage { get; init; }

        /// <summary>The school classes the course is taught to (e.g. BW23a), when the school says; Schuly uses them to file the grade under the right class.</summary>
        public IReadOnlyList<string>? ClassNames { get; init; }
    }

    /// <summary>An exam that may not have a grade yet. Matches the exam a <see cref="GradeRecord"/> with the same <see cref="Subject"/> and <see cref="Name"/> creates.</summary>
    public sealed record ExamRecord(string Subject, string Name, DateOnly Date)
    {
        public string? Description { get; init; }

        /// <summary>The class average the school reports for the exam, when it publishes one.</summary>
        public decimal? ClassAverage { get; init; }
    }

    public sealed record AbsenceRecord(string ExternalId, DateTimeOffset From, DateTimeOffset Until, string? Reason = null, bool IsLate = false)
    {
        /// <summary>Whether the school has accepted an excuse; null when it doesn't say.</summary>
        public bool? IsExcused { get; init; }

        /// <summary>Time of day as the school sent it (HH:mm); null when it only gives dates.</summary>
        public string? StartTime { get; init; }

        public string? EndTime { get; init; }

        /// <summary>The parents' confirmation step, as the school words it.</summary>
        public string? ParentStatus { get; init; }

        public DateOnly? ParentStatusDate { get; init; }

        /// <summary>The training company's confirmation step, as the school words it.</summary>
        public string? TrainerStatus { get; init; }

        public DateOnly? TrainerStatusDate { get; init; }

        public string? TrainerComment { get; init; }

        /// <summary>The student's own comment on the absence.</summary>
        public string? Comment { get; init; }

        /// <summary>The last day to excuse it, when the school sets one.</summary>
        public DateOnly? ExcuseDeadline { get; init; }

        public int? Lessons { get; init; }
    }

    /// <summary>A semester report (Zeugnis). <see cref="SchoolYearStart"/> is the year the school year begins (2025 for 25/26); <see cref="SemesterHalf"/> is 1 or 2.</summary>
    public sealed record SemesterReportRecord(string ProgramCode, int SchoolYearStart, int SemesterHalf, string ClassName, IReadOnlyList<SemesterSubjectRecord> Subjects, string? PromotionDecision = null, decimal? GradeAverage = null, int? ExcusedAbsences = null, int? UnexcusedAbsences = null);

    /// <summary>One subject on a report: a numeric <see cref="Grade"/>, or a <see cref="Marker"/> such as "disp" when there is none.</summary>
    public sealed record SemesterSubjectRecord(string SubjectCode, string SubjectName, decimal? Grade = null, string? Marker = null, string? SubjectTypeMarker = null);

    /// <summary>A student document; <see cref="File"/> is what <see cref="IPluginFileStore.SaveAsync"/> returned, if the file was downloaded.</summary>
    public sealed record DocumentRecord(string ExternalId, string Title, string? FileName = null, string? Category = null, string? Comment = null, string? EnteredBy = null, StoredFile? File = null);
}
