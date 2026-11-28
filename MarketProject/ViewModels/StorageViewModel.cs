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
using Rango.Business.Enums;
using Rango.App.Views;
using ReactiveUI;

namespace Rango.App.ViewModels;

public class StorageViewModel : ReactiveObject
{
    // TODO(remap): MinMaxOptions não existe mais -> substituído temporariamente por LimitsContext
    //public static ProductDataGrid ProductToDataGrid(Products prod, MinMaxOptions options)
    public static ProductDataGrid ProductToDataGrid(Products prod, LimitsContext options)
    {
        //double min = 0, max = 0;
        //switch (options)
        //{
        //    case MinMaxOptions.Weekdays:
        //        min = prod.Weekdays.MinLimit;
        //        max = prod.Weekdays.MaxLimit;
        //        break;
        //    case MinMaxOptions.Weekends:
        //        min = prod.Weekends.MinLimit;
        //        max = prod.Weekends.MaxLimit;
        //        break;
        //    case MinMaxOptions.Events:
        //        min = prod.Events.MinLimit;
        //        max = prod.Events.MaxLimit;
        //        break;
        //}

        //string supplyName = SupplyController.GetSupplyNameByProduct(prod);

        //return new ProductDataGrid(prod.Gtin, prod.Name, prod.Total, supplyName, min, max);
        return new ProductDataGrid(0, prod?.Name ?? string.Empty, 0, string.Empty, 0, 0);
    }
}

public record ProductDataGrid(long Gtin, string Name, int Total, string Supply, int Min, int Max);
