using Google.Protobuf;
using Grpc.Core;
using Microsoft.Data.SqlClient;

namespace semana4.Services
{
    public class AlumnoService : Alumno.AlumnoBase
    {
        string cadenaConexion = "Server=VM11;Database=semana05;Trusted_Connection=True;TrustServerCertificate=True;";

        List<AlumnoResponse> ListadoAlumnos()
        {
            List<AlumnoResponse> lista = new List<AlumnoResponse>();

            using (SqlConnection sqlConnection = new SqlConnection(cadenaConexion))
            {
                sqlConnection.Open();

                SqlCommand sqlCommand = new SqlCommand(
                    "SELECT * FROM alumno",
                    sqlConnection
                );

                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

                while (sqlDataReader.Read())
                {
                    AlumnoResponse alumno = new AlumnoResponse();

                    alumno.Id = sqlDataReader.GetInt32(0).ToString();
                    alumno.Nombre = sqlDataReader.GetString(1);
                    alumno.Apellido = sqlDataReader.GetString(2);
                    alumno.Carrera = sqlDataReader.GetString(3);

                    lista.Add(alumno);
                }
            }

            return lista;
        }

        AlumnoResponse AlumnoPorId(int id)
        {
            AlumnoResponse alumno = new AlumnoResponse();
            using (SqlConnection sqlConnection = new SqlConnection(cadenaConexion))
            {
                sqlConnection.Open();

                SqlCommand sqlCommand = new SqlCommand(
                    "SELECT * FROM alumno WHERE id = @id",
                    sqlConnection
                );

                sqlCommand.Parameters.AddWithValue("@id", id);

                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

                while (sqlDataReader.Read())
                {
                    alumno.Id = sqlDataReader.GetInt32(0).ToString();
                    alumno.Nombre = sqlDataReader.GetString(1);
                    alumno.Apellido = sqlDataReader.GetString(2);
                    alumno.Carrera = sqlDataReader.GetString(3);
                    break;
                }
            }

            return alumno;
        }

        public override Task<AlumnoCollectionResponse> GetAllAlumnos(
            Empty request,
            ServerCallContext serverCallContext)
        {
            AlumnoCollectionResponse response = new AlumnoCollectionResponse();

            response.Alumnos.AddRange(ListadoAlumnos());

            return Task.FromResult(response);
        }

        public override Task<AlumnoResponse> GetAlumnoById(
            AlumnoId request,
            ServerCallContext serverCallContext)
        {
            AlumnoResponse response = new AlumnoResponse();
            response = AlumnoPorId(int.Parse(request.Id));
            return Task.FromResult(response);
        }

        public override Task<AlumnoResponse> SaveAlumno(
            AlumnoRequest request,
            ServerCallContext serverCallContext)
        {
            AlumnoResponse response = new AlumnoResponse();
            using (SqlConnection sqlConnection = new SqlConnection(cadenaConexion))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand(
                    "INSERT INTO alumno (id, nombre, apellido, carrera) VALUES (@nombre, @apellido, @carrera);",
                    sqlConnection
                );
                sqlCommand.Parameters.AddWithValue("@id", request.Id);
                sqlCommand.Parameters.AddWithValue("@nombre", request.Nombre);
                sqlCommand.Parameters.AddWithValue("@apellido", request.Apellido);
                sqlCommand.Parameters.AddWithValue("@carrera", request.Carrera);
                int newId = Convert.ToInt32(sqlCommand.ExecuteScalar());
                response.Id = newId.ToString();
                response.Nombre = request.Nombre;
                response.Apellido = request.Apellido;
                response.Carrera = request.Carrera;
            }
            return Task.FromResult(response);
        }
    }
}