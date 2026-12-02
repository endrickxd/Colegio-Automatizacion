using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using ColegioCrud.Models;
namespace ColegioCrud.Services
{
    

    public class EstudianteService
    {
        private readonly HttpClient _httpClient;

        public EstudianteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Estudiante>> GetEstudiantesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Estudiante>>("https://localhost:7201/api/Estudiantes");
        }
    }

}
