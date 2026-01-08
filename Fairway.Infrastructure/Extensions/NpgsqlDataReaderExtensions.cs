using Npgsql;

namespace Fairway.Infrastructure.Extensions;

public static class NpgsqlDataReaderExtensions
{
    extension(NpgsqlDataReader reader)
    {
        public Guid GetSafeGuid(string columnName)
        {
            var rawGuid = reader[columnName].ToString();
            return Guid.TryParse(rawGuid, out var guid) 
                ? guid 
                : throw new Exception($"column {columnName} contains an invalid {rawGuid}");
        }

        public string GetSafeString(string columnName)
        {
            var rawString = reader[columnName].ToString();
            return rawString.Trim();
        }
    }
}