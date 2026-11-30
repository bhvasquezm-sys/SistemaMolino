using System.Globalization;
using System.Windows.Forms;

namespace CapaPresentacion
{
    internal static class UtilidadesUI
    {
        public static bool IntentarDecimal(string texto, out decimal valor)
        {
            string normalizado = (texto ?? string.Empty).Trim().Replace(',', '.');
            return decimal.TryParse(
                normalizado,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out valor
            );
        }

        public static bool IntentarEntero(string texto, out int valor)
        {
            string normalizado = (texto ?? string.Empty).Trim();
            return int.TryParse(
                normalizado,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out valor
            );
        }

        public static void SeleccionarItemComboTexto(ComboBox combo, string valor)
        {
            if (combo == null || combo.Items.Count == 0) return;

            string buscado = (valor ?? string.Empty).Trim();
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(combo.Items[i].ToString(), buscado, System.StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            combo.SelectedIndex = 0;
        }
    }
}
