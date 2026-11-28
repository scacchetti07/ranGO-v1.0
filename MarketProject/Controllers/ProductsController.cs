using Rango.Business.Models;
using System.Collections.Generic;


namespace Rango.App.Controllers;

public class ProductsController
{
    public static async void AddProduct(Products product, string supplyName)
    {
        //if (ProductsList.Select(p => p.Name == product.Name).FirstOrDefault()) return;

        //await Collection.InsertOneAsync(product).ConfigureAwait(false);
        //SupplyController.AddProductToSupply(product, supplyName);
        //ProductsList.Add(product);
        return;
    }

    public static async void RemoveTotalProduct(Products product, int total)
    {
        //var filter = Builders<Product>.Filter.Eq(p => p.Id, product.Id);
        //var update = Builders<Product>.Update.Inc(p => p.Total, -total);

        //var result = await Collection.UpdateOneAsync(filter, update).ConfigureAwait(false);

        //var oldProduct = ProductsList.SingleOrDefault(p => p.Id == product.Id);
        //if (!result.IsAcknowledged || result.ModifiedCount <= 0) return;

        //product.Total -= total;
        //ProductsList.Replace(oldProduct, product);
        return;
    }

    public static Products FindProduct(long gtin)
    {
        //FilterDefinition<Product> filter = Builders<Product>.Filter.Eq(p => p.Gtin, gtin);
        //return Collection.Find(filter).FirstOrDefault();
        return new Products();
    }

    public static Products FindProduct(string id) 
    {
        // Collection.Find(p => p.Id == id).FirstOrDefault(); 
        return new Products();
    }

    public static Products FindProductByNameAsync(string name)
    {
        //var filter = Builders<Product>.Filter.Eq(p => p.Name, name);
        //return Collection.Find(filter).FirstOrDefault();
        return new Products();
    }

    public static async void DeleteProduct(Products product)
    {
        //var filter = Builders<Product>.Filter.Eq(p => p.Id, product.Id);
        //await Collection.DeleteOneAsync(filter).ConfigureAwait(false);
        //ProductsList.Remove(ProductsList.SingleOrDefault(p => p.Id == product.Id));
        return;
    }

    public static async void UpdateStorage(Products prod, string supplyName)
    {
        //var filter = Builders<Product>.Filter.Eq(p => p.Id, prod.Id);
        //await Collection.ReplaceOneAsync(filter, prod).ConfigureAwait(false);
        //SupplyController.ReplaceProductToSupply(prod, supplyName);
        //ProductsList.Replace(ProductsList.SingleOrDefault(p => p.Id == prod.Id), prod);
        return;
    }

    public static List<Products> FindProductsFromSupply(Suppliers supply)
    {
        //Collection.Find(p => supply.Products.Contains(p.Id)).ToList();
        return [];
    }
}