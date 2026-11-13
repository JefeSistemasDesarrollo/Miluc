using Microsoft.EntityFrameworkCore;
using Miluc.Server.Data;
using Miluc.Server.Interfaces.Nomina;
using Miluc.Server.Models.Nomina;
using Miluc.Shared.DTOs.Nomina.ReportesRrhhDto;
using MimeKit.Cryptography;
using MiniExcelLibs;

namespace Miluc.Server.Servicios.Nomina
{
    public class ReportesMatrizService(NominaDbContext _context) : IReportesMatrizService
    {


        public async Task<Stream> ExportarReporteGeneralMatrizAsync(int? empresaId = null, int? empleadoId = null)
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
                    join t2 in _context.Empresa.AsNoTracking() on t1.EmpresaId equals t2.EmpresaId
                    join t3 in _context.MatrizSociodemografica.AsNoTracking() on t1.EmpleadoId equals t3.EmpleadoId
                    join t4 in _context.Nacionalidad.AsNoTracking() on t3.NacionalidadId equals t4.NacionalidadId
                    join t5 in _context.Genero.AsNoTracking() on t3.GeneroId equals t5.GeneroId
                    join t6 in _context.Pais.AsNoTracking() on t3.PaisNacimientoId equals t6.PaisId
                    join t7 in _context.CondicionMedicaDetalle.AsNoTracking() on t3.MatrizSociodemograficaId equals t7.MatrizSociodemograficaId
                    join t8 in _context.CondicionMedica.AsNoTracking() on t7.CondicionMedicaId equals t8.CondicionMedicaId
                    join t9 in _context.Deporte.AsNoTracking() on t3.DeporteId equals t9.DeporteId
                    join t10 in _context.MedioTransportes.AsNoTracking() on t3.MedioTransporteId equals t10.MedioTransporteId
                    join t11 in _context.ClaseVivienda.AsNoTracking() on t3.ClaseDeViviendaId equals t11.ClaseViviendaId
                    join t12 in _context.TipoVivienda.AsNoTracking() on t3.TipoViviendaId equals t12.TipoViviendaId
                    join t13 in _context.NivelAcademico.AsNoTracking() on t3.NivelAcademicoId equals t13.NivelAcademicoId
                    join t14 in _context.TipoDocumento.AsNoTracking() on t1.TipoDocumentoId equals t14.TipoDocumentoId


                    where
                        (!empresaId.HasValue || t1.EmpresaId == empresaId.Value)
                        && (!empleadoId.HasValue || t1.EmpleadoId == empleadoId.Value)
                    orderby t1.PrimerApellido, t1.PrimerNombre, t2.NombreEmpresa

                    select new ReporteGeneralMatriz
                    {
                        NombreTipoDocumento = t14.Nombre,
                        Documento = t1.Documento,
                        Apellidos = $"{t1.PrimerApellido} {t1.SegundoApellido}".Trim(),
                        Nombres = $"{t1.PrimerNombre} {t1.SegundoNombre}".Trim(),
                        Edad = t3.Edad,
                        Genero = t5.Nombre,
                        NacionalidadNombre = t4.NacionalidadNombre,
                        Pais = t6.pais,
                        NombreCondicionMedica = t8.Nombre,
                        NombreDeporte = t9.Nombre,
                        Hobbies = t3.Hobbies,
                        Fuma = t3.Fuma ? "Sí" : "No",
                        FumaVecesAlMes = t3.FumaVecesAlMes.ToString(),
                        Alcohol = t3.Alcohol ? "Sí" : "No",
                        BebeVecesAlAño = t3.BebeVecesAlAño.ToString(),
                        NombreMedioTransporte = t10.Nombre,
                        NombreClaseVivienda = t11.Nombre,
                        NombreTipoVivienda = t12.Nombre,
                        NombreNivelEducativo = t13.Nombre,
                        EntidadEducativa = t3.EntidadEducativa,
                        TituloObtenido = t3.TituloObtenido,
                        FechaGraduacion = t3.AñoFinalizacionEducacion.ToString(),
                        UltimaEmpresaTrabajo = t3.UltimaEmpresaTrabajo,
                        CargoDesempeñado = t3.CargoDesempeñado,
                        FechaUltimoEmpleo = t3.FechaUltimoEmpleo.HasValue ? t3.FechaUltimoEmpleo.Value.ToString("dd/MM/yyyy") : "No registra",
                        UltimoSalario = t3.UltimoSalario,
                        PersonaEnCasoDeEmergencia = t3.PersonaEnCasoDeEmergencia,
                        TelefonoEmergencia = t3.TelefonoEmergencia,
                        DireccionPersonaEmergencia = t3.DireccionPersonaEmergencia,

                    };
                var mariz = await consulta.ToListAsync();

                if (!mariz.Any())
                {
                    var matrizNombre = empresaId.HasValue
                        ? await _context.Empresa.AsNoTracking()
                            .Where(e => e.EmpresaId == empresaId.Value)
                            .Select(e => e.NombreEmpresa)
                            .FirstOrDefaultAsync()
                        : null;

                    if (empresaId.HasValue)
                    {
                        throw new Exception(
                            $"La empresa '{matrizNombre}' no tiene registros de matriz sociodemográfica.");
                    }

                    throw new Exception(
                        "No existen registros de matriz sociodemográfica para exportar.");
                }

                Stream stream = new MemoryStream();

                await MiniExcel.SaveAsAsync(
                    stream,
                    mariz,
                    printHeader: true,
                    sheetName: "Matriz",
                    excelType: ExcelType.XLSX);

                stream.Position = 0;

                return stream;
            }



            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el reporte general de matriz: {ex.Message}");
            }


        }
        public async Task<Stream> ExportarSaludEstiloVidaAsync(int? empresaId = null, int? empleadoId = null)
        {
            try
            {
                var consulta =
                    from t1 in _context.Empleado.AsNoTracking()
                    join t2 in _context.Empresa.AsNoTracking() on t1.EmpresaId equals t2.EmpresaId
                    join t3 in _context.MatrizSociodemografica.AsNoTracking() on t1.EmpleadoId equals t3.EmpleadoId
                    join t4 in _context.Deporte.AsNoTracking() on t3.DeporteId equals t4.DeporteId
                    join t5 in _context.Nacionalidad.AsNoTracking() on t3.NacionalidadId equals t5.NacionalidadId
                    join t6 in _context.Pais.AsNoTracking() on t3.PaisNacimientoId equals t6.PaisId
                    join t7 in _context.CondicionMedicaDetalle.AsNoTracking() on t3.MatrizSociodemograficaId equals t7.MatrizSociodemograficaId
                    join t8 in _context.CondicionMedica.AsNoTracking() on t7.CondicionMedicaId equals t8.CondicionMedicaId
                    join t9 in _context.TipoDocumento.AsNoTracking() on t1.TipoDocumentoId equals t9.TipoDocumentoId
                    join t10 in _context.Genero.AsNoTracking() on t3.GeneroId equals t10.GeneroId


                    where
                        (!empresaId.HasValue || t1.EmpresaId == empresaId.Value)
                        && (!empleadoId.HasValue || t1.EmpleadoId == empleadoId.Value)
                    orderby t1.PrimerApellido, t1.PrimerNombre, t2.NombreEmpresa
                    select new ReporteSaludEstiloVidaDto

                    {
                        NombreTipoDocumento = t9.Nombre,
                        Documento = t1.Documento,
                        Apellidos = $"{t1.PrimerApellido} {t1.SegundoApellido}".Trim(),
                        Nombres = $"{t1.PrimerNombre} {t1.SegundoNombre}".Trim(),
                        correoElectronico = t1.CorreoElectronico,
                        telefono = t1.Celular,
                        Edad = t3.Edad,
                        Genero = t10.Nombre,
                        NacionalidadNombre = t5.NacionalidadNombre,
                        Pais = t6.pais,
                        NombreCondicionMedica = t8.Nombre,
                        Fuma = t3.Fuma ? "Sí" : "No",
                        FumaVecesAlMes = t3.FumaVecesAlMes.ToString(),
                        Alcohol = t3.Alcohol ? "Sí" : "No",
                        BebeVecesAlAño = t3.BebeVecesAlAño.ToString(),
                        Hobbies = t3.Hobbies,
                        NombreDeporte = t4.Nombre
                    };
                var saludEstiloVidaDtos = await consulta.ToListAsync();

                if (!saludEstiloVidaDtos.Any())
                {
                    var viviendaTransporteDtos = empresaId.HasValue
                        ? await _context    .Empresa.AsNoTracking()
                            .Where(e => e.EmpresaId == empresaId.Value)
                            .Select(e => e.NombreEmpresa)
                            .FirstOrDefaultAsync()
                        : null;

                    if (empresaId.HasValue)
                    {
                        throw new Exception(
                            $"La empresa '{viviendaTransporteDtos}' no tiene registros de vivienda y transporte.");
                    }

                    throw new Exception(
                        "No existen registros de vivienda y transporte para exportar.");
                }

                Stream stream = new MemoryStream();

                await MiniExcel.SaveAsAsync(
                    stream,
                    saludEstiloVidaDtos,
                    printHeader: true,
                    sheetName: "viviendaTransporte",
                    excelType: ExcelType.XLSX);

                stream.Position = 0;

                return stream;
            }



            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el reporte general de vivienda y transporte: {ex.Message}");
            }

        }



        public async Task<Stream> ExportarViviendaTransporteAsync(int? empresaId = null, int? empleadoId = null)
        {
            try
            {
                var consulta =
                    from t1 in _context.Empleado.AsNoTracking()
                    join t2 in _context.Empresa.AsNoTracking() on t1.EmpresaId equals t2.EmpresaId
                    join t3 in _context.MatrizSociodemografica.AsNoTracking() on t1.EmpleadoId equals t3.EmpleadoId
                    join t4 in _context.MedioTransportes.AsNoTracking() on t3.MedioTransporteId equals t4.MedioTransporteId
                    join t5 in _context.ClaseVivienda.AsNoTracking() on t3.ClaseDeViviendaId equals t5.ClaseViviendaId
                    join t6 in _context.TipoVivienda.AsNoTracking() on t3.TipoViviendaId equals t6.TipoViviendaId
                    join t7 in _context.TipoDocumento.AsNoTracking() on t1.TipoDocumentoId equals t7.TipoDocumentoId
                    where
                        (!empresaId.HasValue || t1.EmpresaId == empresaId.Value)
                        && (!empleadoId.HasValue || t1.EmpleadoId == empleadoId.Value)
                    orderby t1.PrimerApellido, t1.PrimerNombre, t2.NombreEmpresa
                    select new ReporteViviendaTransporteDto
                    {
                        NombreTipoDocumento = t7.Nombre,
                        Documento = t1.Documento,
                        Apellidos = $"{t1.PrimerApellido} {t1.SegundoApellido}".Trim(),
                        Nombres = $"{t1.PrimerNombre} {t1.SegundoNombre}".Trim(),
                        CorreoElectronico = t1.CorreoElectronico,
                        Telefono = t1.Celular,
                        NombreCondicionVivienda = t4.Nombre,
                        MedioTransporte = t5.Nombre,
                        NombreTipoVivienda = t6.Nombre
                    };
                var viviendaTransporteDtos = await consulta.ToListAsync();
                if (!viviendaTransporteDtos.Any())
                {
                    var matrizNombre = empresaId.HasValue
                        ? await _context.Empresa.AsNoTracking()
                            .Where(e => e.EmpresaId == empresaId.Value)
                            .Select(e => e.NombreEmpresa)
                            .FirstOrDefaultAsync()
                        : null;

                    if (empresaId.HasValue)
                    {
                        throw new Exception(
                            $"La empresa '{viviendaTransporteDtos}' no tiene registros de vivienda y transporte.");
                    }

                    throw new Exception(
                        "No existen registros de vivienda y transporte para exportar.");
                }

                Stream stream = new MemoryStream();

                await MiniExcel.SaveAsAsync(
                    stream,
                    viviendaTransporteDtos,
                    printHeader: true,
                    sheetName: "Matriz",
                    excelType: ExcelType.XLSX);

                stream.Position = 0;

                return stream;
            }



            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el reporte general de vivienda y transporte: {ex.Message}");
            }

        }

        public async Task<Stream> ExportarFormacionAcademicaAsync(int? empresaId = null, int? empleadoId = null)
        {
            try
            {
                var consulta =
                    from t1 in _context.Empleado.AsNoTracking()
                    join t2 in _context.Empresa.AsNoTracking() on t1.EmpresaId equals t2.EmpresaId
                    join t3 in _context.MatrizSociodemografica.AsNoTracking() on t1.EmpleadoId equals t3.EmpleadoId
                    join t4 in _context.NivelAcademico.AsNoTracking() on t3.NivelAcademicoId equals t4.NivelAcademicoId
                    join t5 in _context.TipoDocumento.AsNoTracking() on t1.TipoDocumentoId equals t5.TipoDocumentoId
                    where
                        (!empresaId.HasValue || t1.EmpresaId == empresaId.Value)
                        && (!empleadoId.HasValue || t1.EmpleadoId == empleadoId.Value)
                    orderby t1.PrimerApellido, t1.PrimerNombre, t2.NombreEmpresa
                    select new ReporteInformacionAcademica
                    {
                        NombreTipoDocumento = t5.Nombre,
                        NumeroDocumento = t1.Documento,
                        Apellidos = $"{t1.PrimerApellido} {t1.SegundoApellido}".Trim(),
                        Nombres = $"{t1.PrimerNombre} {t1.SegundoNombre}".Trim(),
                        CorreoElectronico = t1.CorreoElectronico,
                        Celular = t1.Celular,
                        NombreNivelAcademico = t4.Nombre,
                        NombreInstitucion = t3.EntidadEducativa,
                        NombreTitulo = t3.TituloObtenido,
                        FechaGraduacion = Convert.ToDateTime(t3.AñoFinalizacionEducacion).ToString("dd/MM/yyyy"),
                    };
                var formacionAcademicaDtos = await consulta.ToListAsync();
                if (!formacionAcademicaDtos.Any())
                {
                    var matrizNombre = empresaId.HasValue
                        ? await _context.Empresa.AsNoTracking()
                            .Where(e => e.EmpresaId == empresaId.Value)
                            .Select(e => e.NombreEmpresa)
                            .FirstOrDefaultAsync()
                        : null;
                    if (empresaId.HasValue)
                    {
                        throw new Exception(
                            $"La empresa '{matrizNombre}' no tiene registros de formación académica.");
                    }
                    throw new Exception(
                        "No existen registros de formación académica para exportar.");
                }
                Stream stream = new MemoryStream();
                await MiniExcel.SaveAsAsync(
                    stream,
                    formacionAcademicaDtos,
                    printHeader: true,
                    sheetName: "Matriz",
                    excelType: ExcelType.XLSX);

                stream.Position = 0;

                return stream;
            }



            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el reporte general de formación académica: {ex.Message}");
            }

        }

        public async Task<Stream> ExportarExperienciaLaboralAsync(int? empresaId = null, int? empleadoId = null)
        {
            try
            {
                var consulta =
                    from t1 in _context.Empleado.AsNoTracking()
                    join t2 in _context.Empresa.AsNoTracking() on t1.EmpresaId equals t2.EmpresaId
                    join t3 in _context.MatrizSociodemografica.AsNoTracking() on t1.EmpleadoId equals t3.EmpleadoId
                    join t4 in _context.TipoDocumento.AsNoTracking() on t1.TipoDocumentoId equals t4.TipoDocumentoId
                    where
                        (!empresaId.HasValue || t1.EmpresaId == empresaId.Value)
                        && (!empleadoId.HasValue || t1.EmpleadoId == empleadoId.Value)
                    orderby t1.PrimerApellido, t1.PrimerNombre, t2.NombreEmpresa
                    select new ReporteExperienciaLaboralDto
                    {
                        NombreTipoDocumento = t4.Nombre,
                        NumeroDocumento = t1.Documento,
                        Apellidos = $"{t1.PrimerApellido} {t1.SegundoApellido}".Trim(),
                        Nombres = $"{t1.PrimerNombre} {t1.SegundoNombre}".Trim(),
                        CorreoElectronico = t1.CorreoElectronico,
                        Celular = t1.Celular,
                        NombreEmpresa = t3.UltimaEmpresaTrabajo,
                        NombreCargo = t3.CargoDesempeñado,
                        FechaRetiro = Convert.ToDateTime(t3.FechaUltimoEmpleo).ToString("dd/MM/yyyy"),
                        UltimoSalario = t3.UltimoSalario,
                    };
                var experienciaLaboralDtos = await consulta.ToListAsync();
                if (!experienciaLaboralDtos.Any())
                {
                    var matrizNombre = empresaId.HasValue
                        ? await _context.Empresa.AsNoTracking()
                            .Where(e => e.EmpresaId == empresaId.Value)
                            .Select(e => e.NombreEmpresa)
                            .FirstOrDefaultAsync()
                        : null;
                    if (empresaId.HasValue)
                    {
                        throw new Exception(
                            $"La empresa '{matrizNombre}' no tiene registros de experiencia laboral.");
                    }
                    throw new Exception(
                        "No existen registros de experiencia laboral para exportar.");
                }
                Stream stream = new MemoryStream();
                await MiniExcel.SaveAsAsync(
                    stream,
                    experienciaLaboralDtos,
                    printHeader: true,
                    sheetName: "Experiencia Laboral"
                );
                stream.Position = 0;
                return stream;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al exportar el reporte de experiencia laboral: {ex.Message}");
            }   
        }
    }
}