using Rango.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rango.Business.Models;

public class ProductLimits
{
    public Guid Id { get; set; }
    public required Products Product { get; set; }
    public double MinLimit { get; set; }
    public double MaxLimit { get; set; }
    public LimitsContext Context { get; set; }

    public ProductLimits()
    {
        Id = Guid.NewGuid();
        Context = LimitsContext.WEEKEDAYS;
    }
}
