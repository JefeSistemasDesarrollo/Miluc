using Microsoft.JSInterop;
using Miluc.Client.Interfaces.Nomina.SeguridadSocial;

namespace Miluc.Client.Servicios.Nomina
{
    public class ReporteMatrizClienteService(HttpClient _httpClient, IJSRuntime js) : IReporteMatrizClienteService
    {
        public async Task ExportarExperienciaLaboralAsync(int? empresaId = null, int? empleadoId = null)
        {
          var parametros = new List<string>();
            if (empresaId.HasValue)
                parametros.Add($"empresaId={empresaId}");
            if (empleadoId.HasValue)
                parametros.Add($"empleadoId={empleadoId}");
            var url = "api/ReportesMatriz/ExportarExperienciaLaboral";
           if(parametros.Any())
                url += "?" + string.Join("&", parametros);
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception("Error al exportar experiencia laboral");
            }
            var archivo = await response.Content.ReadAsByteArrayAsync();
            await js.InvokeVoidAsync(
                "descargarArchivo",
                $"Experiencia_Laboral_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
                archivo).AsTask();
        }

        public async Task ExportarFormacionAcademicaAsync(int? empresaId = null, int? empleadoId = null)
        {
            var parametros = new List<string>();
            if (empresaId.HasValue)
                parametros.Add($"empresaId={empresaId}");
            if (empleadoId.HasValue)
                parametros.Add($"empleadoId={empleadoId}");
            var url = "api/ReportesMatriz/ExportarFormacionAcademica";
            if (parametros.Any())
                url += "?" + string.Join("&", parametros);
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception("Error al exportar formación académica");
            }
            var archivo = await response.Content.ReadAsByteArrayAsync();
            await js.InvokeVoidAsync(
                "descargarArchivo",
                $"Formacion_Academica_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
                archivo);
        }

        public async Task ExportarSaludEstiloVidaAsync(int? empresaId = null, int? empleadoId = null)
        {
            var parametros = new List<string>();
            if (empresaId.HasValue)
                parametros.Add($"empresaId={empresaId}");
            if (empleadoId.HasValue)
                parametros.Add($"empleadoId={empleadoId}");
            var url = "api/ReportesMatriz/ExportarSalud";
            if (parametros.Any())
                url += "?" + string.Join("&", parametros);
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception("Error al exportar salud y estilo de vida");
            }
            var archivo = await response.Content.ReadAsByteArrayAsync();
            await js.InvokeVoidAsync(
                "descargarArchivo",
                $"Salud_Estilo_Vida_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
                archivo);
        }

        public async Task ExportarViviendaTransporteAsync(int? empresaId = null, int? empleadoId = null)
        {
            var parametros = new List<string>();
            if (empresaId.HasValue)
                parametros.Add($"empresaId={empresaId}");
            if (empleadoId.HasValue)
                parametros.Add($"empleadoId={empleadoId}");
            var url = "api/ReportesMatriz/ExportarViviendaTransporte";
            if (parametros.Any())
                url += "?" + string.Join("&", parametros);
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception("Error al exportar vivienda y transporte");
            }
            var archivo = await response.Content.ReadAsByteArrayAsync();
            await js.InvokeVoidAsync(
                "descargarArchivo",
                $"Vivienda_Transporte_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
                archivo);
        }

        public async Task ExportarReporteGeneralMatrizAsync(int? empresaId = null, int? empleadoId = null)
        {
            var parametros = new List<string>();
            if (empresaId.HasValue)
                parametros.Add($"empresaId={empresaId}");
            if (empleadoId.HasValue)
                parametros.Add($"empleadoId={empleadoId}");
            var url = "/api/ReportesMatriz/ExportarMatriz";
           var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception("Error al exportar reporte general de matriz");
            }
            var archivo = await response.Content.ReadAsByteArrayAsync();
            await js.InvokeVoidAsync(
                "descargarArchivo",
                $"Reporte_General_Matriz_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
                archivo);
        }
    }
}
