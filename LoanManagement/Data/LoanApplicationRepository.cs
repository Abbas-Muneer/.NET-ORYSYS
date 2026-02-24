using LoanManagement.Mvc.Models;
using Microsoft.Data.SqlClient;

namespace LoanManagement.Mvc.Data;

public sealed class LoanApplicationRepository : ILoanApplicationRepository
{
    private readonly string _connectionString;

    public LoanApplicationRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    public async Task<IReadOnlyList<LoanApplication>> GetAllAsync()
    {
        const string sql = """
            SELECT Id, CustomerName, NicPassportNumber, LoanType, InterestRate, LoanAmount, DurationMonths, Status, CreatedAt
            FROM LoanApplications
            ORDER BY CreatedAt DESC, Id DESC;
            """;

        var results = new List<LoanApplication>();
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(MapLoanApplication(reader));
        }

        return results;
    }

    public async Task<LoanApplication?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT Id, CustomerName, NicPassportNumber, LoanType, InterestRate, LoanAmount, DurationMonths, Status, CreatedAt
            FROM LoanApplications
            WHERE Id = @Id;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapLoanApplication(reader);
        }

        return null;
    }

    public async Task<bool> ExistsByNicAndLoanTypeAsync(string nicPassportNumber, LoanType loanType)
    {
        const string sql = """
            SELECT TOP 1 1
            FROM LoanApplications
            WHERE NicPassportNumber = @NicPassportNumber
              AND LoanType = @LoanType;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@NicPassportNumber", nicPassportNumber);
        command.Parameters.AddWithValue("@LoanType", loanType.ToString());

        var result = await command.ExecuteScalarAsync();
        return result is not null;
    }

    public async Task<int> CreateAsync(LoanApplication loanApplication)
    {
        const string sql = """
            DECLARE @CreatedAt DATETIME2 = SYSUTCDATETIME();
            DECLARE @LoanApplicationId INT;

            BEGIN TRANSACTION;

            INSERT INTO LoanApplications (CustomerName, NicPassportNumber, LoanType, InterestRate, LoanAmount, DurationMonths, Status, CreatedAt)
            VALUES (@CustomerName, @NicPassportNumber, @LoanType, @InterestRate, @LoanAmount, @DurationMonths, @Status, @CreatedAt);

            SET @LoanApplicationId = CAST(SCOPE_IDENTITY() AS INT);

            INSERT INTO CustomerDetails (LoanApplicationId, CustomerName, NicPassportNumber, CreatedAt)
            VALUES (@LoanApplicationId, @CustomerName, @NicPassportNumber, @CreatedAt);

            COMMIT TRANSACTION;

            SELECT @LoanApplicationId;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        try
        {
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@CustomerName", loanApplication.CustomerName);
            command.Parameters.AddWithValue("@NicPassportNumber", loanApplication.NicPassportNumber);
            command.Parameters.AddWithValue("@LoanType", loanApplication.LoanType.ToString());
            command.Parameters.AddWithValue("@InterestRate", loanApplication.InterestRate);
            command.Parameters.AddWithValue("@LoanAmount", loanApplication.LoanAmount);
            command.Parameters.AddWithValue("@DurationMonths", loanApplication.DurationMonths);
            command.Parameters.AddWithValue("@Status", loanApplication.Status.ToString());

            return (int)(await command.ExecuteScalarAsync() ?? 0);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new DuplicateLoanApplicationException();
        }
    }

    public async Task<bool> UpdateStatusAndDurationAsync(int id, LoanStatus status, int durationMonths)
    {
        const string sql = """
            UPDATE LoanApplications
            SET Status = @Status,
                DurationMonths = @DurationMonths
            WHERE Id = @Id;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Status", status.ToString());
        command.Parameters.AddWithValue("@DurationMonths", durationMonths);
        command.Parameters.AddWithValue("@Id", id);
        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = """
            BEGIN TRANSACTION;

            DELETE FROM CustomerDetails
            WHERE LoanApplicationId = @Id;

            DELETE FROM LoanApplications
            WHERE Id = @Id;

            COMMIT TRANSACTION;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        var affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }

    private static LoanApplication MapLoanApplication(SqlDataReader reader)
    {
        return new LoanApplication
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
            NicPassportNumber = reader.GetString(reader.GetOrdinal("NicPassportNumber")),
            LoanType = Enum.Parse<LoanType>(reader.GetString(reader.GetOrdinal("LoanType")), ignoreCase: true),
            InterestRate = reader.GetDecimal(reader.GetOrdinal("InterestRate")),
            LoanAmount = reader.GetDecimal(reader.GetOrdinal("LoanAmount")),
            DurationMonths = reader.GetInt32(reader.GetOrdinal("DurationMonths")),
            Status = Enum.Parse<LoanStatus>(reader.GetString(reader.GetOrdinal("Status")), ignoreCase: true),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }
}
