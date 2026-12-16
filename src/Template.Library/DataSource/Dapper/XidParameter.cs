// Copyright © Korshun Ivan. All rights reserved.

using System.Data;
using Dapper;
using Npgsql;
using NpgsqlTypes;

namespace Template.Library.DataSource.Dapper;

public sealed class XidParameter(uint value) : SqlMapper.ICustomQueryParameter
{
    public void AddParameter(IDbCommand command, string name)
    {
        command.Parameters.Add(new NpgsqlParameter
        {
            ParameterName = name,
            NpgsqlDbType = NpgsqlDbType.Xid,
            Value = value
        });
    }
}
