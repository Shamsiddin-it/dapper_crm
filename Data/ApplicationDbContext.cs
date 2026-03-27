using Npgsql;

public class ApplicationDbContext
{
    private readonly string connString = "Host=localhost;Port=5432;Database=dapper_crm;Username=postgres;Password=907708429";

    public NpgsqlConnection Connect()=> new NpgsqlConnection(connString);
}