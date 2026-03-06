using PruebaDivisas.Models;
using System.Text.Json;

namespace PruebaDivisas.Services
{
    public class GestionTransacciones
    {
        private List<LibTransaction> transactions;

        //Cargamos el JSON
        public GestionTransacciones(string rutaTransactions)
        {
            var json = File.ReadAllText(rutaTransactions);

            var datos = JsonSerializer.Deserialize<List<LibTransaction>>(json);

            if (datos != null)
                transactions = datos;
            else
                transactions = new List<LibTransaction>();
        }

        public List<LibTransaction> GetTransactions()
        {
            return transactions;
        }

        //BUSCAMOS POR SKU
        public List<LibTransaction> GetBySku(string sku)
        {
            var resultado = new List<LibTransaction>();

            foreach (var t in transactions)
            {
                //Evitamos la comparacion entre minuscula y mayuscula, usamos este metodo para no saturar la memoria
                if (t.sku.Equals(sku, StringComparison.OrdinalIgnoreCase))
                {
                    resultado.Add(t);
                }
            }

            return resultado;
        }
    }
}