using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logProductoBalanceado
    {
        #region singleton
        private static readonly logProductoBalanceado _instancia = new logProductoBalanceado();
        public static logProductoBalanceado Instancia
        {
            get { return logProductoBalanceado._instancia; }
        }
        #endregion

        public List<entProductoBalanceado> Listar(bool incluirInactivos = false)
        {
            return datProductoBalanceado.Instancia.Listar(incluirInactivos);
        }

        public List<entProductoBalanceado> Buscar(string texto, string etapaNutricional = null, bool incluirInactivos = false)
        {
            return datProductoBalanceado.Instancia.Buscar(texto, etapaNutricional, incluirInactivos);
        }

        public bool Insertar(entProductoBalanceado ent)
        {
            Validar(ent, false);
            return datProductoBalanceado.Instancia.Insertar(ent);
        }

        public bool Actualizar(entProductoBalanceado ent)
        {
            Validar(ent, true);
            return datProductoBalanceado.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idProducto)
        {
            if (idProducto <= 0)
                throw new ArgumentException("Debe seleccionar un producto balanceado válido.");
            return datProductoBalanceado.Instancia.Inhabilitar(idProducto);
        }

        private static void Validar(entProductoBalanceado ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos del producto balanceado son obligatorios.");
            if (esEdicion && ent.IdProducto <= 0)
                throw new ArgumentException("Debe seleccionar un producto balanceado válido para editar.");

            if (string.IsNullOrWhiteSpace(ent.Codigo))
                throw new ArgumentException("El código del producto balanceado es obligatorio.");

            if (string.IsNullOrWhiteSpace(ent.Nombre))
                throw new ArgumentException("El nombre del producto balanceado es obligatorio.");

            string etapa = (ent.EtapaNutricional ?? string.Empty).Trim().ToUpperInvariant();
            if (etapa != "INICIO" && etapa != "CRECIMIENTO" && etapa != "ENGORDE" && etapa != "POSTURA" && etapa != "MANTENIMIENTO")
                throw new ArgumentException("La etapa nutricional debe ser INICIO, CRECIMIENTO, ENGORDE, POSTURA o MANTENIMIENTO.");

            if (ent.PesoSacoKg <= 0)
                throw new ArgumentException("El peso por saco en kilogramos debe ser mayor a cero.");

            if (ent.PrecioPorTonelada <= 0m)
                throw new ArgumentException("El precio por tonelada debe ser mayor a cero.");

            string codigo = ent.Codigo.Trim().ToUpperInvariant();
            string nombre = ent.Nombre.Trim();

            List<entProductoBalanceado> existentes = datProductoBalanceado.Instancia.Listar(true);
            if (existentes.Any(x => string.Equals(x.Codigo, codigo, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdProducto != ent.IdProducto)))
                throw new ArgumentException("Ya existe un producto balanceado con el código " + codigo + ".");

            if (existentes.Any(x => string.Equals(x.Nombre, nombre, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdProducto != ent.IdProducto)))
                throw new ArgumentException("Ya existe un producto balanceado con el nombre " + nombre + ".");

            if (esEdicion && !ent.Estado)
            {
                entProductoBalanceado actual = existentes.FirstOrDefault(x => x.IdProducto == ent.IdProducto);
                if (actual != null && actual.StockSacos > 0)
                    throw new ArgumentException("No se puede inhabilitar un producto balanceado que posee sacos en stock.");
            }

            ent.Codigo = codigo;
            ent.Nombre = nombre;
            ent.EtapaNutricional = etapa;
        }
    }
}
