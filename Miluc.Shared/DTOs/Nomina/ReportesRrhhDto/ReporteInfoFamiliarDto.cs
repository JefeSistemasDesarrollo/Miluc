using System;
using System.Collections.Generic;
using System.Text;

namespace Miluc.Shared.DTOs.Nomina.ReportesRrhhDto
{
    public class ReporteInfoFamiliarDto
    {
        public string TipoDocumentoEmpleado { get; set; }
        public string DocumentoEmpleado { get; set; }
        public string ApellidosEmpleado { get; set; }
        public string NombresEmpleado { get; set; }
        public string CorreoEmpleado { get; set; }
        public string DireccionEmpleado { get; set; }
        public string Empresa { get; set; }
        public string? CentroCosto { get; set; }
        public string FechaInicioContrato { get; set; } = string.Empty;
        public string NombresFamiliar { get; set; }
        public DateTime FechaNacimientoFamiliar { get; set; }
        public string DocumentoFamiliar { get; set; }
        public string Parentesco { get; set; }
        public int EdadFamiliar { get; set; }

    }
}