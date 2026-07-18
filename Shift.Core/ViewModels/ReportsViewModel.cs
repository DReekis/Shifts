using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shift.Core.Models;
using Shift.Core.Services;

namespace Shift.Core.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly IReportService _reportService;
    private readonly ShellViewModel _shell;

    [ObservableProperty]
    private DateTimeOffset _startDate;

    [ObservableProperty]
    private DateTimeOffset _endDate;

    [ObservableProperty]
    private int _selectedReportIndex = 0; // 0=Purchase, 1=Sales, 2=Outstanding, 3=Stock

    public ObservableCollection<RegisterReportLineModel> RegisterData { get; } = new();
    public ObservableCollection<OutstandingReportLineModel> OutstandingData { get; } = new();
    public ObservableCollection<StockSummaryLineModel> StockData { get; } = new();

    public ReportsViewModel(IReportService reportService, ShellViewModel shell)
    {
        _reportService = reportService;
        _shell = shell;
        
        var today = DateTimeOffset.Now;
        EndDate = today;
        StartDate = new DateTimeOffset(today.Year, today.Month, 1, 0, 0, 0, today.Offset);
    }

    [RelayCommand]
    private async Task RunReportAsync()
    {
        if (_shell.SelectedBusiness == null) return;
        var bizId = _shell.SelectedBusiness.Id;

        RegisterData.Clear();
        OutstandingData.Clear();
        StockData.Clear();

        if (SelectedReportIndex == 0) // Purchase Register
        {
            var data = await _reportService.GetPurchaseRegisterAsync(bizId, StartDate, EndDate);
            foreach (var item in data) RegisterData.Add(item);
        }
        else if (SelectedReportIndex == 1) // Sales Register
        {
            var data = await _reportService.GetSalesRegisterAsync(bizId, StartDate, EndDate);
            foreach (var item in data) RegisterData.Add(item);
        }
        else if (SelectedReportIndex == 2) // Outstanding
        {
            var data = await _reportService.GetOutstandingByPartyAsync(bizId, EndDate);
            foreach (var item in data) OutstandingData.Add(item);
        }
        else if (SelectedReportIndex == 3) // Stock Summary
        {
            var data = await _reportService.GetStockSummaryAsync(bizId, StartDate, EndDate);
            foreach (var item in data) StockData.Add(item);
        }
    }
}
