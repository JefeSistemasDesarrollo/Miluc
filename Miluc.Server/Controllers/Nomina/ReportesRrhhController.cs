using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Miluc.Server.Interfaces.Nomina;
using Miluc.Server.Security;

namespace Miluc.Server.Controllers.Nomina
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesRrhhController(IReportesRrhh _reportesRrhh) : ControllerBase
    {
        [HttpGet("ExportarEmpleados")]
        [PermissionAuthorize("Employee.Reporte")]
        public async Task<IActionResult> ExportarEmpleadosAsync(int? empresaId = null, bool? activo = null, string? filtro = null)
        {
            try
            {
                Stream stream =
                    await _reportesRrhh.ExportarEmpleadosAsync(
                        empresaId,
                        activo,
                        filtro);

                string nombreArchivo =
                    $"Empleados_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("DescargarInfoFamiliar")]
        [PermissionAuthorize("informacionFamiliar.Reporte")]
        public async Task<IActionResult> DescargarInfoFamiliarAsync(int? empresaId = null, int? empleadoId = null, bool? activo = null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null)
        {
            try
            {
                Stream stream =
                    await _reportesRrhh.DescargarInfoFamiliarAsync(
                        empresaId,
                        empleadoId,
                        activo,
                        fechaInicioDesde,
                        fechaInicioHasta,
                        filtro);

                string nombreArchivo =
                    $"InfoFamiliar_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                var mensaje = ex.Message.Replace("'", "\\'");

                return Content(
                    $"""
                    <script>
                        alert('{mensaje}');
                        window.history.back();
                    </script>
                    """,
                    "text/html");
            }
        }
        [HttpGet("ExportarContrataciones")]
        [Authorize]
        [PermissionAuthorize("Reportes.ContratoLaboral")]
        public async Task<IActionResult> ExportarContratacionesAsync(int? empresaId = null, int? empleadoId = null, bool? activo = null,bool? contratoActivo = null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null)
        {
            try
            {
                Stream stream =
                    await _reportesRrhh.ExportarContratos(
                        empresaId,
                        empleadoId,
                        activo,
                        contratoActivo,
                        fechaInicioDesde,
                        fechaInicioHasta,
                        filtro);

                string nombreArchivo =
                    $"Contrataciones_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("ExportarEsquemaVacunacion")]
        [PermissionAuthorize("Reporte.EsquemaVacunacion")]
        public async Task<IActionResult> ExportarEsquemaVacunacionAsync(int? empresaId = null, int? empleadoId = null, bool? activo = null, bool? vacunaActiva = null, DateTime? fechaVacuna = null, string? filtro = null)
        {
            try
            {
                Stream stream =
                    await _reportesRrhh.ExportarEsquemaVacunacion(
                        empresaId,
                        empleadoId,
                        activo,
                        vacunaActiva,
                        fechaVacuna,
                        filtro);

                string nombreArchivo =
                    $"EsquemaVacunacion_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("ExportarSeguridadSocial")]
        [PermissionAuthorize("Reportes.SeguridadSocial")]
        public async Task<IActionResult> ExportarSeguridadSocialAsync(int? empresaId = null, int? empleadoId = null, bool? activo = null, string? filtro = null)
        {
            try
            {
                Stream stream =
                    await _reportesRrhh.ExportarSeguridadSocial(
                        empresaId,
                        empleadoId,
                        activo,
                        filtro);

                string nombreArchivo =
                    $"SeguridadSocial_{DateTime.Now:dd-MM-yyyy_HH-mm}.xlsx";

                return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
    }
    } 
}