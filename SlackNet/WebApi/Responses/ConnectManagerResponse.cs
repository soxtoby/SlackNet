namespace SlackNet.WebApi;

record ConnectManagerResponse
{
    public string? SigningSecret { get; init; }
}
