using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrabalhoElvis2.Context;
using TrabalhoElvis2.Models.ViewModels;

namespace TrabalhoElvis2.Controllers
{
    public class DashboardSindicoController : Controller
    {
        private readonly LoginContext _ctx;

        public DashboardSindicoController(LoginContext ctx)
        {
            _ctx = ctx;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TipoUsuario") != "Síndico")
                return RedirectToAction("Login", "Usuario");

            var model = new DashboardSindicoViewModel
            {
                ManutencoesPendentes = 0,
                ManutencoesUrgentes = 0,
                VistoriasAgendadas = _ctx.ChecklistsVistorias.Count(v => v.Status == "Agendada"),

                ProximaVistoria = _ctx.ChecklistsVistorias
                    .Where(v => v.Status == "Agendada")
                    .OrderBy(v => v.Data)
                    .Select(v => (DateTime?)v.Data)
                    .FirstOrDefault(),

                AvisosImportantes = 0,
                TarefasConcluidasNoMes = 0,

                ListaVistorias = _ctx.ChecklistsVistorias
                    .OrderBy(v => v.Data)
                    .Take(5)
                    .ToList(),

                Meses = new List<string> { "Mai", "Jun", "Jul", "Ago", "Set", "Out" },
                ManutencoesPorMes = new List<int> { 12, 15, 10, 18, 14, 16 }
            };

            return View(model); 
        }

    }
}
