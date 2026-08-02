using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.Modelos
{
    public class mdl_Log
    {
        /// <summary>
        /// Id Asignado al error
        /// </summary>
        public string Id_Error { get; set; }

        /// <summary>
        /// Nombre de usuario que estaba en sesion al generar el error
        /// </summary>
        public string Usuario { get; set; }

        /// <summary>
        /// Fecha y hora del error
        /// </summary>
        public DateTime? FechaError { get; set; }

        /// <summary>
        /// Modulo en donde se estaba al generar el error
        /// </summary>
        public string? Modulo { get; set; }

        /// <summary>
        /// Descripcion del error generado
        /// </summary>
        public string Descripcion { get; set; }

        /// <summary>
        /// Colocar los parametros que se usaron al momento del error o la informacion de utilidad para replicar el error
        /// </summary>
        public string Parametros { get; set; }

        public mdl_Log()
        {
            FechaError = DateTime.Now.ToUniversalTime();
            Modulo = string.Empty;
            Usuario = string.Empty;
            Descripcion = string.Empty;
            Id_Error = string.Empty;
            Parametros = string.Empty;
        }
    }

    public class mdl_LogExcepcion : mdl_Log
    {
        /// <summary>
        /// StackTrace del objeto Exception
        /// </summary>
        public string StackTrace { get; set; }

        /// <summary>
        /// Message del objeto Exception
        /// </summary>
        public string Message { get; set; }

        public mdl_LogExcepcion()
        {
            StackTrace = string.Empty;
            Message = string.Empty;
            Usuario = string.Empty;
        }

    }

    public class RegistrosLogs
    {

        /// <summary>
        /// Genera un log para cuando es un error general
        /// </summary>
        /// <param name="oLog">Objeto de tipo mdl_Log</param>
        public static void GenerarLog(mdl_Log oLog)
        {
            try
            {
                string sNombreUnidad = ConfigurationManager.AppSettings["NombreUnidadDisco"].ToString();

                if (!Directory.Exists(sNombreUnidad + "Temp"))
                    Directory.CreateDirectory(sNombreUnidad + "Temp");

                string sTexto = $"*** FechaYHora: {oLog.FechaError.Value.ToString("dd/MMM/yyyy hh:mm:ss")}\n" +
                    $"*** Modulo: {oLog.Modulo}\n" +
                    $"*** Usuario: {oLog.Usuario} \n" +
                    $"*** Id: {oLog.Id_Error} \n" +
                    $"*** Descripcion: {oLog.Descripcion} \n" +
                    $"*** Parametros: {oLog.Parametros} \n" +
                    $"-----------------------------------------------------------\n";

                using (StreamWriter sw = new StreamWriter($"{sNombreUnidad}Temp/Log_{DateTime.Now.ToString("dd-MMM-yyyy")}.txt", true))
                {
                    sw.WriteLine(sTexto);

                    sw.Close();
                }
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// Genera un log para cuando hay alguna excepcion en la ejecucion
        /// </summary>
        /// <param name="oLog">Objeto de tipo mdl_LogExcepcion</param>
        public static void GenerarLogException(mdl_LogExcepcion oLog)
        {
            try
            {
                string sNombreUnidad = ConfigurationManager.AppSettings["NombreUnidadDisco"].ToString();

                if (!Directory.Exists(sNombreUnidad + "Temp"))
                    Directory.CreateDirectory(sNombreUnidad + "Temp");

                string sTexto = $"*** FechaYHora: {oLog.FechaError.Value.ToString("dd/MMM/yyyy hh:mm:ss")}\n" +
                     $"*** Modulo: {oLog.Modulo}\n" +
                     $"*** Usuario: {oLog.Usuario} \n" +
                     $"*** Id: {oLog.Id_Error} \n" +
                     $"*** Descripcion: {oLog.Descripcion} \n" +
                     $"*** Stacktrace: {oLog.StackTrace} \n" +
                     $"*** Message: {oLog.Message} \n" +
                     $"*** Parametros: {oLog.Parametros} \n" +
                     $"-----------------------------------------------------------\n";

                using (StreamWriter sw = new StreamWriter($"{sNombreUnidad}Temp/Log_{DateTime.Now.ToString("dd-MMM-yyyy")}.txt", true))
                {
                    sw.WriteLine(sTexto);

                    sw.Close();
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}
