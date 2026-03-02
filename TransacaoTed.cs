using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fase5
{
    public class TransacaoTed : Transacao
    {
        public override bool Validar()
        {
            return base.Validar() && _valor > 50000;
        }
    }
}
