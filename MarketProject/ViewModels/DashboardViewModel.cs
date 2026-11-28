using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Rango.App.Controllers;
using Rango.App.Controls;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

public class DashboardViewModel
{
   // TODO(remap): Database não existe mais - propriedades mantidas para o binding do DashboardView.axaml
   // public Suppliers CurrentSupply { get; set; } = Database.SupplyList.FirstOrDefault(s => s.InDeliver);
  //  public List<Dishes> MostRecentlyFood { get; set; } = Database.FoodsMenuList.TakeLast(3).ToList();
    public Suppliers CurrentSupply { get; set; }
    public List<Dishes> MostRecentlyFood { get; set; } = new();
    
}