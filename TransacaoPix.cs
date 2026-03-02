using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fase5
{
    public class TransacaoPix : Transacao
    {
        public string chavePix { get; set; }

        public virtual bool Validar()
        {
            return base.Validar() && _valor > 0 && _valor < 10000;
        }
    }
}
