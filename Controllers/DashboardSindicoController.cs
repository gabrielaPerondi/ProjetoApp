using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TrabalhoElvis2.Context;

namespace ProjetoVizinhApp.Controllers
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
            // --- Dados reais disponíveis ---
            ViewBag.VistoriasAgendadas = _ctx.ChecklistsVistorias
                .Where(v => v.Status == "Agendada")
                .OrderBy(v => v.Data)
                .Take(3)
                .ToList();

            ViewBag.ManutencoesPendentes = 3;   // ← quando implementar, troca pelo banco
            ViewBag.ManutencoesUrgentes = 2;

            ViewBag.Avisos = new List<dynamic>() {
                new { Titulo = "Manutenção Preventiva", Data = DateTime.Now.AddDays(-3), Descricao = "Agendar manutenção do sistema de incêndio." },
                new { Titulo = "Assembleia Geral", Data = DateTime.Now.AddDays(-4), Descricao = "Preparar documentos da pauta." }
            };

            return View();
        }
    }
}