using System.Globalization;
using System.Reflection;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Feedback;

namespace HT.AcceptanceTests.Support.F012;

/// <summary>The assertions of the F012 Then steps on feedback entries, feedback items, account rows and community views.</summary>
public static class F012Checks
{
    /// <summary>The fields a feedback entry or a read item gives (a list entry gives no note).</summary>
    private sealed record FeedbackShape(DateOnly SentOn, TimeOnly SentAtTime, string TopicText, string SenderEmail, string Message, string StateText, bool HasNoteField, string? Note);

    private static FeedbackShape ShapeOf(FeedbackItem item) =>
        new(item.SentOn, item.SentAtTime, item.TopicText, item.SenderEmail, item.Message, item.StateText, false, null);

    private static FeedbackShape ShapeOf(FeedbackDetails details) =>
        new(details.SentOn, details.SentAtTime, details.TopicText, details.SenderEmail, details.Message, details.StateText, true, details.InternalNote);

    public static void Feedback(FeedbackItem item, IEnumerable<F012Text.Field> fields) => Feedback(ShapeOf(item), fields);

    public static void Feedback(FeedbackDetails details, IEnumerable<F012Text.Field> fields) => Feedback(ShapeOf(details), fields);

    private static void Feedback(FeedbackShape shape, IEnumerable<F012Text.Field> fields)
    {
        foreach (var field in fields)
        {
            switch (field.Key)
            {
                case "date and time":
                {
                    var parts = field.Value!.Split(' ');
                    Assert.Equal(F012Text.Date(parts[0]), shape.SentOn);
                    Assert.Equal(TimeOnly.ParseExact(parts[1], "HH:mm", CultureInfo.InvariantCulture), shape.SentAtTime);
                    break;
                }

                case "topic":
                    Assert.Equal(field.Value, shape.TopicText);
                    break;
                case "sender email":
                    Assert.Equal(field.Value, shape.SenderEmail, ignoreCase: true);
                    break;
                case "message":
                    Assert.Equal(field.Value, shape.Message);
                    break;
                case "state":
                    Assert.Equal(field.Value, shape.StateText);
                    break;
                case "note":
                    Assert.True(shape.HasNoteField, "A feedback list entry gives no internal note; only reading the item does.");
                    Assert.Equal(field.Value, shape.Note);
                    break;
                case "a note that is not":
                    Assert.True(shape.HasNoteField, "A feedback list entry gives no internal note; only reading the item does.");
                    Assert.NotNull(shape.Note);
                    Assert.NotEqual(field.Value, shape.Note);
                    break;
                default:
                    throw new InvalidOperationException($"A feedback item has no field \"{field.Key}\".");
            }
        }
    }

    /// <summary>"the same fields": the read item gives what the list entry gave.</summary>
    public static void SameFields(FeedbackItem entry, FeedbackDetails details)
    {
        Assert.Equal(entry.Id, details.Id);
        Assert.Equal(entry.SentOn, details.SentOn);
        Assert.Equal(entry.SentAtTime, details.SentAtTime);
        Assert.Equal(entry.SentAt, details.SentAt);
        Assert.Equal(entry.Topic, details.Topic);
        Assert.Equal(entry.TopicText, details.TopicText);
        Assert.Equal(entry.SenderEmail, details.SenderEmail);
        Assert.Equal(entry.Message, details.Message);
        Assert.Equal(entry.State, details.State);
        Assert.Equal(entry.StateText, details.StateText);
    }

    public static void AccountRow(AccountListEntry row, IEnumerable<F012Text.Field> fields)
    {
        foreach (var field in fields)
        {
            switch (field.Key)
            {
                case "email":
                    Assert.Equal(field.Value, row.Email, ignoreCase: true);
                    break;
                case "registration month":
                {
                    var (year, month) = F012Text.MonthOf(field.Value!);
                    Assert.True(row.RegisteredMonth is not null, $"The account row of `{row.Email}` gives no registration month.");
                    Assert.Equal((year, month), (row.RegisteredMonth!.Value.Year, row.RegisteredMonth.Value.Month));
                    break;
                }

                case "state":
                    Assert.Equal(field.Value, row.StateText);
                    break;
                case "deactivation date":
                    Assert.Equal(field.Value is null ? null : F012Text.Date(field.Value), row.DeactivatedOn);
                    break;
                case "reason":
                    Assert.Equal(field.Value, row.DeactivationReason);
                    break;
                case "public display name":
                    Assert.Equal(field.Value, row.PublicDisplayName);
                    break;
                case "community state":
                    Assert.Equal(field.Value, row.CommunityStateText);
                    break;
                default:
                    throw new InvalidOperationException($"An account row has no field \"{field.Key}\".");
            }
        }
    }

    /// <summary>
    /// "… and nothing else": every public property of the result that carries a value is one of the named fields (each
    /// named field may be given by more than one property, such as a value and its text).
    /// </summary>
    public static void NothingElse(object result, IReadOnlySet<string> namedFieldProperties)
    {
        foreach (var property in result.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.GetIndexParameters().Length > 0 || namedFieldProperties.Contains(property.Name))
            {
                continue;
            }

            var value = property.GetValue(result);
            Assert.True(value is null, $"{result.GetType().Name} gives {property.Name} = \"{value}\", which is none of the fields the step names.");
        }
    }

    /// <summary>All texts a result gives: every public property value, as text.</summary>
    public static string AllText(object result) =>
        string.Join(
            " | ",
            result.GetType()
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.GetIndexParameters().Length == 0)
                .Select(property => Convert.ToString(property.GetValue(result), CultureInfo.InvariantCulture) ?? string.Empty));

    public static void ContainsNone(object result, IEnumerable<string> texts)
    {
        var all = AllText(result);
        foreach (var text in texts)
        {
            Assert.DoesNotContain(text, all, StringComparison.Ordinal);
        }
    }

    // ------------------------------------------------------------ community

    /// <summary>"N is in B": band B lists N and no other band does.</summary>
    public static void InBand(CommunityBandsView view, string name, string label)
    {
        var band = Assert.Single(view.Bands, band => band.Label == label);
        Assert.Contains(name, band.Names);
        foreach (var other in view.Bands.Where(other => other.Label != label))
        {
            Assert.DoesNotContain(name, other.Names);
        }
    }

    /// <summary>"N is in no band": no band lists N.</summary>
    public static void InNoBand(CommunityBandsView view, string name)
    {
        foreach (var band in view.Bands)
        {
            Assert.DoesNotContain(name, band.Names);
        }
    }

    public static int CountFor(BandSummaryView view, string label) =>
        Assert.Single(view.Bands, band => band.Label == label).Count;
}
