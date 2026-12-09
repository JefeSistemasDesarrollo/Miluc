using Microsoft.JSInterop;
using Miluc.Client.Interfaces.Nomina;
using IJSRuntime = Microsoft.JSInterop.IJSRuntime;

    


public class ReportesRrhhService( HttpClient httpClient, IJSRuntime js) : IReportesRrhhClienteService
{
    

    public async Task ExportarEmpleadosAsync(int? empresaId = null, bool? activo = null, string? filtro = null)
    {
        var parametros = new List<string>();

        if (empresaId.HasValue)
            parametros.Add($"empresaId={empresaId}");

        if (activo.HasValue)
            parametros.Add($"activo={activo}");

        if (!string.IsNullOrEmpty(filtro))
            parametros.Add($"filtro={Uri.EscapeDataString(filtro)}");

        var url = "api/ReportesRrhh/ExportarEmpleados";

        if (parametros.Any())
            url += "?" + string.Join("&", parametros);

        var response = await httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        var archivo = await response.Content.ReadAsByteArrayAsync();

        await js.InvokeVoidAsync(
            "descargarArchivo",
            $"Empleados_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
            archivo);
    }

    public async Task ExportarEsquemaVacunacion(int? empresaId = null, int? empleadoId = null, bool? activo = null, bool? vacunaActiva = null, DateTime? fechaVacuna = null, string? filtro = null)
    {
        var parametros = new List<string>();
        if (empresaId.HasValue)
            parametros.Add($"empresaId={empresaId}");
        if (empleadoId.HasValue)
            parametros.Add($"empleadoId={empleadoId}");
        if (activo.HasValue)
            parametros.Add($"activo={activo}");
        if (vacunaActiva.HasValue)
            parametros.Add($"vacunaActiva={vacunaActiva}");
        if (fechaVacuna.HasValue)
            parametros.Add($"fechaVacuna={fechaVacuna.Value.ToString("yyyy-MM-dd")}");
        var url = "api/ReportesRrhh/ExportarEsquemaVacunacion";
        if (parametros.Any())
            url += "?" + string.Join("&", parametros);

        var response = await httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        var archivo = await response.Content.ReadAsByteArrayAsync();

        await js.InvokeVoidAsync(
            "descargarArchivo",
            $"EsquemaVacunacion_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
            archivo);





    }

    public async Task ExportarSeguridadSocial(int? empresaId = null, int? empleadoId = null, bool? activo = null, string? filtro = null)
    {
        var parametros = new List<string>();
        if(empresaId.HasValue)
            parametros.Add($"empresaId={empresaId}");
        if (empleadoId.HasValue)
            parametros.Add($"empleadoId={empleadoId}");
        if (activo.HasValue)
            parametros.Add($"activo={activo}");
        if (!string.IsNullOrEmpty(filtro))
            parametros.Add($"filtro={Uri.EscapeDataString(filtro)}");
        var url = "api/ReportesRrhh/ExportarSeguridadSocial";
        if (parametros.Any())
            url += "?" + string.Join("&", parametros);
        var response = await httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
        var archivo = await response.Content.ReadAsByteArrayAsync();
        await js.InvokeVoidAsync(
            "descargarArchivo",
            $"SeguridadSocial_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
            archivo);
    }
    public async Task DescargarInfoFamiliarAsync(int? empresaId = null, int? empleadoId = null, bool? activo = null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null)
    {
        var parametros = new List<string>();
        if (empresaId.HasValue)
            parametros.Add($"empresaId={empresaId}");
        if (empleadoId.HasValue)
            parametros.Add($"empleadoId={empleadoId}");
        if (activo.HasValue)
            parametros.Add($"activo={activo}");
        if (!string.IsNullOrEmpty(filtro))
            parametros.Add($"filtro={Uri.EscapeDataString(filtro)}");
        if (fechaInicioDesde.HasValue)
            parametros.Add($"fechaInicioDesde={fechaInicioDesde.Value.ToString("yyyy-MM-dd")}");
        if (fechaInicioHasta.HasValue)
            parametros.Add($"fechaInicioHasta={fechaInicioHasta.Value.ToString("yyyy-MM-dd")}");
        var url = "/api/ReportesRrhh/DescargarInfoFamiliar";
        if (parametros.Any())
            url += "?" + string.Join("&", parametros);
        var response = await httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
        var archivo = await response.Content.ReadAsByteArrayAsync();
        await js.InvokeVoidAsync(
            "descargarArchivo",
            $"InfoFamiliar_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
            archivo);

    }

    public async Task ExportarContratos(int? empresaId = null, int? empleadoId = null, bool? activo = null, bool? contratoActivo = null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null)
    {
       
        var parametros = new List<string>();
        if (empresaId.HasValue)
            parametros.Add($"empresaId={empresaId}");
        if (empleadoId.HasValue)
            parametros.Add($"empleadoId={empleadoId}");
        if (activo.HasValue)
            parametros.Add($"activo={activo}");
        if (!string.IsNullOrEmpty(filtro))
            parametros.Add($"filtro={Uri.EscapeDataString(filtro)}");
        if (fechaInicioDesde.HasValue)
            parametros.Add($"fechaInicioDesde={fechaInicioDesde.Value.ToString("yyyy-MM-dd")}");
        if (fechaInicioHasta.HasValue)
            parametros.Add($"fechaInicioHasta={fechaInicioHasta.Value.ToString("yyyy-MM-dd")}");
        var url = "/api/ReportesRrhh/ExportarContrataciones";
        if (parametros.Any())
            url += "?" + string.Join("&", parametros);
        var response = await httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
        var archivo = await response.Content.ReadAsByteArrayAsync();
        await js.InvokeVoidAsync(
            "descargarArchivo",
            $"Contrataciones_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
            archivo);
    }
}