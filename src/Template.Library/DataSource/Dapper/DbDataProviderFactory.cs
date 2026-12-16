// Copyright © Korshun Ivan. All rights reserved.

using System.Data.Common;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;
using Polly;
using Polly.Retry;

namespace Template.Library.DataSource.Dapper;

public class DbDataProviderFactory : IDbDataProviderFactory
{
    private readonly Lazy<ResiliencePipeline> _idempotentPolicy;
    private readonly Lazy<ResiliencePipeline> _nonIdempotentPolicy;

    public DbDataProviderFactory(IOptions<RetryStrategyOptions> options, ILoggerFactory loggerFactory)
    {
        _idempotentPolicy = new Lazy<ResiliencePipeline>(() => BuildResiliencePipeline(
            options.Value, loggerFactory, b => b.Handle<NpgsqlException>(e => e.IsTransient)));

        _nonIdempotentPolicy = new Lazy<ResiliencePipeline>(() => BuildResiliencePipeline(
            options.Value, loggerFactory));
    }

    public IDbDataProvider CreateProvider(string connectionString)
    {
        return new DbDataProvider(
            CreateConnection(connectionString), _idempotentPolicy.Value, _nonIdempotentPolicy.Value);
    }

    protected virtual DbConnection CreateConnection(string connectionString)
    {
        return new NpgsqlConnection(connectionString);
    }

    private static ResiliencePipeline BuildResiliencePipeline(
        RetryStrategyOptions options, ILoggerFactory loggerFactory, Action<PredicateBuilder<object>>? action = null)
    {
        PredicateBuilder<object> predicateBuilder = new PredicateBuilder().Handle<TimeoutException>();
        action?.Invoke(predicateBuilder);

        return new ResiliencePipelineBuilder()
            .ConfigureTelemetry(loggerFactory)
            .AddRetry(new RetryStrategyOptions
            {
                BackoffType = options.BackoffType,
                MaxRetryAttempts = options.MaxRetryAttempts,
                Delay = options.Delay,
                UseJitter = options.UseJitter,
                ShouldHandle = predicateBuilder
            })
            .Build();
    }
}
