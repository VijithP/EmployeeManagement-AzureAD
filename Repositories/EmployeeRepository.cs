using Microsoft.Data.SqlClient;
using System.Data;
using EmployeeManagement.Models;

public class EmployeeRepository
{
    private readonly string _connectionString;

    public EmployeeRepository(IConfiguration configuration)
    {
        _connectionString = configuration
            .GetConnectionString("AzureDbConnection")!;
    }

    // GET ALL EMPLOYEES
    public async Task<List<EmployeeModel>> GetEmployees()
    {
        var employees = new List<EmployeeModel>();

  
        using (SqlConnection con = new SqlConnection(_connectionString))
        {
            await con.OpenAsync();

            string query = "SELECT Id, Name, Email, Salary FROM Employees";

            using SqlCommand cmd = new SqlCommand(query, con);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                employees.Add(new EmployeeModel
                {
                    Id = reader.GetInt32("Id"),
                    Name = reader.GetString("Name"),
                    Email = reader.GetString("Email"),
                    Salary = reader.GetDecimal("Salary")
                });
            }
        }

        return employees;
    }

    // INSERT EMPLOYEE
    public async Task<int> AddEmployee(EmployeeModel employee)
    {
        using SqlConnection con = new SqlConnection(_connectionString);

        await con.OpenAsync();

        string query = @"INSERT INTO Employees (Name, Email, Salary)
                         VALUES (@Name, @Email, @Salary)";

        using SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100)
            .Value = employee.Name;

        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150)
            .Value = employee.Email;

        cmd.Parameters.Add("@Salary", SqlDbType.Decimal)
            .Value = employee.Salary;

        return await cmd.ExecuteNonQueryAsync();
    }

    // GET EMPLOYEE BY ID
    public async Task<EmployeeModel?> GetEmployeeById(int id)
    {
        using SqlConnection con = new SqlConnection(_connectionString);

        await con.OpenAsync();

        string query = "SELECT * FROM Employees WHERE Id = @Id";

        using SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new EmployeeModel
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Salary = reader.GetDecimal(reader.GetOrdinal("Salary"))
            };
        }

        return null;
    }

    // DELETE EMPLOYEE
    public async Task<int> DeleteEmployee(int id)
    {
        using SqlConnection con = new SqlConnection(_connectionString);

        await con.OpenAsync();

        string query = "DELETE FROM Employees WHERE Id = @Id";

        using SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        return await cmd.ExecuteNonQueryAsync();
    }
}