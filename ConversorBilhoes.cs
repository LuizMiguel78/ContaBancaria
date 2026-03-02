using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fase5
{
    public class ConversorBilhoes : ConversorGrandezas
    {
        public decimal Converter(decimal valor)
        {
            return valor * 1000000000;
        }
        public string ObterValor()
        {
            return "Bi";
        }
    }
}
