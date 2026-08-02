using LaboratorioAM.Modelos;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.DTO
{
    public class dto_Solicitud
    {
        /// <summary>
        /// Id de la solicitud
        /// </summary>
        public int idSolicitud { get; set; }

        /// <summary>
        /// Los resultados ya fueron entregados
        /// </summary>
        public bool Entregado { get; set; }

        /// <summary>
        /// Fecha Prevista de Entrega
        /// </summary>
        public DateTime FechaEntrega { get; set; }

        /// <summary>
        /// Se hizo el pago total de los estudios
        /// </summary>
        public bool PagadoTotal { get; set; }

        /// <summary>
        /// Se hizo un pago parcial de los estudio
        /// </summary>
        public bool PagadoParcial { get; set; }

        /// <summary>
        /// Restante del pago parcial
        /// </summary>
        public decimal PagoRestante { get; set; }

        /// <summary>
        /// Lista con los resultados de cada estudio solicitado
        /// </summary>
        public List<dto_Resultados> Resultados { get; set; }

        public dto_Solicitud()
        {
            idSolicitud = 0;
            Entregado = false;
            FechaEntrega = DateTime.Now.AddDays(1);
            PagadoTotal = true;
            PagadoParcial = false;
            PagoRestante = 0.00m;
            Resultados = new List<dto_Resultados>();
        }
    }

    public class dto_Resultados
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

        public dto_Resultados()
        {
            Siglas = "";
            ValorMin = 0.00m;
            ValorMax = 0.00m;
            ValorRes = 0.00m;
        }
    }
}
