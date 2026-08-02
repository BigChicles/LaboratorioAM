using LaboratorioAM.DTO;
using LaboratorioAM.Mapeos;
using LaboratorioAM.Modelos;
using Microsoft.VisualBasic.Logging;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.Data
{
    public class RepositorioUsuarios
    {
        private readonly IMongoCollection<mdl_Usuarios> _ColUsr;

        public RepositorioUsuarios()
        {
            string sStringConexion = ConfigurationManager.AppSettings["ConexionBD"].ToString();
            string sNombreBaseDatos = ConfigurationManager.AppSettings["BaseDatos"].ToString();

            var ctx = new MongoDbContext(sStringConexion, sNombreBaseDatos);
            _ColUsr = ctx.GetCollection<mdl_Usuarios>("Usuarios");
        }

        /// <summary>
        /// Consulta de usuario y password para el loggin
        /// </summary>
        /// <param name="sUsuario">Nombre de usuario</param>
        /// <param name="sPassword">Contraseña</param>
        /// <returns>dto de tipo dto_Usuarios ya mapeado</returns>
        public async Task<dto_Usuarios> InicioSesion(string sUsuario, string sPassword)
        {
            mdl_Usuarios oUsr = new mdl_Usuarios();
            dto_Usuarios dtoUsr = new dto_Usuarios();

            try
            {
                FilterDefinition<mdl_Usuarios> oFiltro = Builders<mdl_Usuarios>.Filter.And(
                    Builders<mdl_Usuarios>.Filter.Eq(x => x.NombreUsr, sUsuario),
                    Builders<mdl_Usuarios>.Filter.Eq(x => x.Password, sPassword));

                oUsr = await _ColUsr.Find(oFiltro).FirstOrDefaultAsync();

                if (oUsr != null)
                    dtoUsr = map_Usuarios.MapeoInicioSession(oUsr);
                else
                {
                    mdl_Log oLog = new mdl_Log()
                    {
                        Descripcion = "No se encontro el usuario que se buscaba, nombre de usuario o contraseña incorrectos",
                        FechaError = DateTime.Now,
                        Id_Error = "Usr_001",
                        Modulo = "RepositorioUsuarios",
                        Usuario = sUsuario,
                        Parametros = $"{sUsuario} --- {sPassword}"
                    };

                    RegistrosLogs.GenerarLog(oLog);
                    dtoUsr.Nombre = "Usuario no encontrado";
                }

                return dtoUsr;
            }
            catch
            {
                mdl_LogExcepcion oLogEx = new mdl_LogExcepcion()
                {
                    Descripcion = "Ocurrio un error al momento de hacer la consulta de usuario",
                    FechaError = DateTime.Now,
                    Id_Error = "Usr_002",
                    Modulo = "RepositorioUsuarios",
                    Usuario = sUsuario,
                    Parametros = $"{sUsuario} --- {sPassword}"
                };

                dtoUsr.Nombre = "Error";
                return dtoUsr;
            }
        }


    }
}
