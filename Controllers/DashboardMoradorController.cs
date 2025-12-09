using Microsoft.AspNetCore.Mvc;
using TrabalhoElvis2.Context;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace TrabalhoElvis2.Controllers
{
    public class DashboardMoradorController : Controller
    {
        private readonly LoginContext _context;

        public DashboardMoradorController(LoginContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var usuarioId = HttpContext.Session.GetInt32("IdUsuario");

            if (usuarioId == null)
                return RedirectToAction("Login", "Usuario");

 
            // 1BUSCAR O MORADOR
        
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Id == usuarioId);
            var condomino = _context.Condominos.FirstOrDefault(c => c.Email == usuario.Email);

            if (condomino == null)
                return Content("Morador não possui cadastro de condômino.");
            // IMÓVEL DO MORADOR
            var imovel = _context.Imoveis
                .FirstOrDefault(i => i.CondominoId == condomino.Id);

            ViewBag.Imovel = imovel;

            // 3️⃣ CONTRATO DO IMÓVEL
            var contrato = _context.Contratos
                .FirstOrDefault(c => c.ImovelId == imovel.Id);

            ViewBag.Contrato = contrato;

            // 4️⃣ BOLETOS DO CONTRATO
            var boletos = _context.Boletos
                .Where(b => b.ContratoId == contrato.Id)
                .OrderBy(b => b.Vencimento)
                .ToList();

            ViewBag.Boletos = boletos;

            // RESUMOS
            ViewBag.TotalBoletos = boletos.Count;
            ViewBag.BoletosPendentes = boletos.Count(b => b.Status == "Pendente");
            ViewBag.BoletosPagos = boletos.Count(b => b.Status == "Pago");

            ViewBag.ValorTotal = boletos.Sum(b => b.Valor);
            ViewBag.ValorPago = boletos.Where(b => b.Status == "Pago").Sum(b => b.Valor);
            ViewBag.ValorPendente = boletos.Where(b => b.Status != "Pago").Sum(b => b.Valor);

            return View();
        }

    }
}
