using LaboratorioAM.DTO;
using LaboratorioAM.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.Mapeos
{
    public class map_Usuarios
    {
        public static dto_Usuarios MapeoInicioSession(mdl_Usuarios oUsr)
        {
            dto_Usuarios dto_Usr = new dto_Usuarios()
            {
                NombreUsr = oUsr.NombreUsr,
                UsrAdmin = oUsr.UsrAdmin,
                Nombre = oUsr.Nombre,
            };

            return dto_Usr;
        }



    }
}
