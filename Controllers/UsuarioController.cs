using Microsoft.AspNetCore.Mvc;
using TrabalhoElvis2.Context;
using TrabalhoElvis2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TrabalhoElvis2.Models.ViewModels;

namespace TrabalhoElvis2.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly LoginContext _context;

        public UsuarioController(LoginContext context)
        {
            _context = context;
        }
        //  TELA DE CADASTRo
        public IActionResult Cadastrar()
        {
            bool existeAdmin = _context.Usuarios.Any(u => u.TipoUsuario == "Administrador");

            if (existeAdmin)
            {
                var tipo = HttpContext.Session.GetString("TipoUsuario");
                if (tipo != "Administrador")
                    return RedirectToAction("Login");
            }
            return View();

        }
        [HttpPost]
        public IActionResult Cadastrar(Usuario usuario)
        {
            try
            {
                bool existeAdminAntes = _context.Usuarios.Any(u => u.TipoUsuario == "Administrador");
                var tipoSessao = HttpContext.Session.GetString("TipoUsuario");

                // Bloqueia cadastro se já existe admin e quem envia não é admin
                if (existeAdminAntes && tipoSessao != "Administrador")
                {
                    TempData["MensagemErro"] = "Apenas administradores podem cadastrar novos usuários.";
                    return RedirectToAction("Login");
                }

                if (!ModelState.IsValid)
                    return View(usuario);

                // Todo usuário novo começa ativo
                usuario.Ativo = true;
                usuario.TipoUsuario = usuario.TipoUsuario?.Trim() ?? string.Empty;

                //  CADASTRO DE SÍNDICO
                if (usuario.TipoUsuario == "Síndico")
                {
                    var condomino = new Condomino
                    {
                        NomeCompleto = usuario.NomeCompleto,
                        Email = usuario.Email,
                        Telefone = usuario.Telefone,
                        Tipo = "Síndico",
                        Ativo = true
                    };

                    _context.Condominos.Add(condomino);
                    _context.SaveChanges();

                    _context.Usuarios.Add(usuario);
                    _context.SaveChanges();

                    TempData["MensagemSucesso"] = "Síndico cadastrado com sucesso!";
                    return RedirectToAction("Gerenciar");
                }
                //  CADASTRO DE MORADOR
                if (usuario.TipoUsuario == "Morador")
                {
                    var condomino = new Condomino
                    {
                        NomeCompleto = usuario.NomeCompleto,
                        Email = usuario.Email,
                        Telefone = usuario.Telefone,
                        Tipo = "Locatario",
                        Ativo = true
                    };

                    _context.Condominos.Add(condomino);
                    _context.SaveChanges();

                    _context.Usuarios.Add(usuario);
                    _context.SaveChanges();

                    TempData["MensagemSucesso"] = "Morador cadastrado com sucesso!";
                    return RedirectToAction("Gerenciar");
                }

                //  CADASTRO DO ADMINISTRADOR
                if (usuario.TipoUsuario == "Administrador")
                {
                    usuario.Ativo = true;

                    // se o nome do administrador não foi preenchido, usar NomeCompleto
                    if (string.IsNullOrWhiteSpace(usuario.NomeAdministrador))
                        usuario.NomeAdministrador = usuario.NomeCompleto;

                    _context.Usuarios.Add(usuario);
                    _context.SaveChanges();

                    // SE FOR O PRIMEIRO ADMIN → LOGIN AUTOMÁTICO
                    if (!existeAdminAntes)
                    {
                        HttpContext.Session.SetString("TipoUsuario", usuario.TipoUsuario);
                        HttpContext.Session.SetString("NomeUsuario", usuario.NomeCompleto ?? usuario.NomeAdministrador);
                        HttpContext.Session.SetInt32("IdUsuario", usuario.Id);


                        return RedirectToAction("Index", "Dashboard");
                    }

                    TempData["MensagemSucesso"] = "Administrador cadastrado com sucesso!";
                    return RedirectToAction("Gerenciar");
                }
                throw new Exception("Tipo de usuário inválido.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Erro ao salvar: {ex.Message}");
                return View(usuario);
            }
        }

        //  DESATIVAR conta
        public IActionResult Desativar(int id)
        {
            var usuario = _context.Usuarios.Find(id);

            if (usuario == null)
            {
                TempData["MensagemErro"] = "Usuário não encontrado.";
                return RedirectToAction("Gerenciar");
            }

            usuario.Ativo = false;
            _context.SaveChanges();

            TempData["MensagemSucesso"] = "Usuário desativado!";
            return RedirectToAction("Gerenciar");
        }



        // ========================================
        //  ATIVAR
        // ========================================
        public IActionResult Ativar(int id)
        {
            var usuario = _context.Usuarios.Find(id);

            if (usuario == null)
            {
                TempData["MensagemErro"] = "Usuário não encontrado.";
                return RedirectToAction("Gerenciar");
            }

            usuario.Ativo = true;
            _context.SaveChanges();

            TempData["MensagemSucesso"] = "Usuário ativado!";
            return RedirectToAction("Gerenciar");
        }
        //  LOGIN GET

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(string email, string senha, string tipoUsuario)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(senha) ||
                string.IsNullOrWhiteSpace(tipoUsuario))
            {
                ViewBag.Erro = "Preencha todos os campos!";
                return View();
            }

            var usuario = _context.Usuarios
                .ToList()
                .FirstOrDefault(u =>
                    u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                    u.Senha == senha &&
                    u.TipoUsuario == tipoUsuario
                );

            if (usuario == null)
            {
                TempData["MensagemErro"] = "E-mail, senha ou tipo incorretos.";
                return View();
            }

            if (!usuario.Ativo)
            {
                TempData["MensagemErro"] = "Sua conta está inativa. Contate o administrador.";
                return View();
            }

            string nomeSessao = usuario.NomeCompleto;

            if (!string.IsNullOrWhiteSpace(usuario.NomeAdministrador))
                nomeSessao = usuario.NomeAdministrador;

            // Seta sessão corretamente
            HttpContext.Session.SetString("TipoUsuario", usuario.TipoUsuario);
            HttpContext.Session.SetString("NomeUsuario", nomeSessao);
            HttpContext.Session.SetInt32("IdUsuario", usuario.Id);


            return usuario.TipoUsuario switch
            {
                "Administrador" => RedirectToAction("Index", "Dashboard"),
                "Síndico" => RedirectToAction("Index", "DashboardSindico"),
                "Morador" => RedirectToAction("Index", "DashboardMorador"),
                _ => RedirectToAction("Login")
            };

        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Gerenciar()
        {
            var tipo = HttpContext.Session.GetString("TipoUsuario");
            if (tipo != "Administrador")
                return RedirectToAction("Login");

            var usuarios = _context.Usuarios.ToList();
            return View(usuarios);
        }


        //  INTERFACES

        public IActionResult InterfaceSindico()
        {
            if (HttpContext.Session.GetString("TipoUsuario") != "Síndico")
                return RedirectToAction("Login");

            var vm = new DashboardSindicoViewModel();

            // ======================
            // VISTORIAS
            // ======================
            vm.VistoriasAgendadas = _context.ChecklistsVistorias
                .Count(v => v.Status == "Agendada");

            vm.ProximaVistoria = _context.ChecklistsVistorias
                .Where(v => v.Status == "Agendada")
                .OrderBy(v => v.Data)
                .Select(v => v.Data)
                .FirstOrDefault();

            vm.ListaVistorias = _context.ChecklistsVistorias
                .Where(v => v.Status == "Agendada")
                .OrderBy(v => v.Data)
                .Take(5)
                .ToList();


            // ======================
            // MANUTENÇÕES (quando implementar model)--------------------+
            // ======================
            // vm.ManutencoesPendentes = _context.Manutencoes
            //     .Count(m => m.Status == "Pendente");

            // vm.ManutencoesUrgentes = _context.Manutencoes
            //     .Count(m => m.Prioridade == "Alta");

            // vm.ListaManutencoesUrgentes = _context.Manutencoes
            //     .Where(m => m.Prioridade == "Alta")
            //     .OrderBy(m => m.DataCriacao)
            //     .Take(5)
            //     .ToList();


            // ======================
            // AVISOS / LEMBRETES (quando implementar)
            // ======================
            // vm.AvisosImportantes = _context.Avisos
            //     .Count(a => a.Tipo == "Importante");

            // vm.ListaAvisos = _context.Avisos
            //     .OrderByDescending(a => a.DataCriacao)
            //     .Take(5)
            //     .ToList();


            // ======================
            // GRÁFICO DE MANUTENÇÕES 
            // ======================
            // vm.Meses = new List<string> { "Jan", "Fev", "Mar", "Abr", "Mai", "Jun" };

            // vm.ManutencoesPorMes = vm.Meses
            //     .Select(m => _context.Manutencoes
            //         .Where(x => x.DataCriacao.ToString("MMM") == m)
            //         .Count())
            //     .ToList();


            return View(vm);
        }

        public IActionResult InterfaceMorador()
        {
            var usuarioId = HttpContext.Session.GetInt32("IdUsuario");

            if (usuarioId == null)
                return RedirectToAction("Login");

            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Id == usuarioId);

            return View(usuario);
        }


    }
}
