using System;
using System.Collections.Generic;
using System.Text;

namespace Miluc.Shared.DTOs.Nomina.ReportesRrhhDto
{
    public class ReporteInformacionAcademica
    {
        public string NombreTipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }

        public string CorreoElectronico { get; set; }
        public string Celular { get; set; }

        public string NombreNivelAcademico { get; set; }
        public string NombreInstitucion { get; set; }

        public string NombreTitulo { get; set; }
        public string FechaGraduacion { get; set; }


    }
}
