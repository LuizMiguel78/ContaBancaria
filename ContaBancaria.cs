using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fase5
{
    public abstract class ContaBancaria
    {
        public string agencia { get; set; }
        public Cliente Titular { get; set; }
        public string numeroConta { get; set; }
        public decimal saldo { get; protected set; }
        public abstract void CalcularTarifa();
    }
   
}

