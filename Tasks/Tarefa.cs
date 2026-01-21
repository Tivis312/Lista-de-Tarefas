using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks
{
    class Tarefa
    {
        public string Descricao { get; set; }
        public bool Concluida { get; set; }

        public Tarefa(string descricao)
        {
            Descricao = descricao;
            Concluida = false;
        }

        public override string ToString()
        {
            string status = Concluida ? "[X]" : "[ ]";
            return $"{status} {Descricao}";
        }
    }

}
