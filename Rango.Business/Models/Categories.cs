using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rango.Business.Models;

public class Categories
{
    public Guid Id { get; internal set; }
    public string? Name { get; set; }
    public DateOnly CreatedAt { get; set; }
}
