using System.Security.Claims;
using Bunit;
using Bunit.TestDoubles;
using HT.Application.Accounts;
using HT.Application.Administration;
using HT.Application.Community;
using HT.Application.Exemptions;
using HT.Application.Feedback;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Application.Mcp;
using HT.Application.Records;
using HT.Application.Reports;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Ui.Account;
using HT.Ui.Habits;
using HT.Ui.Mcp;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace HT.UiTests.Components.Pages;

/// <summary>
/// The services the habit and goal pages need in bUnit: the real use cases over the unit tests' fakes (ADR 0006), the
/// per-call scope, and the acting user read from bUnit's authorization. Every page test resolves the same set of goal
/// fakes, registered once by <see cref="AddGoals"/>.
/// </summary>
public static class PageServices
{
    internal static void AddMcpAccess(this BunitContext context, McpCredentialSlot? slot = null)
    {
        context.Services.TryAddSingleton<UseCaseScope>();
        context.Services.AddScoped<McpCredentialService>();
        context.Services.AddSingleton<IMcpCredentialStore>(new McpMetadataStore(slot ?? new McpCredentialSlot(null, null)));
        context.Services.AddSingleton(new McpEndpointOptions("https://localhost:7194"));
    }

    public static FakeCatalogHabitStore AddCatalog(this BunitContext context, FakeCatalogHabitStore? store = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        store ??= new FakeCatalogHabitStore();
        context.Services.AddSingleton<ICatalogHabitStore>(store);
        // Slice 11 (FR-031): the constructors that take the account store, as AddHtApplication registers them.
        context.Services.AddScoped(provider => new CatalogService(
            provider.GetRequiredService<ICatalogHabitStore>(),
            provider.GetRequiredService<IGoalStore>(),
            provider.GetRequiredService<TimeProvider>(),
            provider.GetRequiredService<IAccountStore>()));
        context.Services.AddScoped(provider => new CatalogAdministrationService(
            provider.GetRequiredService<ICatalogHabitStore>(),
            provider.GetRequiredService<IGoalStore>(),
            provider.GetRequiredService<IAccountStore>()));
        context.Services.AddSingleton<UseCaseScope>();
        context.Services.AddScoped<ActingUserAccessor>();
        context.AddGoals();
        return store;
    }

    /// <summary>
    /// The custom-habit use cases over the custom-habit fake that <see cref="AddGoals"/> registered (registering the
    /// goal fakes first if needed), next to what <see cref="AddCatalog"/> registers (the custom-habit pages also count
    /// the Published catalog habits).
    /// </summary>
    public static FakeCustomHabitStore AddCustomHabits(this BunitContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.AddGoals();
        // Slice 11 (FR-031): the constructor that takes the account store, as AddHtApplication registers it.
        context.Services.AddScoped(provider => new CustomHabitService(
            provider.GetRequiredService<ICustomHabitStore>(),
            provider.GetRequiredService<IGoalStore>(),
            provider.GetRequiredService<IAccountStore>()));
        return Registered<ICustomHabitStore, FakeCustomHabitStore>(context.Services);
    }

    /// <summary>
    /// Slice 9: the community fake that <see cref="AddGoals"/> registered (registering the goal fakes first if needed), so
    /// a page test can seed accounts and their participation.
    /// </summary>
    public static FakeCommunityStore AddCommunity(this BunitContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.AddGoals();
        return Registered<ICommunityStore, FakeCommunityStore>(context.Services);
    }

    /// <summary>
    /// Slice 10: the habit suggestion fake that <see cref="AddGoals"/> registered over the page services'
    /// <see cref="FakeCustomHabitStore"/> (registering the goal fakes first if needed), so a page test can seed and read
    /// habit suggestions.
    /// </summary>
    public static FakeHabitSuggestionStore AddSuggestions(this BunitContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.AddGoals();
        return Registered<IHabitSuggestionStore, FakeHabitSuggestionStore>(context.Services);
    }

    /// <summary>
    /// Slice 11: the account administration fake that <see cref="AddGoals"/> registered over the page services'
    /// <see cref="FakeAccountStore"/> (registering the goal fakes first if needed), so a page test can seed registered
    /// users, deactivate them and set their participation.
    /// </summary>
    public static FakeAccountAdministrationStore AddAccountAdministration(this BunitContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.AddGoals();
        return Registered<IAccountAdministrationStore, FakeAccountAdministrationStore>(context.Services);
    }

    /// <summary>
    /// Slice 11: the feedback fake that <see cref="AddGoals"/> registered over the page services' <see cref="FakeAccountStore"/>
    /// (registering the goal fakes first if needed), so a test can seed feedback and see what was sent, with the
    /// <see cref="UseCaseScope"/> and <see cref="ActingUserAccessor"/> the FeedbackDialog and its launcher resolve.
    /// </summary>
    public static FakeFeedbackStore AddFeedback(this BunitContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.AddGoals();
        context.Services.TryAddSingleton<UseCaseScope>();
        context.Services.TryAddScoped<ActingUserAccessor>();
        return Registered<IFeedbackStore, FakeFeedbackStore>(context.Services);
    }

    /// <summary>
    /// Registers, each with TryAdd, the goal fakes every page test resolves: a <see cref="FakeCustomHabitStore"/>, a
    /// <see cref="FakeAccountStore"/> that knows every signed-in user, a <see cref="FakeGoalStore"/> built from the
    /// registered fakes, a <see cref="FakeRecordStore"/> sharing that goal store's goals, a <see cref="FakeTimeProvider"/>, the UTC <see cref="InstallationTimeZone"/>, and the
    /// <see cref="GoalService"/>, <see cref="GoalChangeService"/> (slice 8), <see cref="ProfileService"/>, <see cref="RecordingService"/>, <see cref="ReportService"/>, <see cref="AttemptService"/> (slice 8), <see cref="ExcusalService"/> and <see cref="PauseService"/> over them, and (slice 9) a <see cref="FakeCommunityStore"/> with the <see cref="CommunityService"/> over it, and (slice 10) a <see cref="FakeHabitSuggestionStore"/> attached to the custom-habit fake with the <see cref="HabitSuggestionService"/> and the <see cref="SuggestionReviewService"/> over it, and (slice 11) a <see cref="FakeAccountAdministrationStore"/> over the account fake with the <see cref="AccountAdministrationService"/> over it, and a <see cref="FakeFeedbackStore"/> over the account fake with the <see cref="FeedbackService"/> and the <see cref="FeedbackReviewService"/> over it. Returns the
    /// registered goal store. The catalog store is the one <see cref="AddCatalog"/> registered, or a new one.
    /// </summary>
    public static FakeGoalStore AddGoals(this BunitContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var services = context.Services;
        if (services.Any(d => d.ServiceType == typeof(IGoalStore)))
        {
            var goals = Registered<IGoalStore, FakeGoalStore>(services);
            services.TryAddSingleton<IRecordStore>(new FakeRecordStore(goals));
            return goals;
        }

        services.TryAddSingleton<ICatalogHabitStore>(new FakeCatalogHabitStore());
        services.TryAddSingleton<ICustomHabitStore>(new FakeCustomHabitStore());
        services.TryAddSingleton<IAccountStore>(new FakeAccountStore { KnowsEverySignedInUser = true });
        services.TryAddSingleton<IGoalStore>(new FakeGoalStore(
            Registered<IAccountStore, FakeAccountStore>(services),
            Registered<ICatalogHabitStore, FakeCatalogHabitStore>(services),
            Registered<ICustomHabitStore, FakeCustomHabitStore>(services)));
        services.TryAddSingleton<IRecordStore>(new FakeRecordStore(Registered<IGoalStore, FakeGoalStore>(services)));
        services.TryAddSingleton<TimeProvider>(new FakeTimeProvider());
        services.TryAddSingleton(InstallationTimeZone.From(null));
        services.TryAddScoped<GoalService>();
        services.TryAddScoped<GoalChangeService>();
        services.TryAddScoped<ProfileService>();
        services.TryAddScoped<RecordingService>();
        services.TryAddScoped<ReportService>();
        services.TryAddScoped<AttemptService>();
        services.TryAddScoped<ExcusalService>();
        services.TryAddScoped<PauseService>();
        services.TryAddSingleton<ICommunityStore>(new FakeCommunityStore());
        services.TryAddScoped<CommunityService>();
        if (!services.Any(d => d.ServiceType == typeof(IHabitSuggestionStore)))
        {
            // Constructing the fake attaches it to the custom-habit fake, so it is built only when none is registered.
            services.AddSingleton<IHabitSuggestionStore>(new FakeHabitSuggestionStore(Registered<ICustomHabitStore, FakeCustomHabitStore>(services)));
        }

        // Slice 11 (FR-031): the constructor that takes the account store, as AddHtApplication registers it.
        services.TryAddScoped(provider => new HabitSuggestionService(
            provider.GetRequiredService<IHabitSuggestionStore>(),
            provider.GetRequiredService<ICustomHabitStore>(),
            provider.GetRequiredService<TimeProvider>(),
            provider.GetRequiredService<IAccountStore>()));
        services.TryAddScoped<SuggestionReviewService>();
        if (!services.Any(d => d.ServiceType == typeof(IAccountAdministrationStore)))
        {
            services.AddSingleton<IAccountAdministrationStore>(new FakeAccountAdministrationStore(Registered<IAccountStore, FakeAccountStore>(services)));
        }

        services.TryAddScoped<AccountAdministrationService>();
        if (!services.Any(d => d.ServiceType == typeof(IFeedbackStore)))
        {
            services.AddSingleton<IFeedbackStore>(new FakeFeedbackStore(Registered<IAccountStore, FakeAccountStore>(services)));
        }

        services.TryAddScoped<FeedbackService>();
        services.TryAddScoped<FeedbackReviewService>();
        return Registered<IGoalStore, FakeGoalStore>(services);
    }

    /// <summary>Signs the context in as an account with this role, with the claims ActingUserAccessor reads.</summary>
    public static Guid SignIn(this BunitAuthorizationContext authorization, string role, string email = "ana@example.com")
    {
        ArgumentNullException.ThrowIfNull(authorization);
        var id = Guid.NewGuid();
        authorization.SetAuthorized(email);
        authorization.SetRoles(role);
        authorization.SetClaims(new Claim(ClaimTypes.NameIdentifier, id.ToString()));
        return id;
    }

    /// <summary>
    /// Slice 11 (critic-tasks-pass-1 MAJOR-2): signs the context in as <see cref="SignIn"/> does and stores the account
    /// under the claim's identifier, with this role and email, in the page services' <see cref="FakeAccountStore"/>
    /// (registered here if no account store is yet, as <see cref="AddGoals"/> registers it). An administrator signed in
    /// through it has a stored administrator role, which the services that check the stored role need:
    /// <see cref="FakeAccountStore.KnowsEverySignedInUser"/> would otherwise answer a registered user.
    /// </summary>
    public static Guid SignInStored(
        this BunitContext context, BunitAuthorizationContext authorization, string role, string email = "ana@example.com")
    {
        ArgumentNullException.ThrowIfNull(context);
        var stored = Enum.Parse<Role>(role);
        var services = context.Services;
        services.TryAddSingleton<IAccountStore>(new FakeAccountStore { KnowsEverySignedInUser = true });
        var accounts = Registered<IAccountStore, FakeAccountStore>(services);
        var id = authorization.SignIn(role, email);
        accounts.AddAt(new AccountId(id), email, stored);
        return id;
    }

    /// <summary>The fake instance registered last for <typeparamref name="TService"/>.</summary>
    private static TFake Registered<TService, TFake>(IServiceCollection services)
        where TFake : class, TService =>
        services.LastOrDefault(d => d.ServiceType == typeof(TService))?.ImplementationInstance as TFake
        ?? throw new InvalidOperationException($"No {typeof(TFake).Name} is registered as {typeof(TService).Name}.");

    private sealed class McpMetadataStore(McpCredentialSlot slot) : IMcpCredentialStore
    {
        public Task<McpCredentialSlot?> ReadAsync(AccountId owner, CancellationToken cancellationToken) =>
            Task.FromResult<McpCredentialSlot?>(slot);

        public Task<bool> ReplaceAsync(AccountId owner, byte[] verifier, DateTimeOffset issuedAt, DateTimeOffset expiresAt,
            CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<bool> ClearAsync(AccountId owner, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<AccountId?> FindActiveOwnerAsync(byte[] verifier, DateTimeOffset now, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
