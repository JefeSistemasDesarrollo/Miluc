using System;
using System.Collections.Generic;
using System.Text;

namespace Miluc.Shared.DTOs.Nomina.ReportesRrhhDto
{
    public class ReporteGeneralMatriz
    {
            public string NombreTipoDocumento { get; set; }
             public string Documento { get; set; } = string.Empty;
            public string Apellidos { get; set; } = string.Empty;
            public string Nombres    { get; set; } = string.Empty;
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
            public string NombreMedioTransporte { get; set; }
            public string NombreClaseVivienda { get; set; } = string.Empty;
            public string NombreTipoVivienda { get; set; } = string.Empty;
            public string NombreNivelEducativo { get; set; } = string.Empty;
            public string EntidadEducativa { get; set; } = string.Empty;
            public string TituloObtenido { get; set; } = string.Empty;
            public string FechaGraduacion { get; set; } = string.Empty;              
            public string UltimaEmpresaTrabajo { get; set; } = string.Empty;
            public string CargoDesempeñado { get; set; } = string.Empty;
            public string? FechaUltimoEmpleo { get; set; } = string.Empty;
            public decimal? UltimoSalario { get; set; }
            public string PersonaEnCasoDeEmergencia { get; set; } = string.Empty;
            public string TelefonoEmergencia { get; set; } = string.Empty;
            public string DireccionPersonaEmergencia { get; set; } = string.Empty;
        }

    }


