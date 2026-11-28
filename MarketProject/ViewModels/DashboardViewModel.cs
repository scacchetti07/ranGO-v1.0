using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Rango.App.Controllers;
using Rango.App.Controls;
using Rango.Business.Models;
using MongoDB.Driver;

namespace Rango.App.ViewModels;

public class DashboardViewModel
{
    public Suppliers CurrentSupply { get; set; } = Database.SupplyList.FirstOrDefault(s => s.InDeliver);
    public List<Dishes> MostRecentlyFood { get; set; } = Database.FoodsMenuList.TakeLast(3).ToList();
    
}