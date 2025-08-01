using Microsoft.Data.SqlClient;
using System.Data;

namespace ADO.NET_CRUD_Demo
{
    public class EmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        
        public List<Employee> GetAllEmployees()
        {
            var listOfEmployee = new List<Employee>();
            
            using SqlConnection cnctn = new(_connectionString);
            using SqlCommand cmd = new("SELECT * FROM EmployeeDetail", cnctn);

            if (cnctn.State == ConnectionState.Closed)
                cnctn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                listOfEmployee.Add(new Employee
                {
                    EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                    FirstName = reader["FirstName"].ToString()!,
                    LastName = reader["LastName"].ToString()!,
                    Salary = Convert.ToDecimal(reader["Salary"]),
                    JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                    Department = reader["Department"].ToString()!,
                    Gender = reader["Gender"].ToString()!
                });
            }
            
            return listOfEmployee;
        }

        public Employee GetEmployeeById(int id)
        {
            using SqlConnection cnctn = new(_connectionString);
            using SqlCommand cmd = new("SELECT * FROM EmployeeDetail WHERE EmployeeID = @EmployeeID", cnctn);
            cmd.Parameters.AddWithValue("@EmployeeID", id);

            if (cnctn.State == ConnectionState.Closed)
                cnctn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Employee
                {
                    EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                    FirstName = reader["FirstName"].ToString()!,
                    LastName = reader["LastName"].ToString()!,
                    Salary = Convert.ToDecimal(reader["Salary"]),
                    JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                    Department = reader["Department"].ToString()!,
                    Gender = reader["Gender"].ToString()!
                };
            }
            return null;

            //using SqlDataAdapter adapter = new(cmd);
            //DataTable dt = new(); // Create empty DataTable
            //adapter.Fill(dt);
            
            //var employees = dt.AsEnumerable().Select(row => new Employee
            //{
            //    EmployeeID = row.Field<int>("EmployeeID"),
            //    FirstName = row.Field<string>("FirstName"),
            //    LastName = row.Field<string>("LastName"),
            //    Salary = row.Field<decimal>("Salary"),
            //    JoiningDate = row.Field<DateTime>("JoiningDate"),
            //    Department = row.Field<string>("Department"),
            //    Gender = row.Field<string>("Gender")
            //}).ToList();

            //return null;
        }

        public void AddEmployee(Employee emp)
        {
            using SqlConnection cnctn = new(_connectionString);
            using SqlCommand cmd = new(@"INSERT INTO EmployeeDetail (FirstName, LastName, Salary, JoiningDate, Department, Gender) 
                                     VALUES (@FirstName, @LastName, @Salary, @JoiningDate, @Department, @Gender)", cnctn);

            cmd.Parameters.AddWithValue("@FirstName", emp.FirstName);
            cmd.Parameters.AddWithValue("@LastName", emp.LastName);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.Parameters.AddWithValue("@JoiningDate", emp.JoiningDate);
            cmd.Parameters.AddWithValue("@Department", emp.Department);
            cmd.Parameters.AddWithValue("@Gender", emp.Gender);

            if (cnctn.State == ConnectionState.Closed)
                cnctn.Open();

            cmd.ExecuteNonQuery();
        }

        public void UpdateEmployee(Employee emp)
        {
            using SqlConnection cnctn = new(_connectionString);
            using SqlCommand cmd = new(@"UPDATE EmployeeDetail 
                                     SET FirstName = @FirstName, LastName = @LastName, Salary = @Salary,
                                         JoiningDate = @JoiningDate, Department = @Department, Gender = @Gender
                                     WHERE EmployeeID = @EmployeeID", cnctn);

            cmd.Parameters.AddWithValue("@EmployeeID", emp.EmployeeID);
            cmd.Parameters.AddWithValue("@FirstName", emp.FirstName);
            cmd.Parameters.AddWithValue("@LastName", emp.LastName);
            cmd.Parameters.AddWithValue("@Salary", emp.Salary);
            cmd.Parameters.AddWithValue("@JoiningDate", emp.JoiningDate);
            cmd.Parameters.AddWithValue("@Department", emp.Department);
            cmd.Parameters.AddWithValue("@Gender", emp.Gender);

            if (cnctn.State == ConnectionState.Closed)
                cnctn.Open();

            cmd.ExecuteNonQuery();
        }

        public void DeleteEmployee(int id)
        {
            using SqlConnection cnctn = new(_connectionString);
            using SqlCommand cmd = new("DELETE FROM EmployeeDetail WHERE EmployeeID = @EmployeeID", cnctn);
            cmd.Parameters.AddWithValue("@EmployeeID", id);

            if(cnctn.State == ConnectionState.Closed)
                cnctn.Open();

            cmd.ExecuteNonQuery();
        }
    }
}
