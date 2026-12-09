namespace Miluc.Server.Interfaces.Nomina
{
    public interface IReportesRrhh
    {
        Task<Stream>ExportarEmpleadosAsync(int? empresaId = null, bool? Activo = null, string? filtro = null);
        Task<Stream>DescargarInfoFamiliarAsync(int? empresaId = null, int? empleadoId = null, bool? activo = null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null);
        Task <Stream>ExportarContratos(int? empresaId= null, int? empleadoId = null, bool? activo = null, bool? contratoActivo = null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null);
        Task<Stream>ExportarEsquemaVacunacion(int? empresaId = null, int? empleadoId = null, bool? activo = null, bool? vacunaActiva = null, DateTime? fechaVacuna = null, string? filtro = null);
        Task<Stream> ExportarSeguridadSocial(int? empresaId = null, int? empleadoId = null, bool? activo = null, string? filtro = null);
    }
}
