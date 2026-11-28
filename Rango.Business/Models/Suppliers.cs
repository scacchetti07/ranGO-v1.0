using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Reflection;
using Rango.Business.Enums;

namespace Rango.Business.Models;

public class Suppliers
{
    public Guid Id { get; internal set; }
    public string? Cnpj { get; set; }
    public string? Email { get; set; }
    public string? LegalName { get; set; }
    public string? DisplayName { get; set; }
    public string? PhoneNumber { get; set; }
    public int Deadline { get; set; }
    public SupplierStatus Status { get; set; }
    public Restaurants? Restaurant { get; set; }
    public bool IsDeleted { get; set; }
    public List<Addresses>? Addresses { get; set; }
    public Suppliers()
    {
        Id = Guid.NewGuid();
        IsDeleted = false;
    }
}