using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.Modelos
{
    public class mdl_Estudios
    {
        [BsonElement("est_Siglas")]
        /// <summary>
        /// Siglas del estudio
        /// </summary>
        public string id_Siglas { get; set; }

        [BsonElement("est_NombEst")]
        /// <summary>
        /// Nombre completo del estudio
        /// </summary>
        public string NombreEstudio { get; set; }

        [BsonElement("est_Precio")]
        /// <summary>
        /// Precio del estudio
        /// </summary>
        public decimal Precio { get; set; }

        [BsonElement("est_PrecioSeg")]
        /// <summary>
        /// Precio del estudio si cuenta con seguro el cliente
        /// </summary>
        public decimal PrecioSeguro { get; set; }

        [BsonElement("est_Propio")]
        /// <summary>
        /// Es estudio propio o de otro laboratorio
        /// </summary>
        public bool Propio { get; set; }

        [BsonElement("est_DiasEntrg")]
        /// <summary>
        /// Dias en los que se obtienen resultados del estudio
        /// </summary>
        public int DiasEntrega { get; set; }

        [BsonElement("est_Activo")]
        /// <summary>
        /// Es un estudio activo
        /// </summary>
        public bool Activo { get; set; }

        public mdl_Estudios()
        {
            id_Siglas = "";
            NombreEstudio = "";
            Precio = 0.00m;
            Propio = true;
            DiasEntrega = 1;
            Activo = true;
        }
    }
}
