using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using MvcNetCoreLinqToSqlInjection.Models;
using System.Data;

namespace MvcNetCoreLinqToSqlInjection.Repositories
{
    public class RepositoryDoctoresSQLServer
    {
        private SqlConnection cn;
        private SqlCommand com;
        private DataTable tablaDocotor;
        public RepositoryDoctoresSQLServer()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;User ID=sa;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            string sql = "select * from DOCTOR";
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaDocotor = new DataTable();
            ad.Fill(this.tablaDocotor);
        }

        public List<Doctor> GetDoctores()
        {
            var consulta = from datos in this.tablaDocotor.AsEnumerable()
                           select datos;
            List<Doctor> doctores = new List<Doctor>();

            foreach (var row in consulta)
            {
                Doctor d = new Doctor();
                d.IdDoctor = row.Field<int>("DOCTOR_NO");
                d.Apellido = row.Field<string>("APELLIDO");
                d.Especialidad = row.Field<string>("ESPECIALIDAD");
                d.Salario = row.Field<int>("SALARIO");
                d.IdHospital = row.Field<int>("HOSPITAL_COD");
                doctores.Add(d);
            }

            return doctores;
        }

        public async Task CreateDoctor(int id, string apellidos, string especialidad, int salario, int hospital)
        {
            string sql = "INSERT INTO DOCTOR VALUES (@hospital, @id, @apellidos, @especialidad, @salario)";
            this.com.Parameters.AddWithValue("@id", id);
            this.com.Parameters.AddWithValue("@apellidos", apellidos);
            this.com.Parameters.AddWithValue("@especialidad", especialidad);
            this.com.Parameters.AddWithValue("@salario", salario);
            this.com.Parameters.AddWithValue("@hospital", hospital);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();

        }
    }
}
