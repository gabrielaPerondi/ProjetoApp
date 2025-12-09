using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrabalhoElvis2.Models;

namespace TrabalhoElvis2.Models.ViewModels
{
    public class DashboardSindicoViewModel
    {
        public int ManutencoesPendentes { get; set; }
        public int ManutencoesUrgentes { get; set; }
        public int VistoriasAgendadas { get; set; }
        public DateTime? ProximaVistoria { get; set; }
        public int AvisosImportantes { get; set; }
        public int TarefasConcluidasNoMes { get; set; }

        public List<ChecklistVistoria> ListaVistorias { get; set; } = new();
        // public List<Manutencao> ListaManutencoesUrgentes { get; set; } = new();
        // public List<Aviso> ListaAvisos { get; set; } = new();

        public List<int> ManutencoesPorMes { get; set; } = new();
        public List<string> Meses { get; set; } = new();
    }
}






