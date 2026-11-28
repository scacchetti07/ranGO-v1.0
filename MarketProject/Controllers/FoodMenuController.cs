using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Media;
using DynamicData;
using Rango.App.Controls;
using Rango.Business.Enums;
using Rango.Business.Models;

namespace Rango.App.Controllers;

public class FoodMenuController
{
    public static async void AddNewFoodMenu(Dishes food)
    {
        //await Collection.InsertOneAsync(food);
        //FoodsMenuList.Add(food);
        return;
    }

    public static async Task<List<Dishes>> FindFoodMenu(FoodTypesEnum foodType)
    {
        //var filter = Builders<Foods>.Filter.Eq(fm => fm.FoodTypes, foodType);
        return new List<Dishes>(); 
    }

    public static List<Dishes> FindFoodMenu()
        => new List<Dishes>();
    public static async Task<Dishes> FindFoodMenu(string id)
        => new Dishes();
    public static async Task<Dishes> FindFoodMenuByNameAsync(string name)
        => new Dishes();

    public static Dishes FindFoodMenuByName(string name)
        => new Dishes();

    public static async Task<IEnumerable<Dishes>> FindFoodsByOrders(IEnumerable<string> foods)
    {
        return new List<Dishes>();
    }

    public static async void EditFoodMenu(Dishes food)
    {
        //var filter = Builders<Foods>.Filter.Eq(fm => fm.Id, food.Id);
        //await Collection.ReplaceOneAsync(filter, food);
        //FoodsMenuList.Replace(FoodsMenuList.SingleOrDefault(fm => fm.Id == food.Id), food);
        return;
    }

    public static async void DeleteFoodMenu(Dishes food)
    {
        //var filter = Builders<Foods>.Filter.Eq(fm => fm.Id, food.Id);
        //await Collection.DeleteOneAsync(filter);
        //FoodsMenuList.Remove(food);
        return;
    }

}