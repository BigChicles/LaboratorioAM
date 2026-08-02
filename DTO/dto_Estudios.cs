using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.DTO
{
    public class dto_Estudios
    {
        /// <summary>
        /// Siglas del estudio
        /// </summary>
        public string id_Siglas { get; set; }

        /// <summary>
        /// Nombre completo del estudio
        /// </summary>
        public string NombreEstudio { get; set; }

        /// <summary>
        /// Precio del estudio
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Precio del estudio si cuenta con seguro el cliente
        /// </summary>
        public decimal PrecioSeguro { get; set; }

        /// <summary>
        /// Es estudio propio o de otro laboratorio
        /// </summary>
        public bool Propio { get; set; }

        /// <summary>
        /// Dias en los que se obtienen resultados del estudio
        /// </summary>
        public int DiasEntrega { get; set; }

        /// <summary>
        /// Es un estudio activo
        /// </summary>
        public bool Activo { get; set; }

        public dto_Estudios()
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
