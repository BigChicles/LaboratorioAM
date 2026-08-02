using LaboratorioAM.Modelos;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.DTO
{
    public class dto_Usuarios
    {
        /// <summary>
        /// Nombre del Usuario
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Apellido Paterno
        /// </summary>
        public string ApellidoPat { get; set; }
        
        /// <summary>
        /// Apellido Materno
        /// </summary>
        public string ApellidoMat { get; set; }

        /// <summary>
        /// Nombre de usuario
        /// </summary>
        public string NombreUsr { get; set; }

        /// <summary>
        /// Contraseña
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Determina si el usuario tiene permisos de administrador
        /// </summary>
        public bool UsrAdmin { get; set; }

        /// <summary>
        /// El usuario sigue activo o esta suspendido
        /// </summary>
        public bool Activo { get; set; }

        ///<summary>
        /// Lista con los cambios hechos al usuario
        ///</summary>
        public List<dto_HistorialCambioUsr> lsCambios { get; set; }


        public dto_Usuarios()
        {
            Nombre = "";
            ApellidoPat = "";
            ApellidoMat = "";
            NombreUsr = "";
            Password = "";
            UsrAdmin = false;
            Activo = true;
            lsCambios = new List<dto_HistorialCambioUsr>();
        }
    }

    public class dto_HistorialCambioUsr
    {
        /// <summary>
        /// Usuario que hizo la modificacion
        /// </summary>
        public string UsrModif { get; set; }

        /// <summary>
        /// Fecha de modificacion
        /// </summary>
        public DateTime FechaModif { get; set; }

        /// <summary>
        /// Descripcion de la modificacion que se hizo
        /// </summary>
        public string Modificacion { get; set; }

        /// <summary>
        /// Valor Anterior
        /// </summary>
        public string ValorAnterior { get; set; }

        /// <summary>
        /// Valor Nuevo
        /// </summary>
        public string ValorNuevo { get; set; }

        public dto_HistorialCambioUsr()
        {
            UsrModif = "";
            FechaModif = DateTime.Now;
            Modificacion = "";
            ValorAnterior = "";
            ValorNuevo = "";
        }
    }
}
