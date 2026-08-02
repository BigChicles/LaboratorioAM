using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.Modelos
{
    public class mdl_Usuarios
    {
        [BsonElement("_id")]
        public ObjectId Id { get; set; }

        [BsonElement("usr_Nombre")]
        /// <summary>
        /// Nombre del Usuario
        /// </summary>
        public string Nombre { get; set; }

        [BsonElement("usr_ApellPat")]
        /// <summary>
        /// Apellido Paterno
        /// </summary>
        public string ApellidoPat { get; set; }

        [BsonElement("usr_ApellMat")]
        /// <summary>
        /// Apellido Materno
        /// </summary>
        public string ApellidoMat { get; set; }

        [BsonElement("usr_NombreUsr")]
        /// <summary>
        /// Nombre de usuario
        /// </summary>
        public string NombreUsr { get; set; }

        [BsonElement("usr_Pass")]
        /// <summary>
        /// Contraseña
        /// </summary>
        public string Password { get; set; }

        [BsonElement("usr_UsrAdmin")]
        /// <summary>
        /// Determina si el usuario tiene permisos de administrador
        /// </summary>
        public bool UsrAdmin { get; set; }

        [BsonElement("usr_Activo")]
        /// <summary>
        /// El usuario sigue activo o esta suspendido
        /// </summary>
        public bool Activo { get; set; }

        [BsonElement("usr_Cambios")]
        ///<summary>
        /// Lista con los cambios hechos al usuario
        ///</summary>
        public List<mdl_HistorialCambioUsr> lsCambios { get; set; }


        public mdl_Usuarios()
        {
            Id = new ObjectId();
            Nombre = "";
            ApellidoPat = "";
            ApellidoMat = "";
            NombreUsr = "";
            Password = "";
            UsrAdmin = false;
            Activo = true;
            lsCambios = new List<mdl_HistorialCambioUsr>();
        }
    }

    public class mdl_HistorialCambioUsr
    {
        [BsonElement("hcu_UsrModf")]
        /// <summary>
        /// Usuario que hizo la modificacion
        /// </summary>
        public string UsrModif { get; set; }

        [BsonElement("hcu_FechaModf")]
        /// <summary>
        /// Fecha de modificacion
        /// </summary>
        public DateTime FechaModif { get; set; }

        [BsonElement("hcu_Modificacion")]
        /// <summary>
        /// Descripcion de la modificacion que se hizo
        /// </summary>
        public string Modificacion { get; set; }

        [BsonElement("hcu_ValorAnt")]
        /// <summary>
        /// Valor Anterior
        /// </summary>
        public string ValorAnterior { get; set; }

        [BsonElement("hcu_ValorNew")]
        /// <summary>
        /// Valor Nuevo
        /// </summary>
        public string ValorNuevo { get; set; }

        public mdl_HistorialCambioUsr()
        {
            UsrModif = "";
            FechaModif = DateTime.Now;
            Modificacion = "";
            ValorAnterior = "";
            ValorNuevo = "";

        }
    }

}
