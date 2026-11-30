using System;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entUnidadVehicular
    {
        public int IdUnidadVehicular { get; set; }
        public int IdTransportista { get; set; }
        public string RucTransportista { get; set; }
        public string RazonSocialTransportista { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public decimal CapacidadToneladas { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} - {1} (Cap: {2:N2} TM)", Placa, Marca, CapacidadToneladas);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }
    }
}
