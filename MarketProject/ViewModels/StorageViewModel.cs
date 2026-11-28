using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Platform;
using Rango.App.Controllers;
using Rango.Business.Models;
using Rango.App.Views;
using ReactiveUI;

namespace Rango.App.ViewModels;

public class StorageViewModel : ReactiveObject
{

    public static ProductDataGrid ProductToDataGrid(Products prod, MinMaxOptions options)
    {
        int min = 0, max = 0;
        switch (options)
        {
            case MinMaxOptions.Weekdays:
                min = prod.Weekdays.Min;
                max = prod.Weekdays.Max;
                break;
            case MinMaxOptions.Weekends:
                min = prod.Weekends.Min;
                max = prod.Weekends.Max;
                break;
            case MinMaxOptions.Events:
                min = prod.Events.Min;
                max = prod.Events.Max;
                break;
        }

        string supplyName = SupplyController.GetSupplyNameByProduct(prod);
        
        return new ProductDataGrid(prod.Gtin, prod.Name, prod.Total, supplyName, min, max);
    }
}

public record ProductDataGrid(long Gtin, string Name, int Total, string Supply, int Min, int Max);

public enum MinMaxOptions
{
    Weekdays,
    Weekends,
    Events
}