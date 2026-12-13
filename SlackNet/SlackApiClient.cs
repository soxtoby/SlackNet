#nullable disable
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using SlackNet.Interaction;
using SlackNet.WebApi;
using Args = System.Collections.Generic.Dictionary<string, object>;

namespace SlackNet;

public interface ISlackApiClient
{
    IAdminAnalyticsApi AdminAnalytics { get; }
    IAdminAnalyticsChannelsApi AdminAnalyticsChannels { get; }
    IAdminAnalyticsMembersApi AdminAnalyticsMembers { get; }
    IAdminAnalyticsMessagesApi AdminAnalyticsMessages { get; }
    IAdminAnalyticsSlackbotApi AdminAnalyticsSlackbot { get; }
    IAdminAppsApi AdminApps { get; }
    IAdminAppsActivitiesApi AdminAppsActivities { get; }
    IAdminAppsApprovedApi AdminAppsApproved { get; }
    IAdminAppsConfigApi AdminAppsConfig { get; }
    IAdminAppsMcpServersApi AdminAppsMcpServers { get; }
    IAdminAppsMcpServersPermissionsApi AdminAppsMcpServersPermissions { get; }
    IAdminAppsPermissionsApi AdminAppsPermissions { get; }
    IAdminAppsRequestsApi AdminAppsRequests { get; }
    IAdminAppsRestrictedApi AdminAppsRestricted { get; }
    IAdminAuditAnomalyAllowApi AdminAuditAnomalyAllow { get; }
    IAdminAuthPolicyApi AdminAuthPolicy { get; }
    IAdminBarriersApi AdminBarriers { get; }
    IAdminConversationsApi AdminConversations { get; }
    IAdminConversationsEkmApi AdminConversationsEkm { get; }
    IAdminConversationsRestrictAccessApi AdminConversationsRestrictAccess { get; }
    IAdminEmojiApi AdminEmoji { get; }
    IAdminFunctionsApi AdminFunctions { get; }
    IAdminFunctionsPermissionsApi AdminFunctionsPermissions { get; }
    IAdminInviteRequestsApi AdminInviteRequests { get; }
    IAdminInviteRequestsApprovedApi AdminInviteRequestsApproved { get; }
    IAdminInviteRequestsDeniedApi AdminInviteRequestsDenied { get; }
    IAdminRolesApi AdminRoles { get; }
    IAdminSlackbotSkillsApi AdminSlackbotSkills { get; }
    IAdminTeamsApi AdminTeams { get; }
    IAdminTeamsAdminsApi AdminTeamsAdmins { get; }
    IAdminTeamsOwnersApi AdminTeamsOwners { get; }
    IAdminTeamsSettingsApi AdminTeamsSettings { get; }
    IAdminUserGroupsApi AdminUserGroups { get; }
    IAdminUsersApi AdminUsers { get; }
    IAdminUsersAccessApi AdminUsersAccess { get; }
    IAdminUsersSessionApi AdminUsersSession { get; }
    IAdminUsersUnsupportedVersionsApi AdminUsersUnsupportedVersions { get; }
    IAdminWorkflowsApi AdminWorkflows { get; }
    IAdminWorkflowsCollaboratorsApi AdminWorkflowsCollaborators { get; }
    IAdminWorkflowsPermissionsApi AdminWorkflowsPermissions { get; }
    IAdminWorkflowsTriggersTypesPermissionsApi AdminWorkflowsTriggersTypesPermissions { get; }
    IAgentsConversationsApi AgentsConversations { get; }
    IAgentsSessionsApi AgentsSessions { get; }
    IApiApi Api { get; }
    IAppsApi Apps { get; }
    IAppsCollaboratorsApi AppsCollaborators { get; }
    IAppsConnectionsApi AppsConnections { get; }
    IAppsEventAuthorizationsApi AppsEventAuthorizations { get; }
    IAppsIconApi AppsIcon { get; }
    IAppsManagedPermissionsApi AppsManagedPermissions { get; }
    IAppsManagedTeamAccessApi AppsManagedTeamAccess { get; }
    IAppsManifestApi AppsManifest { get; }
    IAppsUserConnectionApi AppsUserConnection { get; }
    IAssistantSearchApi AssistantSearch { get; }
    IAssistantThreadsApi AssistantThreads { get; }
    IAuthApi Auth { get; }
    IBlocksApi Blocks { get; }
    IBookmarksApi Bookmarks { get; }
    IBotsApi Bots { get; }
    ICallParticipantsApi CallParticipants { get; }
    ICallsApi Calls { get; }
    ICanvasesApi Canvases { get; }
    IChatApi Chat { get; }
    IConversationsApi Conversations { get; }
    IDialogApi Dialog { get; }
    IDndApi Dnd { get; }
    IEmojiApi Emoji { get; }
    IEntityApi Entity { get; }
    IExternalTeamsApi ExternalTeams { get; }
    IFileCommentsApi FileComments { get; }
    IFilesApi Files { get; }
    IFunctionsApi Functions { get; }
    IFunctionDistributionPermissionsApi FunctionDistributionPermissions { get; }
    IFunctionWorkflowStepsApi FunctionWorkflowSteps { get; }
    IListApi List { get; }
    IListDownloadApi ListDownload { get; }
    IListItemsApi ListItems { get; }
    IListAccessApi ListAccess { get; }
    IMigrationApi Migration { get; }
    IOAuthApi OAuth { get; }
    IOAuthV2Api OAuthV2 { get; }
    IOpenIdApi OpenIdApi { get; }
    IPinsApi Pins { get; }
    IReactionsApi Reactions { get; }
    IRemindersApi Reminders { get; }
    IRemoteFilesApi RemoteFiles { get; }
    IRtmApi Rtm { get; }
    IScheduledMessagesApi ScheduledMessages { get; }
    ISearchApi Search { get; }
    ISlackbotFeedbackApi SlackbotFeedback { get; }
    ISlackbotSkillsApi SlackbotSkills { get; }
    ISlackbotSkillsLibraryApi SlackbotSkillsLibrary { get; }
    ISlackbotSkillSetsApi SlackbotSkillSets { get; }
    ISlackbotSkillSetsItemsApi SlackbotSkillSetsItems { get; }
    ISlackbotSkillSetsLibraryApi SlackbotSkillSetsLibrary { get; }
    ISlackbotTracesApi SlackbotTraces { get; }
    ITeamApi Team { get; }
    ITeamBillingApi TeamBilling { get; }
    ITeamPreferencesApi TeamPreferences { get; }
    ITeamProfileApi TeamProfile { get; }
    ITodosApi Todos { get; }
    IToolingApi Tooling { get; }
    IUserGroupsApi UserGroups { get; }
    IUserGroupUsersApi UserGroupUsers { get; }
    IUsersApi Users { get; }
    IUserProfileApi UserProfile { get; }
    IViewsApi Views { get; }
    IWorkflowsFeaturedApi WorkflowsFeatured { get; }
    IWorkflowTriggerPermissionsApi WorkflowTriggerPermissions { get; }

    /// <summary>
    /// Calls a Slack API method.
    /// </summary>
    /// <param name="apiMethod">Name of Slack method.</param>
    /// <param name="args">Arguments to send to Slack. The "token" parameter will be filled in automatically.</param>
    /// <param name="cancellationToken"></param>
    Task Get(string apiMethod, Args args, CancellationToken cancellationToken);

    /// <summary>
    /// Calls a Slack API method.
    /// </summary>
    /// <typeparam name="T">Type of response expected.</typeparam>
    /// <param name="apiMethod">Name of Slack method.</param>
    /// <param name="args">Arguments to send to Slack. The "token" parameter will be filled in automatically.</param>
    /// <param name="cancellationToken"></param>
    Task<T> Get<T>(string apiMethod, Args args, CancellationToken cancellationToken) where T : class;

    /// <summary>
    /// Calls a Slack API method that responds with a file instead of JSON.
    /// </summary>
    /// <param name="apiMethod">Name of Slack method.</param>
    /// <param name="args">Arguments to send to Slack. Authorization headers will be added automatically.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The content of the file, read as it arrives. Dispose it to release the connection.</returns>
    Task<Stream> GetStream(string apiMethod, Args args, CancellationToken cancellationToken);

    /// <summary>
    /// Calls a Slack API that requires POST content.
    /// </summary>
    /// <param name="apiMethod">Name of Slack method.</param>
    /// <param name="args">Arguments to send to Slack. Authorization headers will be added automatically.</param>
    /// <param name="cancellationToken"></param>
    Task Post(string apiMethod, Args args, CancellationToken cancellationToken);

    /// <summary>
    /// Calls a Slack API that requires POST content.
    /// </summary>
    /// <typeparam name="T">Type of response expected.</typeparam>
    /// <param name="apiMethod">Name of Slack method.</param>
    /// <param name="args">Arguments to send to Slack. Authorization headers will be added automatically.</param>
    /// <param name="cancellationToken"></param>
    Task<T> Post<T>(string apiMethod, Args args, CancellationToken cancellationToken) where T : class;

    /// <summary>
    /// Calls a Slack API that requires POST content.
    /// </summary>
    /// <param name="apiMethod">Name of Slack method.</param>
    /// <param name="args">Arguments to send to Slack. The "token" parameter will be filled in automatically.</param>
    /// <param name="content">POST body content. Should be either <see cref="FormUrlEncodedContent"/> or <see cref="MultipartFormDataContent"/>.</param>
    /// <param name="cancellationToken"></param>
    Task Post(string apiMethod, Args args, HttpContent content, CancellationToken cancellationToken);

    /// <summary>
    /// Calls a Slack API that requires POST content.
    /// </summary>
    /// <typeparam name="T">Type of response expected.</typeparam>
    /// <param name="apiMethod">Name of Slack method.</param>
    /// <param name="args">Arguments to send to Slack. The "token" parameter will be filled in automatically.</param>
    /// <param name="content">POST body content. Should be either <see cref="FormUrlEncodedContent"/> or <see cref="MultipartFormDataContent"/>.</param>
    /// <param name="cancellationToken"></param>
    Task<T> Post<T>(string apiMethod, Args args, HttpContent content, CancellationToken cancellationToken) where T : class;

    /// <summary>
    /// Posts a message to a response URL provided by e.g. <see cref="InteractionRequest"/> or <see cref="SlashCommand"/>.
    /// </summary>
    /// <param name="responseUrl">A temporary webhook that can be used to send messages in response to interactions.</param>
    /// <param name="message">The message to respond with.</param>
    /// <param name="cancellationToken"></param>
    Task Respond(string responseUrl, IReadOnlyMessage message, CancellationToken cancellationToken);

    /// <summary>
    /// Posts a message to an incoming webhook.
    /// </summary>
    /// <param name="webhookUrl">URL for the incoming webhook.</param>
    /// <param name="message">The message to send to the incoming webhook.</param>
    /// <param name="cancellationToken"></param>
    /// <remarks>See the <a href="https://docs.slack.dev/messaging/sending-messages-using-incoming-webhooks/">Slack documentation</a> for more information.</remarks>
    Task PostToWebhook(string webhookUrl, Message message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a copy of the client using a different access token.
    /// Useful when you need to run a command as a specific user.
    /// </summary>
    /// <param name="accessToken">New access token.</param>
    ISlackApiClient WithAccessToken(string accessToken);
}

public class SlackApiClient : ISlackApiClient
{
    private readonly IHttp _http;
    private readonly ISlackUrlBuilder _urlBuilder;
    private readonly ISlackApiTokenProvider _apiTokenProvider;
    private readonly ISlackAppLevelTokenProvider _appLevelTokenProvider;
    private readonly SlackJsonSettings _jsonSettings;
    public bool DisableRetryOnRateLimit { get; set; }
    public bool WarningsAsErrors { get; set; }

    public SlackApiClient(string token)
    {
        _jsonSettings = Default.JsonSettings();
        _http = Default.Http(_jsonSettings);
        _urlBuilder = Default.UrlBuilder(_jsonSettings);
        _apiTokenProvider = new ConstantApiTokenProvider(token);
        _appLevelTokenProvider = new ConstantAppLevelTokenProvider(token);
    }

    /// <summary>
    /// Creates a Slack Web API client that uses the same token for every request.
    /// </summary>
    /// <param name="getHttpClient">Gets the <see cref="HttpClient"/> that sends each request.</param>
    /// <param name="urlBuilder"></param>
    /// <param name="jsonSettings"></param>
    /// <param name="token"></param>
    /// <param name="logger">Logs each request and its response.</param>
    public SlackApiClient(Func<HttpClient> getHttpClient, ISlackUrlBuilder urlBuilder, SlackJsonSettings jsonSettings, string token, ILogger logger = null)
        : this(getHttpClient, urlBuilder, jsonSettings, new ConstantApiTokenProvider(token), new ConstantAppLevelTokenProvider(token), logger) { }

    [Obsolete("Use the constructor that takes a Func<HttpClient> instead.")]
    public SlackApiClient(IHttp http, ISlackUrlBuilder urlBuilder, SlackJsonSettings jsonSettings, string token)
        : this(http, urlBuilder, jsonSettings, new ConstantApiTokenProvider(token), new ConstantAppLevelTokenProvider(token)) { }

    /// <summary>
    /// Creates a Slack Web API client whose API and app-level credentials can be selected for each request.
    /// </summary>
    /// <param name="getHttpClient">Gets the <see cref="HttpClient"/> that sends each request.</param>
    /// <param name="urlBuilder"></param>
    /// <param name="jsonSettings"></param>
    /// <param name="apiTokenProvider"></param>
    /// <param name="appLevelTokenProvider"></param>
    /// <param name="logger">Logs each request and its response.</param>
    public SlackApiClient(
        Func<HttpClient> getHttpClient,
        ISlackUrlBuilder urlBuilder,
        SlackJsonSettings jsonSettings,
        ISlackApiTokenProvider apiTokenProvider,
        ISlackAppLevelTokenProvider appLevelTokenProvider,
        ILogger logger = null)
        : this(Default.Http(jsonSettings, getHttpClient, logger), urlBuilder, jsonSettings, apiTokenProvider, appLevelTokenProvider) { }

    /// <summary>
    /// Creates a Slack Web API client whose API and app-level credentials can be selected for each request.
    /// </summary>
    [Obsolete("Use the constructor that takes a Func<HttpClient> instead.")]
    public SlackApiClient(
        IHttp http,
        ISlackUrlBuilder urlBuilder,
        SlackJsonSettings jsonSettings,
        ISlackApiTokenProvider apiTokenProvider,
        ISlackAppLevelTokenProvider appLevelTokenProvider)
    {
        _http = http;
        _urlBuilder = urlBuilder;
        _jsonSettings = jsonSettings;
        _apiTokenProvider = apiTokenProvider;
        _appLevelTokenProvider = appLevelTokenProvider;
    }

    public ISlackApiClient WithAccessToken(string accessToken) =>
        new SlackApiClient(_http, _urlBuilder, _jsonSettings, new ConstantApiTokenProvider(accessToken), new ConstantAppLevelTokenProvider(accessToken))
            {
                DisableRetryOnRateLimit = DisableRetryOnRateLimit,
                WarningsAsErrors = WarningsAsErrors
            };

    public IAdminAnalyticsApi AdminAnalytics => new AdminAnalyticsApi(this, _jsonSettings);
    public IAdminAnalyticsChannelsApi AdminAnalyticsChannels => new AdminAnalyticsChannelsApi(this);
    public IAdminAnalyticsMembersApi AdminAnalyticsMembers => new AdminAnalyticsMembersApi(this);
    public IAdminAnalyticsMessagesApi AdminAnalyticsMessages => new AdminAnalyticsMessagesApi(this);
    public IAdminAnalyticsSlackbotApi AdminAnalyticsSlackbot => new AdminAnalyticsSlackbotApi(this);
    public IAdminAppsApi AdminApps => new AdminAppsApi(this);
    public IAdminAppsActivitiesApi AdminAppsActivities => new AdminAppsActivitiesApi(this);
    public IAdminAppsApprovedApi AdminAppsApproved => new AdminAppsApprovedApi(this);
    public IAdminAppsConfigApi AdminAppsConfig => new AdminAppsConfigApi(this);
    public IAdminAppsMcpServersApi AdminAppsMcpServers => new AdminAppsMcpServersApi(this);
    public IAdminAppsMcpServersPermissionsApi AdminAppsMcpServersPermissions => new AdminAppsMcpServersPermissionsApi(this);
    public IAdminAppsPermissionsApi AdminAppsPermissions => new AdminAppsPermissionsApi(this);
    public IAdminAppsRequestsApi AdminAppsRequests => new AdminAppsRequestsApi(this);
    public IAdminAppsRestrictedApi AdminAppsRestricted => new AdminAppsRestrictedApi(this);
    public IAdminAuditAnomalyAllowApi AdminAuditAnomalyAllow => new AdminAuditAnomalyAllowApi(this);
    public IAdminAuthPolicyApi AdminAuthPolicy => new AdminAuthPolicyApi(this);
    public IAdminBarriersApi AdminBarriers => new AdminBarriersApi(this);
    public IAdminConversationsApi AdminConversations => new AdminConversationsApi(this);
    public IAdminConversationsEkmApi AdminConversationsEkm => new AdminConversationsEkmApi(this);
    public IAdminConversationsRestrictAccessApi AdminConversationsRestrictAccess => new AdminConversationsRestrictAccessApi(this);
    public IAdminEmojiApi AdminEmoji => new AdminEmojiApi(this);
    public IAdminFunctionsApi AdminFunctions => new AdminFunctionsApi(this);
    public IAdminFunctionsPermissionsApi AdminFunctionsPermissions => new AdminFunctionsPermissionsApi(this);
    public IAdminInviteRequestsApi AdminInviteRequests => new AdminInviteRequestsApi(this);
    public IAdminInviteRequestsApprovedApi AdminInviteRequestsApproved => new AdminInviteRequestsApprovedApi(this);
    public IAdminInviteRequestsDeniedApi AdminInviteRequestsDenied => new AdminInviteRequestsDeniedApi(this);
    public IAdminRolesApi AdminRoles => new AdminRolesApi(this);
    public IAdminSlackbotSkillsApi AdminSlackbotSkills => new AdminSlackbotSkillsApi(this);
    public IAdminTeamsApi AdminTeams => new AdminTeamsApi(this);
    public IAdminTeamsAdminsApi AdminTeamsAdmins => new AdminTeamsAdminsApi(this);
    public IAdminTeamsOwnersApi AdminTeamsOwners => new AdminTeamsOwnersApi(this);
    public IAdminTeamsSettingsApi AdminTeamsSettings => new AdminTeamsSettingsApi(this);
    public IAdminUserGroupsApi AdminUserGroups => new AdminUserGroupsApi(this);
    public IAdminUsersApi AdminUsers => new AdminUsersApi(this);
    public IAdminUsersAccessApi AdminUsersAccess => new AdminUsersAccessApi(this);
    public IAdminUsersSessionApi AdminUsersSession => new AdminUsersSessionApi(this);
    public IAdminUsersUnsupportedVersionsApi AdminUsersUnsupportedVersions => new AdminUsersUnsupportedVersionsApi(this);
    public IAdminWorkflowsApi AdminWorkflows => new AdminWorkflowsApi(this);
    public IAdminWorkflowsCollaboratorsApi AdminWorkflowsCollaborators => new AdminWorkflowsCollaboratorsApi(this);
    public IAdminWorkflowsPermissionsApi AdminWorkflowsPermissions => new AdminWorkflowsPermissionsApi(this);
    public IAdminWorkflowsTriggersTypesPermissionsApi AdminWorkflowsTriggersTypesPermissions => new AdminWorkflowsTriggersTypesPermissionsApi(this);
    public IAgentsConversationsApi AgentsConversations => new AgentsConversationsApi(this);
    public IAgentsSessionsApi AgentsSessions => new AgentsSessionsApi(this);
    public IApiApi Api => new ApiApi(this);
    public IAppsApi Apps => new AppsApi(this);
    public IAppsCollaboratorsApi AppsCollaborators => new AppsCollaboratorsApi(this);
    public IAppsConnectionsApi AppsConnections => new AppsConnectionsApi(this);
    public IAppsEventAuthorizationsApi AppsEventAuthorizations => new AppsEventAuthorizationsApi(this);
    public IAppsIconApi AppsIcon => new AppsIconApi(this);
    public IAppsManagedPermissionsApi AppsManagedPermissions => new AppsManagedPermissionsApi(this);
    public IAppsManagedTeamAccessApi AppsManagedTeamAccess => new AppsManagedTeamAccessApi(this);
    public IAppsManifestApi AppsManifest => new AppsManifestApi(this, _jsonSettings);
    public IAppsUserConnectionApi AppsUserConnection => new AppsUserConnectionApi(this);
    public IAssistantSearchApi AssistantSearch => new AssistantSearchApi(this);
    public IAssistantThreadsApi AssistantThreads => new AssistantThreadsApi(this);
    public IAuthApi Auth => new AuthApi(this);
    public IBlocksApi Blocks => new BlocksApi(this, _jsonSettings);
    public IBookmarksApi Bookmarks => new BookmarksApi(this);
    public IBotsApi Bots => new BotsApi(this);
    public ICallParticipantsApi CallParticipants => new CallParticipantsApi(this);
    public ICallsApi Calls => new CallsApi(this);
    public ICanvasesApi Canvases => new CanvasesApi(this);
    public IChatApi Chat => new ChatApi(this, _jsonSettings);
    public IConversationsApi Conversations => new ConversationsApi(this);
    public IDialogApi Dialog => new DialogApi(this);
    public IDndApi Dnd => new DndApi(this);
    public IEmojiApi Emoji => new EmojiApi(this);
    public IEntityApi Entity => new EntityApi(this);
    public IExternalTeamsApi ExternalTeams => new ExternalTeamsApi(this);
    public IFileCommentsApi FileComments => new FileCommentsApi(this);
    public IFilesApi Files => new FilesApi(this, _http);
    public IFunctionsApi Functions => new FunctionsApi(this);
    public IFunctionDistributionPermissionsApi FunctionDistributionPermissions => new FunctionDistributionPermissionsApi(this);
    public IFunctionWorkflowStepsApi FunctionWorkflowSteps => new FunctionWorkflowStepsApi(this);
    public IListApi List => new ListApi(this);
    public IListDownloadApi ListDownload => new ListDownloadApi(this);
    public IListItemsApi ListItems => new ListItemsApi(this);
    public IListAccessApi ListAccess => new ListAccessApi(this);
    public IMigrationApi Migration => new MigrationApi(this);
    public IOAuthApi OAuth => new OAuthApi(this);
    public IOAuthV2Api OAuthV2 => new OAuthV2Api(this);
    public IOpenIdApi OpenIdApi => new OpenIdApi(this);
    public IPinsApi Pins => new PinsApi(this);
    public IReactionsApi Reactions => new ReactionsApi(this);
    public IRemindersApi Reminders => new RemindersApi(this);
    public IRemoteFilesApi RemoteFiles => new RemoteFilesApi(this);
    public IRtmApi Rtm => new RtmApi(this);
    public IScheduledMessagesApi ScheduledMessages => new ScheduledMessagesApi(this);
    public ISearchApi Search => new SearchApi(this);
    public ISlackbotFeedbackApi SlackbotFeedback => new SlackbotFeedbackApi(this);
    public ISlackbotSkillsApi SlackbotSkills => new SlackbotSkillsApi(this);
    public ISlackbotSkillsLibraryApi SlackbotSkillsLibrary => new SlackbotSkillsLibraryApi(this);
    public ISlackbotSkillSetsApi SlackbotSkillSets => new SlackbotSkillSetsApi(this);
    public ISlackbotSkillSetsItemsApi SlackbotSkillSetsItems => new SlackbotSkillSetsItemsApi(this);
    public ISlackbotSkillSetsLibraryApi SlackbotSkillSetsLibrary => new SlackbotSkillSetsLibraryApi(this);
    public ISlackbotTracesApi SlackbotTraces => new SlackbotTracesApi(this);
    public ITeamApi Team => new TeamApi(this);
    public ITeamBillingApi TeamBilling => new TeamBillingApi(this);
    public ITeamPreferencesApi TeamPreferences => new TeamPreferencesApi(this);
    public ITeamProfileApi TeamProfile => new TeamProfileApi(this);
    public ITodosApi Todos => new TodosApi(this);
    public IToolingApi Tooling => new ToolingApi(this);
    public IUserGroupsApi UserGroups => new UserGroupsApi(this);
    public IUserGroupUsersApi UserGroupUsers => new UserGroupUsersApi(this);
    public IUsersApi Users => new UsersApi(this);
    public IUserProfileApi UserProfile => new UserProfileApi(this);
    public IViewsApi Views => new ViewsApi(this);
    public IWorkflowsFeaturedApi WorkflowsFeatured => new WorkflowsFeaturedApi(this);
    public IWorkflowTriggerPermissionsApi WorkflowTriggerPermissions => new WorkflowTriggerPermissionsApi(this);

    public Task Get(string apiMethod, Args args, CancellationToken cancellationToken) =>
        Get<object>(apiMethod, args, cancellationToken);

    public Task<T> Get<T>(string apiMethod, Args args, CancellationToken cancellationToken) where T : class
    {
        var requestUrl = Url(apiMethod, args);
        return WebApiRequest<T>(
            () => new HttpRequestMessage(HttpMethod.Get, requestUrl),
            ApiCallContext(requestUrl, apiMethod, args),
            cancellationToken);
    }

    public async Task<Stream> GetStream(string apiMethod, Args args, CancellationToken cancellationToken)
    {
        var http = _http as Http ?? throw new NotSupportedException("Responses can't be streamed through a custom IHttp. Configure the HttpClient SlackNet uses instead.");

        var requestUrl = Url(apiMethod, args);
        var response = await Send(
            () => new HttpRequestMessage(HttpMethod.Get, requestUrl),
            ApiCallContext(requestUrl, apiMethod, args),
            http.ExecuteStreaming,
            cancellationToken).ConfigureAwait(false);

        try
        {
            if (response.Content.Headers.ContentType?.MediaType == "application/json")
                Deserialize<object>(await ReadWebApiResponse(response.Content, cancellationToken).ConfigureAwait(false)); // Throws for error responses
            return await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false); // Disposing the stream releases the connection, as with HttpClient.GetStreamAsync
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    private async Task<WebApiResponse> ReadWebApiResponse(HttpContent content, CancellationToken cancellationToken) =>
        JsonConvert.DeserializeObject<WebApiResponse>(await content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false), _jsonSettings.SerializerSettings);

    public Task Post(string apiMethod, Args args, CancellationToken cancellationToken) =>
        Post<object>(apiMethod, args, cancellationToken);

    public Task<T> Post<T>(string apiMethod, Args args, CancellationToken cancellationToken) where T : class =>
        Post<T>(Url(apiMethod), apiMethod, args, StripNullArgs(args), cancellationToken);

    public Task Post(string apiMethod, Args args, HttpContent content, CancellationToken cancellationToken) =>
        Post<object>(apiMethod, args, content, cancellationToken);

    public Task<T> Post<T>(string apiMethod, Args args, HttpContent content, CancellationToken cancellationToken) where T : class
    {
        var requestUrl = Url(apiMethod, args);
        return WebApiRequest<T>(
            () => new HttpRequestMessage(HttpMethod.Post, requestUrl) { Content = content },
            ApiCallContext(requestUrl, apiMethod, args),
            cancellationToken);
    }

    public Task Respond(string responseUrl, IReadOnlyMessage message, CancellationToken cancellationToken) =>
        Post<object>(responseUrl, string.Empty, new Args(), message, cancellationToken);

    public Task PostToWebhook(string webhookUrl, Message message, CancellationToken cancellationToken = default) =>
        WithAccessToken(string.Empty).Respond(webhookUrl, message, cancellationToken);

    private Task<T> Post<T>(string requestUrl, string apiMethod, Args args, object body, CancellationToken cancellationToken) where T : class =>
        WebApiRequest<T>(() => new HttpRequestMessage(HttpMethod.Post, requestUrl)
                {
                    Content = new StringContent(JsonConvert.SerializeObject(body, _jsonSettings.SerializerSettings), Encoding.UTF8, "application/json")
                },
            ApiCallContext(requestUrl, apiMethod, args),
            cancellationToken);

    private string Url(string apiMethod, Args args = null) =>
        _urlBuilder.Url(apiMethod, args ?? new Args());

    private async Task<T> WebApiRequest<T>(Func<HttpRequestMessage> createRequest, SlackApiCallContext callContext, CancellationToken cancellationToken) where T : class
    {
        var response = await Send(createRequest, callContext, _http.Execute<WebApiResponse>, cancellationToken).ConfigureAwait(false)
            ?? new WebApiResponse { Ok = true };

        return Deserialize<T>(response);
    }

    private async Task<TResponse> Send<TResponse>(
        Func<HttpRequestMessage> createRequest,
        SlackApiCallContext callContext,
        Func<HttpRequestMessage, CancellationToken, Task<TResponse>> execute,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            try
            {
                var request = createRequest();
                var token = await ResolveToken(callContext, cancellationToken).ConfigureAwait(false);
                if (!string.IsNullOrEmpty(token)) // Token is cleared by methods that don't require authentication (e.g. OAuthV2Api.Access)
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                return await execute(request, cancellationToken).ConfigureAwait(false);
            }
            catch (SlackRateLimitException e) when (!DisableRetryOnRateLimit)
            {
                await Task.Delay(e.RetryAfter ?? TimeSpan.FromSeconds(1), cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private T Deserialize<T>(WebApiResponse response) where T : class =>
        response.Ok
            ? WarningsAsErrors && ReadErrorResponse(response) is { Warning.Length: > 0 } warning
                ? throw new SlackException(warning)
                : response.Data?.ToObject<T>(JsonSerializer.Create(_jsonSettings.SerializerSettings))
            : throw new SlackException(ReadErrorResponse(response));

    private ErrorResponse ReadErrorResponse(WebApiResponse response)
    {
        var serializer = JsonSerializer.Create(_jsonSettings.SerializerSettings);
        var errorResponse = response.Data?.ToObject<ErrorResponse>(serializer);
        if (errorResponse != null)
            errorResponse.Serializer = serializer;
        return errorResponse;
    }

    internal static Args StripNullArgs(Args args) =>
        args.Where(kv => kv.Value != null)
            .ToDictionary(kv => kv.Key, kv => kv.Value);

    private static SlackApiCallContext ApiCallContext(string requestUrl, string apiMethod, Args arguments) =>
        new(requestUrl, apiMethod, arguments) { OriginatingRequest = SlackRequestContext.IsAvailable ? SlackRequestContext.Current : null };

    private Task<string> ResolveToken(SlackApiCallContext callContext, CancellationToken cancellationToken) =>
        UsesAppLevelToken(callContext.ApiMethod)
            ? _appLevelTokenProvider.GetAppLevelToken(callContext, cancellationToken)
            : _apiTokenProvider.GetApiToken(callContext, cancellationToken);

    private static bool UsesAppLevelToken(string apiMethod) => apiMethod
        is AppsConnectionsApi.OpenMethod
        or AppsEventAuthorizationsApi.ListMethod;
}
