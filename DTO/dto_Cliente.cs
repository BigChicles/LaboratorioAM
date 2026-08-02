using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorioAM.DTO
{
    public class dto_Cliente
    {
        /// <summary>
        /// Nombre/Nombres de cliente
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
        /// Fecha de nacimiento
        /// </summary>
        public DateTime FechaNacimiento { get; set; }

        /// <summary>
        /// Edad
        /// </summary>
        public int Edad { get; set; }

        /// <summary>
        /// Numero celular
        /// </summary>
        public string NumeroCel { get; set; }

        /// <summary>
        /// Numero telefono Fijo
        /// </summary>
        public string NumeroTel { get; set; }

        /// <summary>
        /// Cuenta con seguro
        /// </summary>
        public bool Seguro { get; set; }

        /// <summary>
        /// Usuario que proceso la solicitud
        /// </summary>
        public string UsrEncargado { get; set; }

        public dto_Cliente()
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

    public class dto_SolicitudesEstudios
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

        public dto_SolicitudesEstudios()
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
