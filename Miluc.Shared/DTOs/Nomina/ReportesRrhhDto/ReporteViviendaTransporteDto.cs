using System;
using System.Collections.Generic;
using System.Text;

namespace Miluc.Shared.DTOs.Nomina.ReportesRrhhDto
{
    public class ReporteViviendaTransporteDto
    {
        public string NombreTipoDocumento { get; set; }
        public string Documento { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? MedioTransporte { get; set; }
        public string? NombreTipoVivienda { get; set; }
        public string? NombreCondicionVivienda { get; set; } 
    }
}
