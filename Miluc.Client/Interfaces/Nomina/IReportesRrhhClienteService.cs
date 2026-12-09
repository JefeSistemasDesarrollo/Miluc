namespace Miluc.Client.Interfaces.Nomina
{
    public interface IReportesRrhhClienteService
    {
        Task ExportarEmpleadosAsync(int? empresaId = null, bool? Activo = null, string? filtro = null);
        Task DescargarInfoFamiliarAsync(int? empresaId = null, int? empleadoId = null, bool? activo = null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null);
        Task ExportarContratos(int? empresaId = null, int? empleadoId = null, bool? activo = null, bool? contratoActivo= null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null);
        Task ExportarEsquemaVacunacion(int? empresaId = null, int? empleadoId = null, bool? activo = null, bool? vacunaActiva = null, DateTime? fechaVacuna = null, string? filtro = null);
        Task ExportarSeguridadSocial(int? empresaId = null, int? empleadoId = null, bool? activo = null, string? filtro = null);

    }
}
