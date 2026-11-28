using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rango.Business.Models;

public class Addresses
{
    public Guid Id { get; internal set; }

    [StringLength(8)]
    public string? Cep { get; set; }
    public string? Name { get; set; }
    public string? Neighboorhood { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? Complement { get; set; }

    [StringLength(5)]
    public string? Number { get; set; }

    public List<Suppliers> Suppliers { get; set; }

    public Addresses()
    {
        Id = Guid.NewGuid();
    }
}
