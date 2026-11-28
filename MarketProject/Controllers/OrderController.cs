using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using DynamicData;
using Rango.App.Controls;
using Rango.Business.Enums;
using Rango.Business.Models;

namespace Rango.App.Controllers;

public class OrderController
{
    public static async void AddNewOrder(Orders order)
    {
        //await Collection.InsertOneAsync(order);
        //OrdersList.Add(order);
        return;
    }

    public static Orders FindOrders(string id)
    {
        //var filter = Builders<Orders>.Filter.Eq(o => o.Id, id);
        //return Collection.Find(filter).FirstOrDefault();
        return new Orders();
    }
    public static async Task<List<Orders>> FindOrders(OrderStatusEnum orderStatus)
    {
        //var filter = Builders<Orders>.Filter.Eq(o => o.OrderStatus, orderStatus);
        //return await Collection.Find(filter).ToListAsync();
        return new List<Orders>();
    }

    public static async Task<List<Orders>> FindOrders()
    {
        // await Collection.Find(Builders<Orders>.Filter.Empty).ToListAsync();
        return new List<Orders>();
    }
    public static async void EditOrder(Orders order)
    {
        //var filter = Builders<Orders>.Filter.Eq(o => o.Id, order.Id);
        //await Collection.ReplaceOneAsync(filter, order);
        //OrdersList.Replace(OrdersList.SingleOrDefault(o => o.Id == order.Id), order);
        return;
    }
    public static async void DeleteClosedOrders()
    {
        //await Collection.DeleteManyAsync(o => o.OrderStatus == OrderStatusEnum.Closed).ConfigureAwait(false);
        //OrdersList.Remove(OrdersList.Where(o => o.OrderStatus == OrderStatusEnum.Closed).ToList());
        return;
    }
}