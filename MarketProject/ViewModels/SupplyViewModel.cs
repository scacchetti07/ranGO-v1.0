using System.Collections.Generic;
using System.Linq;
using Rango.Business.Models;
using Rango.App.Controllers;

namespace Rango.App.ViewModels;

public class SupplyViewModel : ViewModelBase
{
    public static SupplyDataGrid SuppliesToDataGrid(Suppliers supply)
    {
        //List<Products> supplyProducts = ProductsController.FindProductsFromSupply(supply);
        //var products = supplyProducts.Any()
        //    ? supplyProducts.Take(2).Select(p => p.Name).Aggregate((sum, current) => sum + ", " + current)+"..."
        //    : string.Empty;

        //return new SupplyDataGrid(supply.Cnpj, supply.Name, supply.Phone, supply.Cep,
        //    products, $"{supply.Deadline} dias");
        return new SupplyDataGrid("", "", "", "", "", "");
    }
}

public record SupplyDataGrid(string Cnpj, string Name, string Phone, string Cep, string Products, string Date);