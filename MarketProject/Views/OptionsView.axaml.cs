using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Rango.App.ViewModels;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using ExCSS;
using Rango.App.Controls;
using Rango.Business.Models;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using Newtonsoft.Json;
using HorizontalAlignment = Avalonia.Layout.HorizontalAlignment;
using Timer = System.Timers.Timer;
using VerticalAlignment = Avalonia.Layout.VerticalAlignment;


namespace Rango.App.Views;

public partial class OptionsView : UserControl
{
    // Acrescentar no caminho da backup, a data atual e uma pasta respectiva.
    private const string BackupPath = @"C:\ranGO\Backup";
    
    private RestoringData_MsgBox loading = new();
    private Timer _timer = new();
    private int _time = 80;

    private readonly List<string> _backupFilesName = new()
    {
        "supplys.json", "products.json",
        "orders.json", "foodMenu.json"
    };

    private readonly string Today = DateTime.Now.ToShortDateString().Replace('/', '.');

    public OptionsView()
    {
        InitializeComponent();
    }

    private void RestoreButton_OnClick(object sender, RoutedEventArgs e)
    {
        // TODO: Restaurar backup: abrir FolderPicker em BackupPath, exibir ShowLoadingScreen(folder.Name), ler cada arquivo de
        //       _backupFilesName (JSON), substituir os dados de Suppliers/Products/Orders/Dishes no banco e notificar as telas para recarregar.
    }

    private void ShowLoadingScreen(string folder)
    {
        loading.DateLabel.Content = $"Importando dados de {folder!.Replace('.', '/')}";
        loading.ShowDialog((Window)Parent!.Parent!.Parent!.Parent!);
        worker_Declaring();
    }

    private void worker_Declaring()
    {
        BackgroundWorker worker = new();
        worker.WorkerReportsProgress = true;
        worker.DoWork += worker_DoWork;
        worker.ProgressChanged += worker_ProgressChanged;
        worker.RunWorkerAsync();
    }

    private void worker_DoWork(object sender, DoWorkEventArgs e)
    {
        for (int i = 0; i <= 100; i++)
        {
            (sender as BackgroundWorker)?.ReportProgress(i);
            Thread.Sleep(_time);
        }
    }

    private void worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
    {
        loading.RestoringProgressBar.Value = e.ProgressPercentage;

        if (loading.RestoringProgressBar.Value != 100) return;
        loading.Hide();
        loading.RestoringProgressBar.Value = 0;

    }
    
}