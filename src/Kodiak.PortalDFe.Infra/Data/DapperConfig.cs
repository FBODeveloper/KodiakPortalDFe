using System.Data;
using System.Reflection;
using Dapper;
using Npgsql;

namespace Kodiak.PortalDFe.Infra.Data;

public static class DapperConfig
{
    private static bool _initialized;

    public static void Initialize()
    {
        if (_initialized) return;

        SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
        SqlMapper.AddTypeHandler(new DateTimeHandler());

        DefaultTypeMap.MatchNamesWithUnderscores = true;

        _initialized = true;
    }

    public static IDbConnection CreateConnection(string connectionString)
    {
        Initialize();
        return new NpgsqlConnection(connectionString);
    }
}

public class DateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
{
    public override void SetValue(IDbDataParameter parameter, DateOnly value)
    {
        parameter.Value = value.ToDateTime(TimeOnly.MinValue);
    }

    public override DateOnly Parse(object value)
    {
        return value switch
        {
            DateTime dateTime => DateOnly.FromDateTime(dateTime),
            DateOnly dateOnly => dateOnly,
            _ => throw new InvalidCastException($"Cannot cast {value.GetType()} to DateOnly")
        };
    }
}

public class DateTimeHandler : SqlMapper.TypeHandler<DateTime>
{
    public override void SetValue(IDbDataParameter parameter, DateTime value)
    {
        parameter.Value = value;
    }

    public override DateTime Parse(object value)
    {
        return value switch
        {
            DateTime dateTime => dateTime,
            DateTimeOffset offset => offset.DateTime,
            _ => throw new InvalidCastException($"Cannot cast {value.GetType()} to DateTime")
        };
    }
}
