using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Exemptions;
using HT.Domain.Feedback;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Suggestions;
using HT.Persistence.Feedback;
using HT.Persistence.Goals;
using HT.Persistence.Habits;
using HT.Persistence.Identity;
using HT.Persistence.Records;
using HT.Persistence.Suggestions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace HT.Persistence;

/// <summary>
/// Identity's user tables (no role tables, research R-02), the habit tables of slice 2, the goal tables of slice 4 and
/// the record and note tables of slice 5 and the excusal and pause tables of slice 7; slice 9's participation columns on
/// the user table; slice 10's habit suggestion table and its order sequence; slice 11's deactivation columns on the user
/// table and the feedback table.
/// </summary>
internal sealed class HtDbContext(DbContextOptions<HtDbContext> options)
    : IdentityUserContext<HtUser, Guid>(options)
{
    /// <summary>A binary collation, so a unique index compares exactly what the domain's equality compares (research R-04, R-03).</summary>
    public const string BinaryCollation = "Latin1_General_100_BIN2";

    /// <summary>The length of a named time zone column (data-model.md "Tables").</summary>
    public const int TimeZoneMaxLength = 64;

    /// <summary>Slice 9 (data-model.md "Tables"): the filtered unique index on the public display name's key.</summary>
    public const string PublicDisplayNameKeyIndex = "IX_AspNetUsers_PublicDisplayNameKey";

    /// <summary>Slice 10 (data-model.md "Tables"): the filtered unique index that allows one waiting suggestion per custom habit.</summary>
    public const string HabitSuggestionWaitingIndex = "IX_HabitSuggestions_CustomHabitId_Waiting";

    /// <summary>The unique index on a catalog habit's name key (slice 2; named here for slice 10's decisions).</summary>
    public const string CatalogHabitNameKeyIndex = "IX_CatalogHabits_NameKey";

    /// <summary>Slice 10 (data-model.md "Tables", research R-01): the sequence that orders suggestions sent and decisions stored.</summary>
    public const string HabitSuggestionOrderSequence = "HabitSuggestionOrder";

    /// <summary>Slice 11 (data-model.md "Tables"): both deactivation columns null (Active) or both set.</summary>
    public const string DeactivationCheckConstraint = "CK_AspNetUsers_Deactivation";

    private const string McpTokenSlotCheckConstraint = "CK_AspNetUsers_McpTokenSlot";
    private const string McpTokenVerifierIndex = "IX_AspNetUsers_McpTokenVerifier";

    /// <summary>Slice 11 (data-model.md "Tables"): a feedback topic is 0 to 3.</summary>
    public const string FeedbackTopicCheckConstraint = "CK_Feedback_Topic";

    public DbSet<CatalogHabitRow> CatalogHabits => Set<CatalogHabitRow>();

    public DbSet<CustomHabitRow> CustomHabits => Set<CustomHabitRow>();

    public DbSet<GoalRow> Goals => Set<GoalRow>();

    public DbSet<GoalSettingsVersionRow> GoalSettingsVersions => Set<GoalSettingsVersionRow>();

    public DbSet<GoalAttemptRow> GoalAttempts => Set<GoalAttemptRow>();

    public DbSet<GoalRecordRow> GoalRecords => Set<GoalRecordRow>();

    public DbSet<GoalNoteRow> GoalNotes => Set<GoalNoteRow>();

    public DbSet<GoalExcusalRow> GoalExcusals => Set<GoalExcusalRow>();

    public DbSet<GoalPauseRow> GoalPauses => Set<GoalPauseRow>();

    public DbSet<HabitSuggestionRow> HabitSuggestions => Set<HabitSuggestionRow>();

    public DbSet<FeedbackRow> Feedback => Set<FeedbackRow>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<HtUser>(user =>
        {
            user.Property(u => u.NormalizedUserName).UseCollation(BinaryCollation);
            user.Property(u => u.NormalizedEmail).UseCollation(BinaryCollation);

            user.Property(u => u.Role)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            user.Property(u => u.FailedSignInCount).HasDefaultValue(0);

            // Only TrySaveSignInBlockAsync writes the block; UserManager.UpdateAsync never overwrites it (research R-05).
            user.Property(u => u.FailedSignInCount).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.Property(u => u.SignInBlockedSince).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

            // Slice 4 (research R-04, R-08): written at insert, then only by the stores' conditional statements, so a
            // stale user saved by Identity's full-row update never rolls back the zone, the name or the revision.
            user.Property(u => u.TimeZone).HasMaxLength(TimeZoneMaxLength);
            user.Property(u => u.Name).HasMaxLength(AccountName.MaxLength);
            user.Property(u => u.GoalsRevision).HasDefaultValue(0);
            user.Property(u => u.TimeZone).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.Property(u => u.Name).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.Property(u => u.CreatedAt).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.Property(u => u.GoalsRevision).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

            // Slice 9 (data-model.md "Tables", research R-01): consent and the kept public display name with its key,
            // written at insert and then only by the community store's conditional statement, so a stale user saved by
            // Identity's full-row update never rolls participation back. One account per key, also for a former
            // participant (D-5, HP-010).
            user.Property(u => u.TakesPartInCommunity).HasDefaultValue(false);
            user.Property(u => u.PublicDisplayName).HasMaxLength(PublicDisplayName.MaxLength);
            user.Property(u => u.PublicDisplayNameKey).HasMaxLength(PublicDisplayName.MaxLength).UseCollation(BinaryCollation);
            user.HasIndex(u => u.PublicDisplayNameKey)
                .IsUnique()
                .HasDatabaseName(PublicDisplayNameKeyIndex)
                .HasFilter("[PublicDisplayNameKey] IS NOT NULL");
            user.Property(u => u.TakesPartInCommunity).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.Property(u => u.PublicDisplayName).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.Property(u => u.PublicDisplayNameKey).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

            // Slice 11 (data-model.md "Tables", research R-01, R-02): the deactivation, written only by the account
            // administration store's conditional statements and demo administration loading's insert, so Identity's
            // full-row update never writes it; both null (Active) or both set.
            user.Property(u => u.DeactivationReason).HasMaxLength(DeactivationReason.MaxLength);
            user.Property(u => u.DeactivatedAt).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.Property(u => u.DeactivationReason).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.ToTable(table => table.HasCheckConstraint(
                DeactivationCheckConstraint,
                "([DeactivatedAt] IS NULL AND [DeactivationReason] IS NULL) OR ([DeactivatedAt] IS NOT NULL AND [DeactivationReason] IS NOT NULL)"));

            user.Property(u => u.McpTokenVerifier).HasColumnType("binary(32)").Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.Property(u => u.McpTokenIssuedAt).HasColumnType("datetimeoffset(7)").Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.Property(u => u.McpTokenExpiresAt).HasColumnType("datetimeoffset(7)").Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            user.HasIndex(u => u.McpTokenVerifier)
                .IsUnique()
                .HasDatabaseName(McpTokenVerifierIndex)
                .HasFilter("[McpTokenVerifier] IS NOT NULL");
            user.ToTable(table => table.HasCheckConstraint(
                McpTokenSlotCheckConstraint,
                "([McpTokenVerifier] IS NULL AND [McpTokenIssuedAt] IS NULL AND [McpTokenExpiresAt] IS NULL) OR " +
                "([McpTokenVerifier] IS NOT NULL AND [McpTokenIssuedAt] IS NOT NULL AND [McpTokenExpiresAt] IS NOT NULL)"));
        });

        // No check constraints and no default values: the rules live in HT.Domain (data-model.md, ADR 0011).
        builder.Entity<CatalogHabitRow>(habit =>
        {
            habit.ToTable("CatalogHabits");
            habit.HasKey(h => h.Id);
            habit.Property(h => h.Id).ValueGeneratedNever();
            habit.Property(h => h.Name).HasMaxLength(HabitName.MaxLength).IsRequired();
            habit.Property(h => h.NameKey).HasMaxLength(HabitName.MaxLength).IsRequired().UseCollation(BinaryCollation);
            habit.HasIndex(h => h.NameKey).IsUnique().HasDatabaseName(CatalogHabitNameKeyIndex);
            habit.Property(h => h.Description).HasMaxLength(HabitDefinition.DescriptionMaxLength);
            habit.Property(h => h.Category).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            habit.Property(h => h.Intent).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            habit.Property(h => h.Icon).HasMaxLength(32).IsUnicode(false).IsRequired();
            habit.Property(h => h.State).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();

            habit.OwnsMany(h => h.SuggestedStartingGoals, goal =>
            {
                goal.ToTable("CatalogHabitSuggestedStartingGoals");
                goal.WithOwner().HasForeignKey("CatalogHabitId");
                goal.HasKey("CatalogHabitId", nameof(SuggestedStartingGoalRow.Position));
                goal.Property(g => g.Position).ValueGeneratedNever();
                goal.Property(g => g.BuildOrReduce).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
                goal.Property(g => g.Measurement).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
                goal.Property(g => g.CountUnit).HasMaxLength(SuggestedStartingGoal.CountUnitMaxLength);
                goal.Property(g => g.DurationUnit).HasConversion<string>().HasMaxLength(16).IsUnicode(false);
                goal.Property(g => g.ScheduleKind).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
                goal.Property(g => g.Period).HasConversion<string>().HasMaxLength(16).IsUnicode(false);
            });
        });

        builder.Entity<CustomHabitRow>(habit =>
        {
            habit.ToTable("CustomHabits");
            habit.HasKey(h => h.Id);
            habit.Property(h => h.Id).ValueGeneratedNever();
            habit.HasOne<HtUser>().WithMany().HasForeignKey(h => h.OwnerId).OnDelete(DeleteBehavior.Cascade);
            habit.Property(h => h.Name).HasMaxLength(HabitName.MaxLength).IsRequired();
            habit.Property(h => h.NameKey).HasMaxLength(HabitName.MaxLength).IsRequired().UseCollation(BinaryCollation);
            habit.HasIndex(h => new { h.OwnerId, h.NameKey }).IsUnique().HasDatabaseName("IX_CustomHabits_OwnerId_NameKey");
            habit.Property(h => h.Description).HasMaxLength(HabitDefinition.DescriptionMaxLength);
            habit.Property(h => h.Category).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            habit.Property(h => h.Intent).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            habit.Property(h => h.Icon).HasMaxLength(32).IsUnicode(false).IsRequired();
        });

        // Slice 4 (data-model.md "Tables"): no check constraints and no default values but the identity column.
        builder.Entity<GoalRow>(goal =>
        {
            goal.ToTable("Goals");
            goal.HasKey(g => g.Id);
            goal.Property(g => g.Id).ValueGeneratedNever();
            goal.HasOne<HtUser>().WithMany().HasForeignKey(g => g.OwnerId).OnDelete(DeleteBehavior.Cascade);
            goal.HasIndex(g => g.OwnerId).HasDatabaseName("IX_Goals_OwnerId");
            goal.HasOne(g => g.CatalogHabit).WithMany().HasForeignKey(g => g.CatalogHabitId).OnDelete(DeleteBehavior.NoAction);
            goal.HasIndex(g => g.CatalogHabitId).HasDatabaseName("IX_Goals_CatalogHabitId");
            goal.HasOne(g => g.CustomHabit).WithMany().HasForeignKey(g => g.CustomHabitId).OnDelete(DeleteBehavior.NoAction);
            goal.HasIndex(g => g.CustomHabitId).HasDatabaseName("IX_Goals_CustomHabitId");
            goal.Property(g => g.Name).HasMaxLength(GoalName.MaxLength);
            goal.Property(g => g.CreationSequence).UseIdentityColumn();
            goal.HasIndex(g => g.CreationSequence).IsUnique().HasDatabaseName("IX_Goals_CreationSequence");
            goal.HasMany(g => g.Versions).WithOne().HasForeignKey(v => v.GoalId).OnDelete(DeleteBehavior.Cascade);
            goal.HasMany(g => g.Attempts).WithOne().HasForeignKey(a => a.GoalId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<GoalSettingsVersionRow>(version =>
        {
            version.ToTable("GoalSettingsVersions");

            // Slice 8 (data-model.md "Tables", research R-05): two attempts can have versions from the same date. The
            // foreign key to the attempt takes no action on delete: the cascades from Goals delete both tables' rows in
            // the one statement, and a second cascade path to this table is one that SQL Server refuses. Existing rows
            // get attempt 1 from the migration only, so the model has no default value.
            version.HasKey(v => new { v.GoalId, v.AttemptNumber, v.AppliesFrom });
            version.HasOne<GoalAttemptRow>()
                .WithMany()
                .HasForeignKey(v => new { v.GoalId, v.AttemptNumber })
                .OnDelete(DeleteBehavior.NoAction);
            version.Property(v => v.BuildOrReduce).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            version.Property(v => v.Measurement).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            version.Property(v => v.CountUnit).HasMaxLength(SuggestedStartingGoal.CountUnitMaxLength);
            version.Property(v => v.DurationUnit).HasConversion<string>().HasMaxLength(16).IsUnicode(false);
            version.Property(v => v.ScheduleKind).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            version.Property(v => v.Period).HasConversion<string>().HasMaxLength(16).IsUnicode(false);
            version.Property(v => v.TimeZone).HasMaxLength(TimeZoneMaxLength).IsRequired();
        });

        builder.Entity<GoalAttemptRow>(attempt =>
        {
            attempt.ToTable("GoalAttempts");
            attempt.HasKey(a => new { a.GoalId, a.Number });
            attempt.Property(a => a.Number).ValueGeneratedNever();

            // Slice 8 (data-model.md "Tables"): the ending, null while the attempt is not ended; no check constraint.
            attempt.Property(a => a.EndingDate).HasColumnType("date");
            attempt.Property(a => a.Outcome).HasConversion<string>().HasMaxLength(16).IsUnicode(false);
            attempt.Property(a => a.EndingNote).HasMaxLength(RecordLimits.MaxNoteLength);
        });

        // Slice 5 (data-model.md "Tables"): no check constraints; the mapping keeps the value rule (research R-06).
        builder.Entity<GoalRecordRow>(record =>
        {
            record.ToTable("GoalRecords");
            record.HasKey(r => r.Id).IsClustered(false);
            record.Property(r => r.Id).ValueGeneratedNever();
            record.HasOne<GoalRow>().WithMany().HasForeignKey(r => r.GoalId).OnDelete(DeleteBehavior.Cascade);
            record.Property(r => r.Date).HasColumnType("date");
            record.Property(r => r.Answer).HasColumnType("tinyint");
            record.Property(r => r.Sequence).UseIdentityColumn();
            record.HasIndex(r => new { r.GoalId, r.Date, r.Sequence })
                .IsClustered()
                .HasDatabaseName("IX_GoalRecords_GoalId_Date_Sequence");
        });

        builder.Entity<GoalNoteRow>(note =>
        {
            note.ToTable("GoalNotes");
            note.HasKey(n => new { n.GoalId, n.EntryDate });
            note.HasOne<GoalRow>().WithMany().HasForeignKey(n => n.GoalId).OnDelete(DeleteBehavior.Cascade);
            note.Property(n => n.EntryDate).HasColumnType("date");
            note.Property(n => n.Text).HasMaxLength(RecordLimits.MaxNoteLength).IsRequired();
        });

        // Slice 7 (data-model.md "Tables", research R-04): dates and reasons only, no column for a time or a state
        // (FR-025); no check constraints, the store re-checks under the goal lock.
        builder.Entity<GoalExcusalRow>(excusal =>
        {
            excusal.ToTable("GoalExcusals");
            excusal.HasKey(e => new { e.GoalId, e.Date });
            excusal.HasOne<GoalRow>().WithMany().HasForeignKey(e => e.GoalId).OnDelete(DeleteBehavior.Cascade);
            excusal.Property(e => e.Date).HasColumnType("date");
            excusal.Property(e => e.Reason).HasMaxLength(ExemptionLimits.MaxReasonLength);
        });

        builder.Entity<GoalPauseRow>(pause =>
        {
            pause.ToTable("GoalPauses");
            pause.HasKey(p => p.Id);
            pause.Property(p => p.Id).ValueGeneratedNever();
            pause.HasOne<GoalRow>().WithMany().HasForeignKey(p => p.GoalId).OnDelete(DeleteBehavior.Cascade);
            pause.HasIndex(p => new { p.GoalId, p.FirstDay }).HasDatabaseName("IX_GoalPauses_GoalId_FirstDay");
            pause.Property(p => p.FirstDay).HasColumnType("date");
            pause.Property(p => p.LastDay).HasColumnType("date");
            pause.Property(p => p.Reason).HasMaxLength(ExemptionLimits.MaxReasonLength);
        });

        // Slice 10 (data-model.md "Tables", research R-01): the copy's columns typed as CustomHabits' are, enums as
        // strings, no check constraints and no default values. The reference to the custom habit takes no action on
        // delete: a second cascade path from AspNetUsers is one that SQL Server refuses, and the custom habit's delete
        // removes the waiting row and clears the decided ones itself (research R-04).
        builder.HasSequence<long>(HabitSuggestionOrderSequence).StartsAt(1).IncrementsBy(1);
        builder.Entity<HabitSuggestionRow>(suggestion =>
        {
            suggestion.ToTable("HabitSuggestions");
            suggestion.HasKey(s => s.Id);
            suggestion.Property(s => s.Id).ValueGeneratedNever();
            suggestion.HasOne<HtUser>().WithMany().HasForeignKey(s => s.OwnerId).OnDelete(DeleteBehavior.Cascade);
            suggestion.HasOne<CustomHabitRow>().WithMany().HasForeignKey(s => s.CustomHabitId).OnDelete(DeleteBehavior.NoAction);
            suggestion.Property(s => s.Name).HasMaxLength(HabitName.MaxLength).IsRequired();
            suggestion.Property(s => s.Description).HasMaxLength(HabitDefinition.DescriptionMaxLength);
            suggestion.Property(s => s.Category).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            suggestion.Property(s => s.Intent).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            suggestion.Property(s => s.Icon).HasMaxLength(32).IsUnicode(false).IsRequired();
            suggestion.Property(s => s.Message).HasMaxLength(SuggestionMessage.MaxLength);
            suggestion.Property(s => s.State).HasConversion<string>().HasMaxLength(16).IsUnicode(false).IsRequired();
            suggestion.Property(s => s.Reason).HasMaxLength(RejectReason.MaxLength);
            suggestion.HasIndex(s => s.CustomHabitId)
                .IsUnique()
                .HasDatabaseName(HabitSuggestionWaitingIndex)
                .HasFilter("[State] = 'Waiting'");
            suggestion.HasIndex(s => new { s.State, s.SentOrder }).HasDatabaseName("IX_HabitSuggestions_State_SentOrder");
            suggestion.HasIndex(s => new { s.OwnerId, s.CustomHabitId }).HasDatabaseName("IX_HabitSuggestions_OwnerId_CustomHabitId");
        });

        // Slice 11 (data-model.md "Tables", research R-07): the topic as tinyint 0 to 3 under a check constraint, the
        // state as a bit, newest first by time of sending, then by identifier. The sender's key cascades on delete, as
        // every other user-owned table's (the app never deletes accounts; the test helpers do).
        builder.Entity<FeedbackRow>(feedback =>
        {
            feedback.ToTable("Feedback", table => table.HasCheckConstraint(FeedbackTopicCheckConstraint, "[Topic] BETWEEN 0 AND 3"));
            feedback.HasKey(f => f.Id);
            feedback.Property(f => f.Id).ValueGeneratedNever();
            feedback.HasOne<HtUser>().WithMany().HasForeignKey(f => f.SenderId).OnDelete(DeleteBehavior.Cascade);
            feedback.HasIndex(f => f.SenderId).HasDatabaseName("IX_Feedback_SenderId");
            feedback.Property(f => f.Topic).HasConversion<byte>().HasColumnType("tinyint");
            feedback.Property(f => f.Message).HasMaxLength(FeedbackMessage.MaxLength).IsRequired();
            feedback.Property(f => f.IsResolved).HasDefaultValue(false);
            feedback.Property(f => f.InternalNote).HasMaxLength(InternalNote.MaxLength);
            feedback.HasIndex(f => new { f.IsResolved, f.SentAt, f.Id })
                .IsDescending(false, true, true)
                .HasDatabaseName("IX_Feedback_IsResolved_SentAt_Id");
        });
    }
}
