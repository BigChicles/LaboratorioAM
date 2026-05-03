using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.Modelos
{
    public class mdl_Cliente
    {
        [BsonElement("cli_Nombre")]
        /// <summary>
        /// Nombre/Nombres de cliente
        /// </summary>
        public string Nombre { get; set; }

        [BsonElement("cli_ApellPat")]
        /// <summary>
        /// Apellido Paterno
        /// </summary>
        public string ApellidoPat { get; set; }

        [BsonElement("cli_ApellMat")]
        /// <summary>
        /// Apellido Materno
        /// </summary>
        public string ApellidoMat { get; set; }

        [BsonElement("cli_FechaNac")]
        /// <summary>
        /// Fecha de nacimiento
        /// </summary>
        public DateTime FechaNacimiento { get; set; }

        [BsonElement("cli_Edad")]
        /// <summary>
        /// Edad
        /// </summary>
        public int Edad { get; set; }

        [BsonElement("cli_NumCel")]
        /// <summary>
        /// Numero celular
        /// </summary>
        public string NumeroCel { get; set; }

        [BsonElement("cli_NumTel")]
        /// <summary>
        /// Numero telefono Fijo
        /// </summary>
        public string NumeroTel { get; set; }

        [BsonElement("cli_Seguro")]
        /// <summary>
        /// Cuenta con seguro
        /// </summary>
        public bool Seguro { get; set; }

        [BsonElement("cli_UsrEncar")]
        /// <summary>
        /// Usuario que proceso la solicitud
        /// </summary>
        public string UsrEncargado { get; set; }


        public mdl_Cliente()
        {
            Nombre = "";
            ApellidoMat = "";
            ApellidoPat = "";
            Edad = 0;
            NumeroCel = "";
            NumeroTel = "";
            Seguro = false;
            UsrEncargado = "";

        }
    }

    public class SolicitudesEstudios
    {
        [BsonElement("sle_idSolicitud")]
        /// <summary>
        /// Id de la solicitud
        /// </summary>
        public int idSolicitud { get; set; }

        [BsonElement("sle_")]
        /// <summary>
        /// Los resultados ya fueron entregados
        /// </summary>
        public bool Entregado { get; set; }

        [BsonElement("sle_FechaEntreg")]
        /// <summary>
        /// Fecha Prevista de Entrega
        /// </summary>
        public DateTime FechaEntrega { get; set; }

        [BsonElement("sle_PagoTotal")]
        /// <summary>
        /// Se hizo el pago total de los estudios
        /// </summary>
        public bool PagadoTotal { get; set; }

        [BsonElement("sle_PagoParci")]
        /// <summary>
        /// Se hizo un pago parcial de los estudio
        /// </summary>
        public bool PagadoParcial { get; set; }

        [BsonElement("sle_PagoRest")]
        /// <summary>
        /// Restante del pago parcial
        /// </summary>
        public decimal PagoRestante { get; set; }

        public SolicitudesEstudios()
        {
            idSolicitud = 0;
            Entregado = false;
            FechaEntrega = DateTime.Now.AddDays(1);
            PagadoTotal = true;
            PagadoParcial = false;
            PagoRestante = 0.00m;
        }

    }
}
