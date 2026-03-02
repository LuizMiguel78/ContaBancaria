using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fase5
{
    public interface ConversorGrandezas
    {
        decimal Converter(decimal valor);
        string ObterValor();

    }
}
