using System;
using System.Collections.Generic;
using System.Text;

namespace Miluc.Shared.DTOs.Nomina.ReportesRrhhDto
{
    public class ReporteExperienciaLaboralDto
    {
        public string NombreTipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }
        public string CorreoElectronico { get; set; }
        public string Celular { get; set; }
        public string NombreEmpresa { get; set; }
        public string NombreCargo { get; set; }
        public string FechaRetiro { get; set; }
        public Decimal UltimoSalario { get; set; }

    }
}
