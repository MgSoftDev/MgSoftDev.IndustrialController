using System.ComponentModel;
using System.Windows;
using MgSoftDev.ReturningCore;
using Prism.Mvvm;
using SimulatorServerApp.Services;

namespace SimulatorServerApp.ViewModels;

public class MainViewModel : BindableBase
{
    public MainViewModel()
    {
        if (DesignerProperties.GetIsInDesignMode(new DependencyObject())) return;

        Ini();
    }
    #region Field

    #endregion

    #region Inject

    #endregion

    #region Observable Property

    #endregion

    #region Property

    private PlcService _PlcService;

    public PlcService PlcService
    {
        get=>_PlcService;
        set=>SetProperty(ref _PlcService, value);
    }
    

    #endregion

    #region Commands

    #endregion

    #region Method

    void Ini()
    {
        Returning.Try(()=>
        {
            PlcService = new PlcService();
            PlcService.Connect();
        });
        
    }

    #endregion

}
