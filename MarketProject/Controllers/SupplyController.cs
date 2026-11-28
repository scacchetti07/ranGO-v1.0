using Rango.Business.Models;
using System.Collections.Generic;

namespace Rango.App.Controllers;

public class SupplyController
{
    public static async void AddNewSupply(Suppliers supply)
    {
        //await Collection.InsertOneAsync(supply).ConfigureAwait(false);
        //SupplyList.Add(supply);
        return;
    }

    public static Suppliers FindSupplyByCnpj(string cnpj)
    {
        //Collection.Find(s => s.Cnpj == cnpj).FirstOrDefault();
        return new Suppliers(); 
    }
    public static Suppliers FindSupplyByName(string name)
    {
        // Collection.Find(s => s.Name == name).FirstOrDefault();
        return new Suppliers();
    }
    public static Suppliers FindSupply(string id)
    {
        // Collection.Find(s => s.Id == id).FirstOrDefault();
        return new Suppliers();
    }
    public static List<Suppliers> FindSupply() 
    {
        // Collection.Find(FilterDefinition<Supply>.Empty).ToList();
        return [];
    }


    public static async void DeleteSupply(Suppliers supply)
    {
        //var filter = Builders<Supply>.Filter.Eq(p => p.Id, supply.Id);
        //await Collection.DeleteOneAsync(filter).ConfigureAwait(false);

        //SupplyList.Remove(SupplyList.SingleOrDefault(s => s.Id == supply.Id));
        return;
    }

    public static async void UpdateSupply(Suppliers newSupply)
    {
        //var filter = Builders<Supply>.Filter.Eq(s => s.Id, newSupply.Id);
        //await Collection.ReplaceOneAsync(filter, newSupply);
        //SupplyList.Replace(SupplyList.SingleOrDefault(s => s.Id == newSupply.Id), newSupply);
        return;
    }

    public static string GetSupplyNameByProduct(Products product)
    {
        // var supply = Collection.Find(s => s.Products.Contains(product.Id)).FirstOrDefault();
        // supply?.Name != null ? supply.Name : "Fornecedor Teste"; 
        // return supply?.Name ?? "Fornecedor Teste";
        return string.Empty;
    }

    public static void AddProductToSupply(Products product, string supplyName)
    {
        //Suppliers supply = Collection.Find(s => s.Name == supplyName).FirstOrDefault();
        //if (supply is null) return;
        //supply.Products.Add(product.Id);
        //Collection.ReplaceOne(s => s.Id == supply.Id, supply);

        return;
    }

    public static void ReplaceProductToSupply(Products product, string supplyName)
    {
        //var currentSupply = Collection.Find(s => s.Products.Contains(product.Id)).FirstOrDefault();
        //currentSupply?.Products.Remove(product.Id);

        //var newSupply = Collection.Find(s => s.Name == supplyName).FirstOrDefault();
        //if (newSupply is null) return;
        //newSupply.Products.Add(product.Id);

        //Collection.ReplaceOne(s => s.Id == newSupply.Id, newSupply);
        //if (currentSupply is not null)
        //    Collection.ReplaceOne(s => s.Id == currentSupply.Id, currentSupply);

        return;
    }
}