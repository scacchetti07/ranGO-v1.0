using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rango.Business.Interfaces.Services;

public interface ISupplierServices
{
    Task<dynamic> ConsultaCNPJ(string cnpj);
    Task<dynamic> ValidarCEP(string cep);
}
