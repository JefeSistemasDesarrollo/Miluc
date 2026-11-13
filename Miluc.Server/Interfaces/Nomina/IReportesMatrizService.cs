namespace Miluc.Server.Interfaces.Nomina
{
    public interface IReportesMatrizService
    {
        Task<Stream> ExportarReporteGeneralMatrizAsync(int? empresaId = null, int? empleadoId = null);
        Task<Stream> ExportarSaludEstiloVidaAsync(int? empresaId = null, int? empleadoId = null);
        Task<Stream> ExportarViviendaTransporteAsync(int? empresaId = null, int? empleadoId = null);
        Task<Stream> ExportarFormacionAcademicaAsync(int? empresaId = null, int? empleadoId = null);
        Task<Stream> ExportarExperienciaLaboralAsync(int? empresaId = null, int? empleadoId = null);


    }
}
