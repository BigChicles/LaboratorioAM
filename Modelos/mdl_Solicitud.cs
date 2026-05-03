using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.Modelos
{
    public class mdl_Solicitud
    {
        [BsonElement("sol_IdSolicitud")]
        /// <summary>
        /// Id de la solicitud
        /// </summary>
        public int idSolicitud { get; set; }

        [BsonElement("sol_Entregado")]
        /// <summary>
        /// Los resultados ya fueron entregados
        /// </summary>
        public bool Entregado { get; set; }

        [BsonElement("sol_FechaEntrg")]
        /// <summary>
        /// Fecha Prevista de Entrega
        /// </summary>
        public DateTime FechaEntrega { get; set; }

        [BsonElement("sol_PagoTotal")]
        /// <summary>
        /// Se hizo el pago total de los estudios
        /// </summary>
        public bool PagadoTotal { get; set; }

        [BsonElement("sol_PagoParc")]
        /// <summary>
        /// Se hizo un pago parcial de los estudio
        /// </summary>
        public bool PagadoParcial { get; set; }

        [BsonElement("sol_PagoRest")]
        /// <summary>
        /// Restante del pago parcial
        /// </summary>
        public decimal PagoRestante { get; set; }

        [BsonElement("sol_Resultados")]
        /// <summary>
        /// Lista con los resultados de cada estudio solicitado
        /// </summary>
        public List<mdl_Resultados> Resultados { get; set; }

        public mdl_Solicitud()
        {
            idSolicitud = 0;
            Entregado = false;
            FechaEntrega = DateTime.Now.AddDays(1);
            PagadoTotal = true;
            PagadoParcial = false;
            PagoRestante = 0.00m;
            Resultados = new List<mdl_Resultados>();
        }

    }

    public class mdl_Resultados
    {
        [BsonElement("res_Siglas")]
        /// <summary>
        /// Siglas del estudio
        /// </summary>
        public string Siglas { get; set; }

        [BsonElement("res_ValorMin")]
        /// <summary>
        /// Valor Minino del estudio
        /// </summary>
        public decimal ValorMin { get; set; }

        [BsonElement("res_ValorMax")]
        /// <summary>
        /// Valor Maximo
        /// </summary>
        public decimal ValorMax { get; set; }

        [BsonElement("res_Resultado")]
        /// <summary>
        /// Valor Dado por el estudio
        /// </summary>
        public decimal ValorRes { get; set; }

        public mdl_Resultados()
        {
            Siglas = "";
            ValorMin = 0.00m;
            ValorMax = 0.00m;
            ValorRes = 0.00m;
        }
    }
}
