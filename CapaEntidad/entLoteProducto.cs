using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entLoteProducto
    {
        public int IdLoteProducto { get; set; }
        public string CodigoLote { get; set; }
        public int IdOrdenFabricacion { get; set; }
        public string NumeroOrdenFab { get; set; }
        public int IdSalida { get; set; }
        public string NumeroSalida { get; set; }
        public int IdProducto { get; set; }
        public string CodigoProducto { get; set; }
        public string NombreProducto { get; set; }
        public int IdOperario { get; set; }
        public string OperarioResponsable { get; set; }
        public bool InsumosCompletos { get; set; }
        public decimal TemperaturaPeletizado { get; set; }
        public int CantidadSacos { get; set; }
        public decimal PesoTotalToneladas { get; set; }
        public DateTime FechaElaboracion { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public List<entConsumoInsumoLote> Consumos { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} | OF: {1} | {2} ({3} sacos - {4:N2} TM)", CodigoLote, NumeroOrdenFab, NombreProducto, CantidadSacos, PesoTotalToneladas);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }

        public entLoteProducto()
        {
            Consumos = new List<entConsumoInsumoLote>();
        }
    }
}
