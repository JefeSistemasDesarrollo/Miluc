using System;
using System.Collections.Generic;
using System.Text;

namespace Miluc.Shared.DTOs.Nomina.ReportesRrhhDto
{
    public class EmpleadoReporteDto
    {
            public string NombreTipoDocumento { get; set; }
            public string Documento { get; set; }
            public string Nombres { get; set; } = string.Empty;
            public string Apellidos { get; set; } = string.Empty;                 
            public string NombreMunicipio { get; set; }           
            public DateTime FechaExpedicionDoc { get; set; }           
            public DateTime FechaNacimiento { get; set; }
            public string Edad { get; set; } = string.Empty;
            public string? EstadoCivilNombre { get; set; }
            public string Celular { get; set; }
            public string? CelularAlterno { get; set; }
            public string CorreoElectronico { get; set; } = string.Empty;
           
            public string Direccion { get; set; } = string.Empty;
            public string Barrio { get; set; } = string.Empty;          
            public string Activo { get; set; } = string.Empty;
            public string AceptaTratamientoDatos { get; set; } = string.Empty;          
            public string NombreEmpresa { get; set; } = string.Empty;
       
    }

    }

