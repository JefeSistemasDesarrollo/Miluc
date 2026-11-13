using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Miluc.Shared.DTOs.Nomina.ReportesRrhhDto
{
    public class ReporteSaludEstiloVidaDto
    {
        public string NombreTipoDocumento { get; set; }
        public string Documento { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string correoElectronico { get; set; } = string.Empty;
        public string telefono { get; set; } = string.Empty;
        public int? Edad { get; set; }
        public string Genero { get; set; } = string.Empty;
        public string NacionalidadNombre { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public string NombreCondicionMedica { get; set; } = string.Empty;
        public string NombreDeporte { get; set; } = string.Empty;
        public string Hobbies { get; set; } = string.Empty;
        public string? Fuma { get; set; }
        public string? FumaVecesAlMes { get; set; }
        public string? Alcohol { get; set; }
        public string? BebeVecesAlAño { get; set; }
    }
}
