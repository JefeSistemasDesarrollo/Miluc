namespace Miluc.Client.Interfaces.Nomina.SeguridadSocial
{
    public interface IReporteMatrizClienteService
    {
        Task ExportarReporteGeneralMatrizAsync(int? empresaId = null, int? empleadoId = null);
        Task ExportarSaludEstiloVidaAsync(int? empresaId = null, int? empleadoId = null);
        Task ExportarViviendaTransporteAsync(int? empresaId = null, int? empleadoId = null);
        Task ExportarFormacionAcademicaAsync(int? empresaId = null, int? empleadoId = null);
        Task ExportarExperienciaLaboralAsync(int? empresaId = null, int? empleadoId = null);
    }
}
