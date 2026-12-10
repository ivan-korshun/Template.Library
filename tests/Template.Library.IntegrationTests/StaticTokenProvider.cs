// Copyright © Korshun Ivan. All rights reserved.

using Template.Library.Common.Http.ClientCredentials;
using Template.Library.Common.Http.ClientCredentials.Models;
using Template.Library.Common.Threading;

namespace Template.Library.IntegrationTests;

public sealed class StaticTokenProvider(ITokenProvider innerProvider) : ITokenProvider
{
    // AsyncLock used here instead of ConcurrentDictionary dictionary to prevent parallel calls to Auth0, consuming token quota.
    private static readonly AsyncLock s_lock = new();
    private static readonly Dictionary<TokenRequest, TokenResponse?> s_tokens = [];

    private readonly ITokenProvider _innerProvider = innerProvider;

    public async Task<TokenResponse> GetTokenAsync(TokenRequest request, CancellationToken cancellationToken)
    {
        TokenResponse? result = s_tokens.GetValueOrDefault(request, null);
        if (result != null)
        {
            return result;
        }

        using (await s_lock.LockAsync(cancellationToken))
        {
            result = s_tokens.GetValueOrDefault(request, null);
            if (result == null)
            {
                result = await _innerProvider.GetTokenAsync(request, cancellationToken);
                s_tokens[request] = result;
            }

            return result;
        }
    }
}
