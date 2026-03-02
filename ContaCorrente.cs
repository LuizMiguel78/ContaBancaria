using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fase5
{
    public  class ContaCorrente : ContaBancaria
    {


        public override void CalcularTarifa() => saldo -= 15.00m;


    }
}
