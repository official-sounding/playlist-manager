using System.Data;
using Dapper;
using Microsoft.Data.Sqlite;
using PlaylistManager.Data;

namespace PlaylistManager.API;

public class SqliteDbContext(IConfiguration config) : IDbContext
{
    public IDbConnection DbConnection => new SqliteConnection(config.GetConnectionString("main"));
}