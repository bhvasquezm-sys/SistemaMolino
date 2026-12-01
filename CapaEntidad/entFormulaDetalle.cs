namespace CapaEntidad
{
    public class entFormulaDetalle
    {
        public int IdFormulaDetalle { get; set; }
        public int IdFormula { get; set; }
        public int IdMateriaPrima { get; set; }
        public string CodigoMateriaPrima { get; set; }
        public string NombreMateriaPrima { get; set; }
        public string UnidadMedida { get; set; }
        public decimal Porcentaje { get; set; }
        public bool Estado { get; set; }
    }
}
