using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc;
using semana4web.Models;
using semana4;

namespace semana4_2.Controllers
{
    public class PruebaController : Controller
    {
        public required Greeter.GreeterClient _client;

        [HttpGet]
        public async Task<IActionResult> Index(string name)
        {
            var canal = GrpcChannel.ForAddress("https://localhost:7298");
            _client = new Greeter.GreeterClient(canal);

            var request = new HelloRequest();
            request.Name = name;

            var response = await _client.SayHelloAsync(request);
            ViewBag.mensaje = response.Message;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListadoAlumnos()
        {
            var canal = GrpcChannel.ForAddress("https://localhost:7298");
            var client = new Alumno.AlumnoClient(canal);
            var request = new Empty();
            var response = await client.GetAllAlumnosAsync(request);

            List<AlumnoModel> alumnos = new List<AlumnoModel>();
            foreach(var alumno in response.Alumnos)
            {
                AlumnoModel alumnoModel = new AlumnoModel
                {
                    Id = alumno.Id.ToString(),
                    Nombre = alumno.Nombre,
                    Apellido = alumno.Apellido,
                    Carrera = alumno.Carrera
                };
                alumnos.Add(alumnoModel);
            };
            return View(alumnos);
        }

        [HttpGet]
        public async Task<IActionResult> AlumnoPorId(int id=0)
        {
            var canal = GrpcChannel.ForAddress("https://localhost:7298");
            var client = new Alumno.AlumnoClient(canal);
            var request = new AlumnoId { Id = id.ToString() };
            var response = await client.GetAlumnoByIdAsync(request);

                AlumnoModel alumnoModel = new AlumnoModel
                {
                    Id = response.Id.ToString(),
                    Nombre = response.Nombre,
                    Apellido = response.Apellido,
                    Carrera = response.Carrera
                };
               
            return View(alumnoModel);
        }
    }
}
