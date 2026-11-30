using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logSilo
    {
        #region singleton
        private static readonly logSilo _instancia = new logSilo();
        public static logSilo Instancia
        {
            get { return logSilo._instancia; }
        }
        #endregion

        public List<entSilo> Listar(bool incluirInactivos = false)
        {
            return datSilo.Instancia.Listar(incluirInactivos);
        }

        public List<entSilo> Buscar(string texto, string estadoOperativo = null, bool incluirInactivos = false)
        {
            return datSilo.Instancia.Buscar(texto, estadoOperativo, incluirInactivos);
        }

        public bool Insertar(entSilo ent)
        {
            Validar(ent, false);
            return datSilo.Instancia.Insertar(ent);
        }

        public bool Actualizar(entSilo ent)
        {
            Validar(ent, true);
            return datSilo.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idSilo)
        {
            if (idSilo <= 0)
                throw new ArgumentException("Debe seleccionar un silo válido.");
            return datSilo.Instancia.Inhabilitar(idSilo);
        }

        private static void Validar(entSilo ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos del silo son obligatorios.");
            if (esEdicion && ent.IdSilo <= 0)
                throw new ArgumentException("Debe seleccionar un silo válido para editar.");

            if (string.IsNullOrWhiteSpace(ent.Codigo))
                throw new ArgumentException("El código del silo es obligatorio.");

            if (string.IsNullOrWhiteSpace(ent.Nombre))
                throw new ArgumentException("El nombre del silo es obligatorio.");

            if (ent.CapacidadToneladas <= 0m)
                throw new ArgumentException("La capacidad en toneladas debe ser mayor a cero.");

            string estadoOp = (ent.EstadoOperativo ?? string.Empty).Trim().ToUpperInvariant();
            if (estadoOp != "OPERATIVO" && estadoOp != "MANTENIMIENTO" && estadoOp != "CLAUSURADO")
                throw new ArgumentException("El estado operativo debe ser OPERATIVO, MANTENIMIENTO o CLAUSURADO.");

            string codigo = ent.Codigo.Trim().ToUpperInvariant();
            List<entSilo> existentes = datSilo.Instancia.Listar(true);
            if (existentes.Any(x => string.Equals(x.Codigo, codigo, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdSilo != ent.IdSilo)))
                throw new ArgumentException("Ya existe un silo registrado con el código " + codigo + ".");

            if (esEdicion)
            {
                entSilo actual = existentes.FirstOrDefault(x => x.IdSilo == ent.IdSilo);
                if (actual != null)
                {
                    if (ent.CapacidadToneladas < actual.StockActualToneladas)
                        throw new ArgumentException("La nueva capacidad máxima no puede ser inferior al stock actual almacenado en el silo (" + actual.StockActualToneladas.ToString("N2") + " TM).");
                    if (!ent.Estado && actual.StockActualToneladas > 0m)
                        throw new ArgumentException("No se puede inhabilitar un silo que contiene grano almacenado.");
                }
            }

            ent.Codigo = codigo;
            ent.Nombre = ent.Nombre.Trim();
            ent.EstadoOperativo = estadoOp;
        }
    }
}
