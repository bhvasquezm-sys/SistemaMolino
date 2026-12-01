using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logOperarioProduccion
    {
        #region singleton
        private static readonly logOperarioProduccion _instancia = new logOperarioProduccion();
        public static logOperarioProduccion Instancia
        {
            get { return logOperarioProduccion._instancia; }
        }
        #endregion

        public List<entOperarioProduccion> Listar(bool incluirInactivos = false)
        {
            return datOperarioProduccion.Instancia.Listar(incluirInactivos);
        }

        public List<entOperarioProduccion> Buscar(string texto, string turnoHabitual = null, bool incluirInactivos = false)
        {
            return datOperarioProduccion.Instancia.Buscar(texto, turnoHabitual, incluirInactivos);
        }

        public bool Insertar(entOperarioProduccion ent)
        {
            Validar(ent, false);
            return datOperarioProduccion.Instancia.Insertar(ent);
        }

        public bool Actualizar(entOperarioProduccion ent)
        {
            Validar(ent, true);
            return datOperarioProduccion.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idOperario)
        {
            if (idOperario <= 0)
                throw new ArgumentException("Debe seleccionar un operario de producción válido.");
            return datOperarioProduccion.Instancia.Inhabilitar(idOperario);
        }

        private static void Validar(entOperarioProduccion ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos del operario son obligatorios.");
            if (esEdicion && ent.IdOperario <= 0)
                throw new ArgumentException("Debe seleccionar un operario válido para editar.");

            string dni = (ent.Dni ?? string.Empty).Trim();
            if (dni.Length != 8 || !dni.All(char.IsDigit))
                throw new ArgumentException("El DNI del operario debe contener exactamente 8 dígitos numéricos.");

            if (string.IsNullOrWhiteSpace(ent.Nombres))
                throw new ArgumentException("Los nombres del operario son obligatorios.");

            if (string.IsNullOrWhiteSpace(ent.Apellidos))
                throw new ArgumentException("Los apellidos del operario son obligatorios.");

            string turno = (ent.TurnoHabitual ?? string.Empty).Trim().ToUpperInvariant();
            if (turno != "MAÑANA" && turno != "TARDE" && turno != "NOCHE")
                throw new ArgumentException("El turno habitual debe ser MAÑANA, TARDE o NOCHE.");

            List<entOperarioProduccion> existentes = datOperarioProduccion.Instancia.Listar(true);
            if (existentes.Any(x => string.Equals(x.Dni, dni, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdOperario != ent.IdOperario)))
                throw new ArgumentException("Ya existe un operario de producción registrado con el DNI " + dni + ".");

            ent.Dni = dni;
            ent.Nombres = ent.Nombres.Trim();
            ent.Apellidos = ent.Apellidos.Trim();
            ent.TurnoHabitual = turno;
        }
    }
}
