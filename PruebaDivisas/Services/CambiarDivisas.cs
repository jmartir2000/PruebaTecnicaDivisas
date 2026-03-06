using PruebaDivisas.Models;
using System.Globalization;
using System.Text.Json;

namespace PruebaDivisas.Services
{
    public class CambiarDivisas
    {
        private List<LibRate> rates;

        //Primero cargamos los datos desde el JSON y lo almacenamos en rates
        public CambiarDivisas(string rutaRates)
        {
            var json = File.ReadAllText(rutaRates);

            var datos = JsonSerializer.Deserialize<List<LibRate>>(json);

            if (datos != null)
                rates = datos;
            else
                rates = new List<LibRate>();
        }

        //Vamos a hacerlo con 2 bucles, primero si encuentra el resultado sale, si no lo encuentra
        //pasamos al segundo bucle a la inversa.
        public decimal GetCambio(decimal cantidad, string origen, string destino)
        {
            decimal? resultado = null;

            if (origen == destino)
                return cantidad;

            foreach (var rate in rates)
            {
                if (rate.from.Equals(origen, StringComparison.OrdinalIgnoreCase) &&
                    rate.to.Equals(destino, StringComparison.OrdinalIgnoreCase))
                {
                    //En monedas es importante el redondeo en cada operación
                    var valor = decimal.Parse(rate.rate, CultureInfo.InvariantCulture);
                    resultado = Redondear(cantidad * valor);
                    break;
                }
            }

            //Si hay conversión, se devuelve, si no, vamos a la inversa
            if (resultado != null)
                return resultado.Value;

            //Inversa
            foreach (var rate in rates)
            {
                if (rate.from.Equals(destino, StringComparison.OrdinalIgnoreCase) &&
                    rate.to.Equals(origen, StringComparison.OrdinalIgnoreCase))
                {
                    var valor = decimal.Parse(rate.rate, CultureInfo.InvariantCulture);
                    resultado = Redondear(cantidad / valor);
                    break;
                }
            }

            if (resultado != null)
                return resultado.Value;

            throw new Exception("No se encontró conversión");
        }

        //cargar moneda
        public List<string> GetMoneda()
        {
            var origen = rates.Select(r => r.from);
            var destino = rates.Select(r => r.to);

            var monedas = origen
                .Union(destino)
                .Distinct()
                .ToList();

            return monedas;
        }

        //funcion basica de redondeo
        private decimal Redondear(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.ToEven);
        }
    }
}