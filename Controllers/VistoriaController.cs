using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Trabalho.Models;

namespace Trabalho.Controllers
{
    public class VistoriaController : Controller
    {
        // Apenas redireciona para a lista do checklist
        public IActionResult Index()
        {
            return RedirectToAction("Lista", "Checklist");
        }
    }
}