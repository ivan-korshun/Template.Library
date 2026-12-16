// Copyright © Korshun Ivan. All rights reserved.

using AutoFixture.NUnit4;
using FluentAssertions;
using Npgsql;
using NpgsqlTypes;
using NUnit.Framework;
using Template.Library.DataSource.Dapper;
using Template.Library.DataSource.DB.Records;

namespace Template.Library.UnitTests.DataSource.DB.Records;

[TestFixture]
public sealed class OptimisticRecordTests
{
    [Test]
    public async Task GetVersionString_Always_ConvertFromBase64String()
    {
        OptimisticRecord.GetVersionString(777).Should().Be("777");
    }

    [Test, AutoData]
    public async Task ParseVersionString_Always_ConvertFromBase64String(string name)
    {
        // Arrange
        using var command = new NpgsqlCommand();

        // Act
        XidParameter result = OptimisticRecord.ParseVersionString("555");

        // Assert
        result.AddParameter(command, name);
        command.Parameters[name].Should().BeEquivalentTo(new NpgsqlParameter
        {
            ParameterName = name,
            NpgsqlDbType = NpgsqlDbType.Xid,
            Value = 555
        }, o => o.Excluding(p => p.Collection));
    }
}
