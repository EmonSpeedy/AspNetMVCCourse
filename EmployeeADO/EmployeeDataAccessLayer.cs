using EmployeeADO.Models;
using Microsoft.Data.SqlClient;
namespace EmployeeADO
{
    public class EmployeeDataAccessLayer
    {
        string connstring = ConnectionString.GetConnectionString();

        public List<Employee> GetEmployees()
        {
            List<Employee> lstemployee = new List<Employee>();

            using SqlConnection conn = new SqlConnection(connstring);
            string query = "ShowAllEmployee";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Employee emp = new Employee();
                emp.Id = Convert.ToInt32(reader["Id"]);
                emp.Name = reader["Name"].ToString() ?? string.Empty;
                emp.Gender = reader["Gender"].ToString() ?? string.Empty;
                emp.Age = Convert.ToInt32(reader["Age"]);
                emp.City = reader["City"].ToString() ?? string.Empty;
                emp.Designation = reader["Designation"].ToString() ?? string.Empty;

                lstemployee.Add(emp);
            }
            conn.Close();
            return lstemployee;
        }

        public void AddEmployee(Employee emp)
        {
            using SqlConnection conn = new SqlConnection(connstring);
            string query = "AddEmployee";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@name", emp.Name);
            cmd.Parameters.AddWithValue("@gender", emp.Gender);
            cmd.Parameters.AddWithValue("@age", emp.Age);
            cmd.Parameters.AddWithValue("@city", emp.City);
            cmd.Parameters.AddWithValue("@designation", emp.Designation);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        public Employee GetEmployee(int id)
        {
            Employee emp = new Employee();

            using SqlConnection conn = new SqlConnection(connstring);
            string query = $"ShowEmployee";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                emp.Id = Convert.ToInt32(reader["Id"]);
                emp.Name = reader["Name"].ToString() ?? string.Empty;
                emp.Gender = reader["Gender"].ToString() ?? string.Empty;
                emp.Age = Convert.ToInt32(reader["Age"]);
                emp.City = reader["City"].ToString() ?? string.Empty;
                emp.Designation = reader["Designation"].ToString() ?? string.Empty;
            }
            return emp;
        }
        public void EditEmployee(Employee emp)
        {
            using SqlConnection conn = new SqlConnection(connstring);
            string query = "UpdateEmployee";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id", emp.Id);
            cmd.Parameters.AddWithValue("@name", emp.Name);
            cmd.Parameters.AddWithValue("@gender", emp.Gender);
            cmd.Parameters.AddWithValue("@age", emp.Age);
            cmd.Parameters.AddWithValue("@city", emp.City);
            cmd.Parameters.AddWithValue("@designation", emp.Designation);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        public void DeleteEmployee(int id) 
        {
            using SqlConnection conn = new SqlConnection(connstring);
            string query = "DeleteEmployee";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

    }
}
