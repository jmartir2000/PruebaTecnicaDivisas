using Microsoft.AspNetCore.Mvc;
using PruebaDivisas.Services;

namespace PruebaDivisas.Controllers
{
    [ApiController]
    [Route("api")]
    public class DivisasController : ControllerBase
    {
        private CambiarDivisas cambiarDivisas;
        private GestionTransacciones gestionTransacciones;

        public DivisasController()
        {
            //Cargamos los datos
            cambiarDivisas = new CambiarDivisas("Data/rates.json");
            gestionTransacciones = new GestionTransacciones("Data/transactions.json");
        }

        //Nuestra ruta de consulta para rates
        [HttpGet("rates")]
        public ActionResult GetRates()
        {
            var monedas = cambiarDivisas.GetMoneda();
            return new JsonResult(monedas);
        }
        //La ruta para transacciones
        [HttpGet("transactions")]
        public ActionResult GetTransactions()
        {
            var transacciones = gestionTransacciones.GetTransactions();
            return new JsonResult(transacciones);
        }

        //Y la ruta por SKU
        [HttpGet("products/{sku}")]
        public ActionResult GetProduct(string sku)
        {
            var lista = gestionTransacciones.GetBySku(sku);

            decimal total = 0;

            var resultado = new List<object>();

            foreach (var t in lista)
            {
                var amount = decimal.Parse(t.amount, System.Globalization.CultureInfo.InvariantCulture);

                var valorEur = cambiarDivisas.GetCambio(amount, t.currency, "EUR");

                total += valorEur;

                resultado.Add(new
                {
                    sku = t.sku,
                    amount = valorEur,
                    currency = "EUR"
                });
            }

            total = Math.Round(total, 2, MidpointRounding.ToEven);

            var respuesta = new
            {
                sku = sku,
                currency = "EUR",
                total = total,
                transactions = resultado
            };

            return new JsonResult(respuesta);
        }

        [HttpGet("convert")]
        public ActionResult Convert(string from, string to, decimal amount)
        {
            var resultado = cambiarDivisas.GetCambio(amount, from, to);

            return new JsonResult(new
            {
                from = from,
                to = to,
                amount = amount,
                result = resultado
            });
        }
    }
}