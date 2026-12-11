using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Operator;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Domain.Records;
using HT.Domain.Time;
using Microsoft.Extensions.DependencyInjection;
using static HT.UiTests.Host.McpAuthenticationHostTests;
using static HT.UiTests.Host.McpCatalogToolsHostTests;
using static HT.UiTests.Host.McpToolDiscoveryTests;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UiTests.Host;

[Collection(HostCollection.Name)]
public sealed class McpCommunityToolsHostTests(HostFixture host)
{
    private const string Bands = "get_consistency_bands";
    private const string Performance = "get_catalog_habit_performance";
    private static readonly CancellationToken None = CancellationToken.None;
    private static readonly JsonSerializerOptions Wire = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    [Fact]
    public async Task Public_tools_match_the_community_reads_and_update_after_consent_and_deactivation()
    {
        var key = Guid.NewGuid().ToString("N")[..8];
        var habitName = $"Mcp public habit {key}";
        var privateName = $"Mcp private goal {key}";
        var habit = await host.ArrangeCatalogHabitAsync(Definition(habitName));
        var draft = await host.ArrangeCatalogHabitAsync(Definition($"Mcp draft habit {key}"), CatalogHabitState.Draft);
        var unpublished = await host.ArrangeCatalogHabitAsync(Definition($"Mcp retired habit {key}"), CatalogHabitState.Unpublished);
        var empty = await host.ArrangeCatalogHabitAsync(Definition($"Mcp no contributors {key}"));
        var now = host.Clock.GetUtcNow();
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        await using var scope = host.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var community = services.GetRequiredService<CommunityService>();
        var ineligible = await ArrangeUserAsync(0, 4, takesPart: true);
        var nonparticipant = await ArrangeUserAsync(6, 20, takesPart: false);
        var custom = await host.ArrangeCustomHabitAsync(nonparticipant.User.AccountId!.Value, Definition($"Mcp custom habit {key}"));
        var contributors = new List<(ActingUser User, string Name)>();
        for (var index = 1; index <= 4; index++)
        {
            contributors.Add(await ArrangeUserAsync(index, 20, takesPart: true));
        }

        using var client = CreateClient(host);
        var participantToken = await IssueForAsync(host, contributors[0].User);
        var observerToken = await IssueForAsync(host, nonparticipant.User);
        var participantConsent = (await community.GetParticipationAsync(contributors[0].User, None)).Participation!;
        var observerConsent = (await community.GetParticipationAsync(nonparticipant.User, None)).Participation!;
        Assert.True(participantConsent.TakesPart);
        Assert.False(observerConsent.TakesPart);

        var atFour = await CheckPerformanceAsync();
        AssertSuppressed(atFour);
        var noContributors = await ReadToolAsync(client, observerToken, Performance, new { habitId = empty.Value });
        AssertSuppressed(noContributors);
        foreach (var field in new[] { "isSufficient", "bandText", "contributorsText" })
        {
            Assert.Equal(atFour.GetProperty(field), noContributors.GetProperty(field), JsonComparer.Instance);
        }
        await CheckBandsAsync(contributors.Select(member => member.Name), [ineligible.Name, nonparticipant.Name]);

        var fifth = await ArrangeUserAsync(5, 20, takesPart: true);
        contributors.Add(fifth);
        var atFive = await CheckPerformanceAsync();
        Assert.True(atFive.GetProperty("isSufficient").GetBoolean());
        Assert.Equal("NinetyPlus", atFive.GetProperty("band").GetString());
        Assert.Equal(5, atFive.GetProperty("contributors").GetInt32());
        await CheckBandsAsync(contributors.Select(member => member.Name), [ineligible.Name, nonparticipant.Name]);

        var withdrawn = await community.SaveParticipationAsync(fifth.User, false, null, None);
        Assert.Equal(ParticipationSaveOutcome.Saved, withdrawn.Outcome);
        AssertSuppressed(await CheckPerformanceAsync());
        await CheckBandsAsync(contributors.Take(4).Select(member => member.Name), [ineligible.Name, nonparticipant.Name, fifth.Name]);

        Assert.Equal(ParticipationSaveOutcome.Saved, (await community.SaveParticipationAsync(fifth.User, true, fifth.Name, None)).Outcome);
        Assert.Equal(5, (await CheckPerformanceAsync()).GetProperty("contributors").GetInt32());
        var administrator = await host.CreateAccountAsync($"mcp-community-admin-{key}@example.com", McpProfileHostTests.Password, Role.Administrator);
        var fourth = contributors[3];
        var deactivated = await services.GetRequiredService<AccountAdministrationService>().DeactivateAsync(
            ActingUser.ForAccount(administrator.Id, Role.Administrator), fourth.User.AccountId!.Value, "Test deactivation", None);
        Assert.Equal(AccountDeactivateOutcome.AccountDeactivated, deactivated.Outcome);
        AssertSuppressed(await CheckPerformanceAsync());
        await CheckBandsAsync(contributors.Where(member => member != fourth).Select(member => member.Name),
            [ineligible.Name, nonparticipant.Name, fourth.Name]);

        var browse = await ReadToolAsync(client, observerToken, Performance, new { });
        var app = (await community.GetCatalogHabitPerformanceListAsync(None)).Performance;
        Assert.Equal(JsonSerializer.SerializeToElement(new { habits = app.Select(PerformanceOf) }, Wire), browse, JsonComparer.Instance);
        Assert.Equal(browse, await ReadToolAsync(client, participantToken, Performance, new { }), JsonComparer.Instance);
        foreach (var id in new[] { draft, unpublished, custom, new HabitId(Guid.NewGuid()) })
        {
            var missing = await community.GetCatalogHabitPerformanceAsync(id, None);
            Assert.Null(missing.Performance);
            await AssertToolErrorAsync(client, observerToken, Performance,
                JsonSerializer.Serialize(new { habitId = id.Value }), "This catalog habit does not exist.");
        }

        var endingParticipantConsent = (await community.GetParticipationAsync(contributors[0].User, None)).Participation!;
        var endingObserverConsent = (await community.GetParticipationAsync(nonparticipant.User, None)).Participation!;
        Assert.Equal((participantConsent.TakesPart, participantConsent.PublicDisplayName),
            (endingParticipantConsent.TakesPart, endingParticipantConsent.PublicDisplayName));
        Assert.Equal((observerConsent.TakesPart, observerConsent.PublicDisplayName),
            (endingObserverConsent.TakesPart, endingObserverConsent.PublicDisplayName));

        async Task<JsonElement> CheckPerformanceAsync()
        {
            var args = new { habitId = habit.Value };
            var fromMcp = await ReadToolAsync(client, participantToken, Performance, args);
            var expected = (await community.GetCatalogHabitPerformanceAsync(habit, None)).Performance!;
            Assert.Equal(JsonSerializer.SerializeToElement(PerformanceOf(expected), Wire), fromMcp, JsonComparer.Instance);
            Assert.Equal(fromMcp, await ReadToolAsync(client, observerToken, Performance, args), JsonComparer.Instance);
            return fromMcp;
        }

        async Task CheckBandsAsync(IEnumerable<string> included, string[] excluded)
        {
            var result = await ReadToolAsync(client, participantToken, Bands, new { });
            var fromApp = (await community.GetBandsAsync(None)).Bands;
            Assert.Equal(JsonSerializer.SerializeToElement(new
            {
                bands = fromApp.Bands.Select(band => new { band.Band, band.Label, band.Count, band.Names }),
                fromApp.Participants,
            }, Wire), result, JsonComparer.Instance);
            Assert.Equal(result, await ReadToolAsync(client, observerToken, Bands, new { }), JsonComparer.Instance);
            var bands = result.GetProperty("bands").EnumerateArray().ToArray();
            var highBand = Assert.Single(bands, band => band.GetProperty("band").GetString() == "NinetyPlus");
            var highNames = highBand.GetProperty("names").EnumerateArray().Select(name => name.GetString()).ToArray();
            foreach (var member in included)
            {
                Assert.Contains(member, highNames);
            }

            var names = bands.SelectMany(band => band.GetProperty("names").EnumerateArray()).Select(name => name.GetString()).ToArray();
            foreach (var absent in excluded)
            {
                Assert.DoesNotContain(absent, names);
            }

            Assert.DoesNotContain(privateName, result.GetRawText(), StringComparison.Ordinal);
            Assert.DoesNotContain("@example.com", result.GetRawText(), StringComparison.Ordinal);
        }

        async Task<(ActingUser User, string Name)> ArrangeUserAsync(int index, int days, bool takesPart)
        {
            var label = string.Create(CultureInfo.InvariantCulture, $"Mcp {key} member {index}");
            Assert.True(Email.TryParse($"mcp-community-{key}-{index}@example.com", out var email));
            var start = today.AddDays(-days);
            Assert.True(GoalName.TryCreate(privateName, out var name, out _));
            Assert.True(GoalTarget.TryCreate(new GoalTargetFields
            {
                BuildOrReduce = BuildOrReduce.Build, Measurement = Measurement.YesNo,
                ScheduleKind = ScheduleKind.Times, Times = 1, Period = SchedulePeriod.Day,
            }, out var target, out _));
            var past = new DemoHistoryGoal(DemoGoal.OnCatalogHabit(habitName, [CatalogHabitState.Published], target, name, start),
                Enumerable.Range(0, days).Select(day => new DemoRecord(start.AddDays(day), RecordValue.FromAnswer(YesNoAnswer.Yes))), []);
            var created = await services.GetRequiredService<IDemoHistoryStore>().CreateDemoHistoryAccountAsync(
                email, McpProfileHostTests.Password, new DemoAccountProfile(null, NamedTimeZone.Utc, now), [past], None);
            Assert.Equal(CreateDemoAccountOutcome.Created, created);
            var account = await services.GetRequiredService<IAccountStore>().FindByEmailAsync(email, None);
            var user = ActingUser.ForAccount(account!.Id, Role.RegisteredUser);
            if (takesPart)
            {
                Assert.Equal(ParticipationSaveOutcome.Saved, (await community.SaveParticipationAsync(user, true, label, None)).Outcome);
            }

            return (user, label);
        }
    }

    [Theory]
    [InlineData(Bands, "{\"accountId\":\"private-test-value\"}")]
    [InlineData(Bands, "{\"habitId\":null}")]
    [InlineData(Performance, "{\"habitId\":null}")]
    [InlineData(Performance, "{\"habitId\":123}")]
    [InlineData(Performance, "{\"habitId\":\"private-test-value\"}")]
    [InlineData(Performance, "{\"accountId\":\"private-test-value\"}")]
    public async Task Community_tools_reject_invalid_or_undeclared_arguments_without_echoing_them(string tool, string arguments)
    {
        using var client = CreateClient(host);
        await AssertToolErrorAsync(client, await IssueAsync(host), tool, arguments);
    }

    [Fact]
    public async Task Community_discovery_advertises_no_bands_arguments_and_an_optional_habit_id()
    {
        using var client = CreateClient(host);
        var tools = await DiscoverAsync(client, await IssueAsync(host));
        AssertSchema(tools, Bands, [], []);
        AssertSchema(tools, Performance, ["habitId"], []);
    }

    private static void AssertSuppressed(JsonElement result)
    {
        Assert.False(result.GetProperty("isSufficient").GetBoolean());
        Assert.Equal("Insufficient community data", result.GetProperty("bandText").GetString());
        Assert.Equal("fewer than 5", result.GetProperty("contributorsText").GetString());
        Assert.False(result.TryGetProperty("band", out _));
        Assert.False(result.TryGetProperty("contributors", out _));
    }

    private static object PerformanceOf(CatalogHabitPerformanceView view) => view.IsSufficient
        ? new { habitId = view.Habit.Value, view.HabitName, view.IsSufficient, view.Band, view.Contributors, view.BandText, view.ContributorsText }
        : new { habitId = view.Habit.Value, view.HabitName, view.IsSufficient, view.BandText, view.ContributorsText };
}
