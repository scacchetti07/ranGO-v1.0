using System;
using Newtonsoft.Json;
using Rango.Business.ValueObjects;

namespace Rango.Business.Models;

public class Products
{
    public Guid Id { get; internal set; }
    public long Gtin { get; set; }
    public string Measure { get; set; }
    public double Price { get; set; }
    public string? Description { get; set; }
    public string Name { get; set; }
    public int Total { get; set; }
    public DateTime Validity { get; set; }
    public ProductLimits? Weekdays { get; set; }
    public ProductLimits? Weekends { get; set; }
    public ProductLimits? Events { get; set; }
}