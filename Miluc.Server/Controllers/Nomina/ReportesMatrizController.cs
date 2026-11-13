using Microsoft.AspNetCore.Mvc;
using Miluc.Server.Interfaces.Nomina;
using Miluc.Server.Models.Nomina;
using Miluc.Server.Security;

namespace Miluc.Server.Controllers.Nomina
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesMatrizController(IReportesMatrizService _reportesMatriz) : ControllerBase
    {
        [HttpGet("ExportarMatriz")]
        [PermissionAuthorize("Matriz.Reporte")]
        public async Task<IActionResult> ExportarEmpleadosAsync(int? empresaId = null, int? empleadoId = null)
        {
            try
            {
                Stream stream =
                    await _reportesMatriz.ExportarReporteGeneralMatrizAsync(empresaId, empleadoId);

                string nombreArchivo =
                    $"Matriz_Completa_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
        [HttpGet("ExportarSalud")]
        [PermissionAuthorize("Matriz.Reporte")]
        public async Task<IActionResult> EportarSaludEstiloVidaAsync(int? empresaId = null, int? empleadoId = null)
        {
            try
            {

                Stream stream =
                    await _reportesMatriz.ExportarSaludEstiloVidaAsync(empresaId, empleadoId);

                string nombreArchivo =
                    $"salud_estilo_vida_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }




        }


        [HttpGet("ExportarViviendaTransporte")]
        [PermissionAuthorize("Matriz.Reporte")]
        public async Task<IActionResult> ExportarViviendaTransporteAsync(int? empresaId = null, int? empleadoId = null)
        {
            try
            {
                Stream stream =
                    await _reportesMatriz.ExportarViviendaTransporteAsync(empresaId, empleadoId);

                string nombreArchivo =
                    $"Vivienda_Transporte_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
        [HttpGet("ExportarFormacionAcademica")]
        [PermissionAuthorize("Matriz.Reporte")]
        public async Task<IActionResult> ExportarFormacionAcademicaAsync(int? empresaId = null, int? empleadoId = null)
        {
            try
            {
                Stream stream =
                    await _reportesMatriz.ExportarFormacionAcademicaAsync(empresaId, empleadoId);

                string nombreArchivo =
                    $"Formacion_Academica_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
        [HttpGet("ExportarExperienciaLaboral")]
        [PermissionAuthorize("Matriz.Reporte")]
        public async Task<IActionResult> ExportarExperienciaLaboralAsync(int? empresaId = null, int? empleadoId = null)
        {
            try
            {
                Stream stream =
                    await _reportesMatriz.ExportarExperienciaLaboralAsync(empresaId, empleadoId);

                string nombreArchivo =
                    $"Experiencia_Laboral_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.ToString());
            }
        }
    }
}
