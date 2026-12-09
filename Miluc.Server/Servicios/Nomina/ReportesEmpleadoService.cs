namespace Miluc.Server.Servicios.Nomina;

using Microsoft.EntityFrameworkCore;
using Miluc.Server.Data;
using Miluc.Server.Interfaces.Nomina;
using Miluc.Server.Models.Nomina;
using Miluc.Shared.DTOs.Nomina.ReportesRrhhDto;
using MiniExcelLibs;
using System.Threading.Tasks.Dataflow;

public class ReportesEmpleadoService(NominaDbContext _context, MilucDbContext _milucContext) : IReportesRrhh
{


    public async Task<Stream> ExportarEmpleadosAsync(int? empresaId = null, bool? Activo = null, string? filtro = null)
    {
        try
        {
            var consulta =
                from t1 in _context.Empleado.AsNoTracking()
                join t2 in _context.Empresa.AsNoTracking()
                    on t1.EmpresaId equals t2.EmpresaId
                join t3 in _context.EstadoCivil.AsNoTracking()
                    on t1.EstadoCivilId equals t3.EstadoCivilId
                join t4 in _context.TipoDocumento.AsNoTracking()
                    on t1.TipoDocumentoId equals t4.TipoDocumentoId
                join t5 in _context.Municipio.AsNoTracking()
                    on t1.CodigoMunicipio equals t5.Codigo


                where (!empresaId.HasValue || t1.EmpresaId == empresaId)
                   && (!Activo.HasValue || t1.Activo == Activo.Value)
                   && (string.IsNullOrEmpty(filtro) || t1.PrimerNombre.Contains(filtro) || t1.PrimerApellido.Contains(filtro))

                orderby t2.NombreEmpresa,
                        t1.PrimerNombre,
                        t1.PrimerApellido

                select new EmpleadoReporteDto
                {

                    NombreTipoDocumento = t4.Nombre,
                    Documento = t1.Documento,
                    Nombres = t1.PrimerNombre + " " + (t1.SegundoNombre ?? ""),
                    Apellidos = t1.PrimerApellido + " " + (t1.SegundoApellido ?? ""),
                    FechaNacimiento = t1.FechaNacimiento,
                    Edad = (DateTime.Today.Year - t1.FechaNacimiento.Year - (t1.FechaNacimiento.Date > DateTime.Today.AddYears(-(DateTime.Today.Year - t1.FechaNacimiento.Year)) ? 1 : 0)).ToString(),
                    FechaExpedicionDoc = t1.FechaExpedicionDoc,
                    EstadoCivilNombre = t3.Nombre,
                    Celular = t1.Celular,
                    CelularAlterno = string.IsNullOrWhiteSpace(t1.CelularAlterno) ? "No registrado" : t1.CelularAlterno,
                    CorreoElectronico = t1.CorreoElectronico,
                    Direccion = t1.Direccion,
                    Barrio = t1.Barrio,
                    Activo = t1.Activo ? "Sí" : "No",
                    AceptaTratamientoDatos = t1.AceptaTratamientoDatos ? "Sí" : "No",
                    NombreMunicipio = t5.Nombre,
                    NombreEmpresa = t2.NombreEmpresa



                };
            var empleados = await consulta.ToListAsync();

            if (!empleados.Any())
            {
                var empresaNombre = empresaId.HasValue
                    ? await _context.Empresa
                        .AsNoTracking()
                        .Where(x => x.EmpresaId == empresaId.Value)
                        .Select(x => x.NombreEmpresa)
                        .FirstOrDefaultAsync()
                    : null;

                

                if (empresaId.HasValue && Activo == true)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene empleados activos registrados.");
                }

                if (empresaId.HasValue && Activo == false)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene empleados inactivos registrados.");
                }

                if (empresaId.HasValue)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene empleados registrados.");
                }

                if (Activo == true)
                {
                    throw new Exception(
                        "No existen empleados activos para exportar.");
                }

                if (Activo == false)
                {
                    throw new Exception(
                        "No existen empleados inactivos para exportar.");
                }

                throw new Exception(
                    "No existen empleados registrados para exportar.");
            }

            Stream stream = new MemoryStream();

            await MiniExcel.SaveAsAsync(stream,
                empleados,
                printHeader: true,
                sheetName: "Empleados",
                excelType: ExcelType.XLSX);

            stream.Position = 0;

            return stream;
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"Error exportando empleados: {ex.Message}");
        }
    }
    public async Task<Stream> DescargarInfoFamiliarAsync(int? empresaId = null, int? empleadoId = null, bool? activo = null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null)
    {
        try
        {
            if (empresaId.HasValue && empleadoId.HasValue)
            {
                bool pertenece = await _context.Empleado
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.EmpleadoId == empleadoId.Value &&
                        x.EmpresaId == empresaId.Value);

                if (!pertenece)
                {
                    throw new Exception(
                        "El empleado no pertenece a la empresa seleccionada.");
                }
            }
            var consulta =
                from t1 in _context.Empleado.AsNoTracking()
                join t2 in _context.InformacionFamiliar.AsNoTracking()
                    on t1.EmpleadoId equals t2.EmpleadoId
                join t3tmp in _context.Parentesco.AsNoTracking()
                    on t2.ParentescoId equals t3tmp.ParentescoId into parentescos
                join t3 in _context.TipoDocumento.AsNoTracking()
                    on t1.TipoDocumentoId equals t3.TipoDocumentoId

                from t4 in parentescos.DefaultIfEmpty()
                    // left join contratos laborales y centro de costos para obtener la información del contrato
                join t5Temp in _context.ContratoLaboral.AsNoTracking()
                on t1.EmpleadoId equals t5Temp.EmpleadoId into contratos
                from t5 in contratos.DefaultIfEmpty()

                join t6Temp in _context.CentroCostos.AsNoTracking()
                    on t5.CentroCostoId equals t6Temp.CentroCostoId into centrosCostos
                from t6 in centrosCostos.DefaultIfEmpty()

                join t7Temp in _context.ContratoLaboralDetalle.AsNoTracking()
                    on t5.ContratoLaboralId equals t7Temp.ContratoLaboralId into contratosDetalle
                from t7 in contratosDetalle.DefaultIfEmpty()



                where
                (!empresaId.HasValue || t1.EmpresaId == empresaId.Value)
                &&
                (!empleadoId.HasValue || t1.EmpleadoId == empleadoId.Value)
                &&
                (!activo.HasValue || t1.Activo == activo.Value)
                 &&
                (!fechaInicioDesde.HasValue || (t7 != null && t7.FechaInicio >= fechaInicioDesde.Value))
                &&
                (!fechaInicioHasta.HasValue || (t7 != null && t7.FechaInicio <= fechaInicioHasta.Value))



                select new ReporteInfoFamiliarDto

                {
                    TipoDocumentoEmpleado = t3.Nombre,
                    DocumentoEmpleado = t1.Documento,
                    NombresEmpleado = t1.PrimerNombre + " " + (t1.SegundoNombre ?? ""),
                    ApellidosEmpleado = t1.PrimerApellido + " " + (t1.SegundoApellido ?? ""),
                    CorreoEmpleado = t1.CorreoElectronico,
                    DireccionEmpleado = t1.Direccion,
                    Empresa = t1.Empresa.NombreEmpresa,
                    CentroCosto = t6 != null ? t6.Nombre : "No registra",
                    FechaInicioContrato = t7 != null ? t7.FechaInicio.ToString("dd/MM/yyyy") : "No registra",



                    FechaNacimientoFamiliar = t2.FechaNacimiento,


                    NombresFamiliar = t2.NombreCompleto,
                    DocumentoFamiliar = t2.Documento,
                    Parentesco = t4 != null ? t4.NombreParentesco : "",

                    EdadFamiliar = DateTime.Today.Year - t2.FechaNacimiento.Year - (t2.FechaNacimiento.Date > DateTime.Today.AddYears(-(DateTime.Today.Year - t2.FechaNacimiento.Year)) ? 1 : 0)
                };
            var familiares = await consulta.ToListAsync();

            var totalRegistros = familiares.Count;

            var totalEmpleados = familiares
                .Select(x => x.DocumentoEmpleado)
                .Distinct()
                .Count();


            //var familiares = await consulta.ToListAsync();

            if (!familiares.Any())
            {
                if (empresaId.HasValue)
                {
                    var empresa = await _context.Empresa
                        .AsNoTracking()
                        .Where(x => x.EmpresaId == empresaId.Value)
                        .Select(x => x.NombreEmpresa)
                        .FirstOrDefaultAsync();

                    throw new Exception(
                        $"La empresa '{empresa}' no tiene información familiar registrada.");
                }

                throw new Exception(
                    "No existe información familiar registrada para exportar.");
            }
            Stream stream = new MemoryStream();

            await MiniExcel.SaveAsAsync(
                stream,
                familiares,
                printHeader: true,
                sheetName: "Información Familiar",
                excelType: ExcelType.XLSX);

            stream.Position = 0;

            return stream;
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"Error exportando información familiar: {ex.Message}");
        }
    }

    public async Task<Stream> ExportarContratos(int? empresaId = null,int? empleadoId = null, bool? empleadoctivo = null, bool? contratoActivo = null, DateTime? fechaInicioDesde = null, DateTime? fechaInicioHasta = null, string? filtro = null)
    {
        try
        {
            if (empresaId.HasValue && empleadoId.HasValue)
            {
                bool pertenece = await _context.Empleado
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.EmpleadoId == empleadoId.Value &&
                        x.EmpresaId == empresaId.Value);

                if (!pertenece)
                {
                    throw new Exception(
                        "El empleado no pertenece a la empresa seleccionada.");
                }
            }
            var consulta =
                from t1 in _context.Empleado.AsNoTracking()
                join t2 in _context.Empresa.AsNoTracking()
                    on t1.EmpresaId equals t2.EmpresaId
                join t3 in _context.ContratoLaboral.AsNoTracking()
                    on t1.EmpleadoId equals t3.EmpleadoId
                join t4 in _context.TipoContrato.AsNoTracking()
                    on t3.TipoContratoId equals t4.TipoContratoId
                join t5 in _context.ContratoLaboralDetalle.AsNoTracking()
                    on t3.ContratoLaboralId equals t5.ContratoLaboralId
                join t6 in _context.Cargos.AsNoTracking()
                    on t5.CargoId equals t6.CargoId
                join t7 in _context.TipoDocumento.AsNoTracking()
                    on t1.TipoDocumentoId equals t7.TipoDocumentoId
                join t8 in _context.CentroCostos.AsNoTracking()
                    on t3.CentroCostoId equals t8.CentroCostoId
                where
                    (!empresaId.HasValue || t1.EmpresaId == empresaId.Value)
                    && (!empleadoId.HasValue || t1.EmpleadoId == empleadoId.Value)
                    && (!empleadoctivo.HasValue || t1.Activo == empleadoctivo.Value)
                    && (!contratoActivo.HasValue || t3.Activo == contratoActivo.Value)
                    && (!fechaInicioDesde.HasValue || t5.FechaInicio >= fechaInicioDesde.Value)
                    && (!fechaInicioHasta.HasValue || t5.FechaInicio <= fechaInicioHasta.Value)
                orderby t2.NombreEmpresa,
                        t1.PrimerNombre,
                        t1.PrimerApellido
                select new ReporteContratacionDto
                {
                    NombreTipoDocumento = t7.Nombre,
                    Documento = t1.Documento,
                    Nombres = t1.PrimerNombre + " " + (t1.SegundoNombre ?? ""),
                    Apellidos = t1.PrimerApellido + " " + (t1.SegundoApellido ?? ""),
                    CorreoElectronico = string.IsNullOrWhiteSpace(t1.CorreoElectronico)? "No registrado": t1.CorreoElectronico,
                    Direccion = string.IsNullOrWhiteSpace(t1.Direccion)? "No registrado": t1.Direccion,
                    NombreEmpresa = t2.NombreEmpresa,
                    TipoContrato = t4.NombreContrato,
                    CentroCosto = t8.Nombre,
                    NombreCargo = t6.CargoNombre,
                    Salario = "$" + string.Format("{0:N0}", t5.Salario),
                    FechaInicioContrato = t5.FechaInicio,
                    FechaFinContrato = t5.FechaTerminacion.HasValue  ? t5.FechaTerminacion.Value.ToString("dd/MM/yyyy"): "No registra",
                    Edad = (DateTime.Today.Year- t1.FechaNacimiento.Year- (t1.FechaNacimiento.Date >DateTime.Today.AddYears(-(DateTime.Today.Year - t1.FechaNacimiento.Year))? 1 : 0)).ToString(),
                    Activo = t1.Activo ? "Sí" : "No"
                };

            var contratos = await consulta.ToListAsync();

            if (!contratos.Any())
            {
                string? empresaNombre = null;
                string? empleadoNombre = null;

                if (empresaId.HasValue)
                {
                    empresaNombre = await _context.Empresa
                        .AsNoTracking()
                        .Where(x => x.EmpresaId == empresaId.Value)
                        .Select(x => x.NombreEmpresa)
                        .FirstOrDefaultAsync();
                }

                if (empleadoId.HasValue)
                {
                    empleadoNombre = await _context.Empleado
                        .AsNoTracking()
                        .Where(x => x.EmpleadoId == empleadoId.Value)
                        .Select(x => x.PrimerNombre + " " + x.PrimerApellido)
                        .FirstOrDefaultAsync();
                }
                if (empresaId.HasValue && empleadoId.HasValue)
                {
                    throw new Exception(
                        $"El empleado '{empleadoNombre}' de la empresa '{empresaNombre}' no tiene contratos registrados con los filtros seleccionados.");
                }
                if (empresaId.HasValue)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene contratos registrados con los filtros seleccionados.");
                }

                if (empleadoId.HasValue)
                {
                    throw new Exception(
                        $"El empleado '{empleadoNombre}' no tiene contratos registrados con los filtros seleccionados.");
                }

                throw new Exception(
                    "No existen contratos registrados con los filtros seleccionados.");
            }

            Stream stream = new MemoryStream();

            await MiniExcel.SaveAsAsync(
                stream,
                contratos,
                printHeader: true,
                sheetName: "Contratos",
                excelType: ExcelType.XLSX);

            stream.Position = 0;

            return stream;
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"Error exportando contratos: {ex.Message}");
        }
    }

    public async Task<Stream> ExportarEsquemaVacunacion(int? empresaId = null, int? empleadoId = null, bool? activo = null, bool? vacunaActiva = null, DateTime? fechaVacuna = null, string? filtro = null)
    {
        try
        {
            if (empresaId.HasValue && empleadoId.HasValue)
            {
                bool pertenece = await _context.Empleado
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.EmpleadoId == empleadoId.Value &&
                        x.EmpresaId == empresaId.Value);

                if (!pertenece)
                {
                    throw new Exception(
                        "El empleado no pertenece a la empresa seleccionada.");
                }
            }
            var consulta =
            from t1 in _context.Empleado.AsNoTracking()
            join t2 in _context.TipoDocumento.AsNoTracking()
                on t1.TipoDocumentoId equals t2.TipoDocumentoId
            join t3 in _context.Empresa.AsNoTracking()
                on t1.EmpresaId equals t3.EmpresaId
            join t4 in _context.EsquemaVacunacion.AsNoTracking()
                on t1.EmpleadoId equals t4.EmpleadoId
            join t5 in _context.Vacunas.AsNoTracking()
                on t4.VacunaId equals t5.VacunaId
            where
                (!empresaId.HasValue || t1.EmpresaId == empresaId.Value)
                && (!empleadoId.HasValue || t1.EmpleadoId == empleadoId.Value)
                && (!activo.HasValue || t1.Activo == activo.Value)
                && (!vacunaActiva.HasValue || t4.Activo == vacunaActiva.Value)
                && (!fechaVacuna.HasValue || t4.FechaVacuna == fechaVacuna.Value)

            select new ReporteEsquemaVacunacinDto
            {
                TipoDocumentoEmpleado = t2.Nombre,
                DocumentoEmpleado = t1.Documento,
                ApellidosEmpleado = t1.PrimerApellido + " " + (t1.SegundoApellido ?? ""),
                NombresEmpleado = t1.PrimerNombre + " " + (t1.SegundoNombre ?? ""),
                CorreoEmpleado = string.IsNullOrWhiteSpace(t1.CorreoElectronico) ? "No registrado" : t1.CorreoElectronico,
                CelularEmpleado = string.IsNullOrWhiteSpace(t1.Celular) ? "No registrado" : t1.Celular,
                Empresa = t3.NombreEmpresa,
                NombreVacuna = t5.VacunaName,
                FechaAplicacion = t4.FechaVacuna.ToString("dd/MM/yyyy"),
                VaunaActiva = t4.Activo ? "Sí" : "No",
                EpleadoActivo = t1.Activo ? "Sí" : "No"
            };
            var esquemaVacunacion = await consulta.ToListAsync();

            if (!esquemaVacunacion.Any())
            {
                var empresaNombre = empresaId.HasValue
                    ? await _context.Empresa
                        .AsNoTracking()
                        .Where(x => x.EmpresaId == empresaId.Value)
                        .Select(x => x.NombreEmpresa)
                        .FirstOrDefaultAsync()
                    : null;
                if (empleadoId.HasValue)
                {
                    var empleadoNombre = await _context.Empleado
                        .AsNoTracking()
                        .Where(x => x.EmpleadoId == empleadoId.Value)
                        .Select(x => x.PrimerNombre + " " + x.PrimerApellido)
                        .FirstOrDefaultAsync();

                    throw new Exception(
                        $"El empleado '{empleadoNombre}' no tiene esquemas de vacunación registrados.");
                }
                if (empresaId.HasValue && activo == true)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene esquemas de vacunación asociados a empleados activos.");
                }

                if (empresaId.HasValue && activo == false)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene esquemas de vacunación asociados a empleados inactivos.");
                }

                if (empresaId.HasValue && vacunaActiva == true)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene esquemas de vacunación activos registrados.");
                }

                if (empresaId.HasValue && vacunaActiva == false)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene esquemas de vacunación inactivos registrados.");
                }

                if (empresaId.HasValue)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene esquemas de vacunación registrados.");
                }

                throw new Exception(
                    "No existen esquemas de vacunación registrados para exportar.");
            }

            // AQUÍ VA LA EXPORTACIÓN
            Stream stream = new MemoryStream();

            await MiniExcel.SaveAsAsync(
                stream,
                esquemaVacunacion,
                printHeader: true,
                sheetName: "Esquema de Vacunación",
                excelType: ExcelType.XLSX);

            stream.Position = 0;

            return stream;
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"Error exportando esquema de vacunación: {ex.Message}");
        }
    }

    public async Task<Stream> ExportarSeguridadSocial(int? empresaId = null, int? empleadoId = null, bool? activo = null, string? filtro = null)
    {
        try
        {
            if (empresaId.HasValue && empleadoId.HasValue)
            {
                bool pertenece = await _context.Empleado
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.EmpleadoId == empleadoId.Value &&
                        x.EmpresaId == empresaId.Value);

                if (!pertenece)
                {
                    throw new Exception(
                        "El empleado no pertenece a la empresa seleccionada.");
                }
            }
            var consulta =
                from t1 in _context.Empleado.AsNoTracking()
                join t2 in _context.Empresa.AsNoTracking()
                    on t1.EmpresaId equals t2.EmpresaId               
                join t3 in _context.TipoDocumento.AsNoTracking()
                    on t1.TipoDocumentoId equals t3.TipoDocumentoId
                
                join t4 in _context.AfiliacionSeguridadSocial on t1.EmpleadoId equals t4.EmpleadoId into g4
                from t4 in g4.DefaultIfEmpty()

                join t5 in _context.Arl on t4.ArlId equals t5.ArlId into g5
                from t5 in g5.DefaultIfEmpty()

                join t6 in _context.Eps on t4.EpsId equals t6.EpsId into g6
                from t6 in g6.DefaultIfEmpty()

                join t7 in _context.Afp on t4.AfpId equals t7.AfpId into g7
                from t7 in g7.DefaultIfEmpty()

                join t8 in _context.CajaCompensacion on t4.CajaCompensacionId equals t8.CajaCompensacionId into g8
                from t8 in g8.DefaultIfEmpty()
                where
                     (!empresaId.HasValue || t1.EmpresaId == empresaId.Value)
                     && (!empleadoId.HasValue || t1.EmpleadoId == empleadoId.Value)
                     && (!activo.HasValue || t1.Activo == activo.Value)
                     && (string.IsNullOrEmpty(filtro) || t1.PrimerNombre.Contains(filtro) || t1.PrimerApellido.Contains(filtro))
                select new ReporteSeguridadSocialDto
                {
                    TipoDocumento = t3.Nombre,
                    DocumentoEmpleado = t1.Documento,
                    ApellidosEmpleado = t1.PrimerApellido + " " + (t1.SegundoApellido ?? ""),
                    NombresEmpleado = t1.PrimerNombre + " " + (t1.SegundoNombre ?? ""),
                    Empresa = t2.NombreEmpresa,
                    Arl = t5.Nombre ?? "Sin arl",
                    Eps = t6.Nombre ?? "Sin eps",
                    Afp = t7.Nombre ?? "Sin afp",
                    CajaCompensacion = t8.Nombre ?? "Sin caja de compensación",
                    Activo = t1.Activo ? "Sí" : "No"


                };




            var seguridadSocial = await consulta.ToListAsync();

            if (!seguridadSocial.Any())
            {
                var empresaNombre = empresaId.HasValue
                    ? await _context.Empresa
                        .AsNoTracking()
                        .Where(x => x.EmpresaId == empresaId.Value)
                        .Select(x => x.NombreEmpresa)
                        .FirstOrDefaultAsync()
                    : null;
                if (empleadoId.HasValue)
                {
                    var empleadoNombre = await _context.Empleado
                        .AsNoTracking()
                        .Where(x => x.EmpleadoId == empleadoId.Value)
                        .Select(x => x.PrimerNombre + " " + x.PrimerApellido)
                        .FirstOrDefaultAsync();
                    throw new Exception(
                        $"El empleado '{empleadoNombre}' no tiene información de seguridad social registrada.");
                }
                if (empresaId.HasValue && activo == true)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene empleados activos con información de seguridad social registrada.");
                }
                if (empresaId.HasValue && activo == false)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene empleados inactivos con información de seguridad social registrada.");
                }
                if (empresaId.HasValue)
                {
                    throw new Exception(
                        $"La empresa '{empresaNombre}' no tiene empleados con información de seguridad social registrada.");
                }
                throw new Exception(
                    "No existen empleados con información de seguridad social registrada para exportar.");
            }
            // AQUÍ VA LA EXPORTACIÓN
            Stream stream = new MemoryStream();

            await MiniExcel.SaveAsAsync(
                stream,
                seguridadSocial,
                printHeader: true,
                sheetName: "Seguridad Social",
                excelType: ExcelType.XLSX);

            stream.Position = 0;

            return stream;
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"Error exportando seguridad social: {ex.Message}");
        }
    }
}









