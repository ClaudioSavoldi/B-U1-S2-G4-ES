using B_U1_S2_G4_ES.Models;
using B_U1_S2_G4_ES.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace B_U1_S2_G4_ES.Controllers
{
   
    public class BigliettoController : Controller
    {
        private static List<Biglietto> list = new List<Biglietto>();

        private static List<Sala> listaSale = new List<Sala>()
        {
            new Sala
            {
                NomeSala="Nord"

            },
            new Sala
            {
                NomeSala="Sud"
            },
            new Sala
            {
                NomeSala="Est"
            }

        };
        public IActionResult Index()
        {

            var listaBiglietti = new BigliettoViewModel();

            listaBiglietti.BigliettoList = list;

            ViewBag.listaSale = listaSale;


            return View(listaBiglietti);
        }


    }
}
    

