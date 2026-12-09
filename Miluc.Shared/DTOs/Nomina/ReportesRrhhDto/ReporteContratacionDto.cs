using System;
using System.Collections.Generic;
using System.Text;

namespace Miluc.Shared.DTOs.Nomina.ReportesRrhhDto
{
    public class ReporteContratacionDto
    {
        public string NombreTipoDocumento { get; set; }
        public string Documento { get; set; }        
        public string Apellidos { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string NombreEmpresa { get; set; } = string.Empty;
        public string TipoContrato { get; set; } = string.Empty;
        public string CentroCosto { get; set; } = string.Empty;
        public string NombreCargo { get; set; } = string.Empty;
        public string Salario { get; set; } = string.Empty;
        public DateTime FechaInicioContrato { get; set; } = DateTime.MinValue;
        public string FechaFinContrato { get; set; } = string.Empty;
        public string? Edad { get; set; } = string.Empty;
        public string Activo { get; set; } = string.Empty;

    }
}
