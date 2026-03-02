using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fase5
{
    public class PessoaJuridica() : Cliente
    {
        public string cnpj { get; set; }
        public string razaoSocial
        {
            get; set;
        }
    }
    }
