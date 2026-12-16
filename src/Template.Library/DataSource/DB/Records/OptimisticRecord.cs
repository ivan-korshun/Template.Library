// Copyright © Korshun Ivan. All rights reserved.

using System.Globalization;
using Template.Library.DataSource.Dapper;

namespace Template.Library.DataSource.DB.Records;

/// <summary>
/// Optimistic concurrency
/// </summary>
public class OptimisticRecord
{
    public required uint Xmin { get; init; }

    public static XidParameter ParseVersionString(string version)
    {
        return new XidParameter(uint.Parse(version.AsSpan().Trim('"'), CultureInfo.InvariantCulture));
    }

    public static string GetVersionString(uint version)
    {
        return version.ToString(CultureInfo.InvariantCulture);
    }
}
