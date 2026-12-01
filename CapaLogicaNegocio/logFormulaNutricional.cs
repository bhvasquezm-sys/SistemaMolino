using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logFormulaNutricional
    {
        #region singleton
        private static readonly logFormulaNutricional _instancia = new logFormulaNutricional();
        public static logFormulaNutricional Instancia
        {
            get { return logFormulaNutricional._instancia; }
        }
        #endregion

        public List<entFormulaNutricional> Listar(bool incluirInactivos = false)
        {
            return datFormulaNutricional.Instancia.Listar(incluirInactivos);
        }

        public List<entFormulaDetalle> ListarDetalle(int idFormula)
        {
            if (idFormula <= 0)
                return new List<entFormulaDetalle>();
            return datFormulaNutricional.Instancia.ListarDetalle(idFormula);
        }

        public List<entFormulaNutricional> Buscar(string texto, int? idProducto = null, bool incluirInactivos = false)
        {
            return datFormulaNutricional.Instancia.Buscar(texto, idProducto, incluirInactivos);
        }

        public bool Insertar(entFormulaNutricional ent)
        {
            Validar(ent, false);
            return datFormulaNutricional.Instancia.Insertar(ent);
        }

        public bool Actualizar(entFormulaNutricional ent)
        {
            Validar(ent, true);
            return datFormulaNutricional.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idFormula)
        {
            if (idFormula <= 0)
                throw new ArgumentException("Debe seleccionar una fórmula nutricional válida.");
            return datFormulaNutricional.Instancia.Inhabilitar(idFormula);
        }

        private static void Validar(entFormulaNutricional ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos de la fórmula nutricional son obligatorios.");
            if (esEdicion && ent.IdFormula <= 0)
                throw new ArgumentException("Debe seleccionar una fórmula nutricional válida para editar.");

            if (string.IsNullOrWhiteSpace(ent.Codigo))
                throw new ArgumentException("El código de la fórmula nutricional es obligatorio.");

            if (string.IsNullOrWhiteSpace(ent.Nombre))
                throw new ArgumentException("El nombre de la fórmula nutricional es obligatorio.");

            if (ent.IdProducto <= 0)
                throw new ArgumentException("Debe seleccionar un producto balanceado activo.");

            if (ent.Detalles == null || ent.Detalles.Count == 0)
                throw new ArgumentException("Debe agregar al menos una materia prima en el detalle de la fórmula.");

            if (ent.Detalles.GroupBy(d => d.IdMateriaPrima).Any(g => g.Count() > 1))
                throw new ArgumentException("No se permiten materias primas duplicadas en la misma fórmula nutricional.");

            foreach (entFormulaDetalle det in ent.Detalles)
            {
                if (det.IdMateriaPrima <= 0)
                    throw new ArgumentException("Todas las filas del detalle deben tener una materia prima válida.");
                if (det.Porcentaje <= 0m || det.Porcentaje > 100.00m)
                    throw new ArgumentException("Cada porcentaje de materia prima debe ser mayor a 0.00 % y menor o igual a 100.00 %.");
            }

            decimal suma = ent.Detalles.Sum(x => Math.Round(x.Porcentaje, 2));
            if (suma != 100.00m)
                throw new ArgumentException("Regla de negocio incumplida: la suma de los porcentajes de la fórmula debe ser exactamente 100.00 % (actual: " + suma.ToString("0.00") + " %).");

            string codigo = ent.Codigo.Trim().ToUpperInvariant();
            List<entFormulaNutricional> existentes = datFormulaNutricional.Instancia.Listar(true);

            if (existentes.Any(x => string.Equals(x.Codigo, codigo, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdFormula != ent.IdFormula)))
                throw new ArgumentException("Ya existe una fórmula nutricional registrada con el código " + codigo + ".");

            bool formulaActiva = !esEdicion || ent.Estado;
            if (formulaActiva && existentes.Any(x => x.Estado && x.IdProducto == ent.IdProducto && (!esEdicion || x.IdFormula != ent.IdFormula)))
                throw new ArgumentException("El producto balanceado seleccionado ya tiene una fórmula nutricional activa vigente. Inhabilite la fórmula anterior antes de activar otra.");

            ent.Codigo = codigo;
            ent.Nombre = ent.Nombre.Trim();
            ent.SumaPorcentaje = suma;
        }
    }
}
