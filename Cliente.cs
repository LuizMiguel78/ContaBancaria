using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fase5
{
    public abstract class Cliente()
    {
        public string nome { get; set; }
        public string endereco { get; set; }
        public string email { get; set; }

        public string exibirDocumento { get; set; }
    }
}