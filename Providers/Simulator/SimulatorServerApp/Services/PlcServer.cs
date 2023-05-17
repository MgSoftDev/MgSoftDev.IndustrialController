using System;
using System.Collections.ObjectModel;
using System.Linq;
using MgSoftDev.IndustrialController.Simulator.Contracts;
using MgSoftDev.IndustrialController.Simulator.Dtos;
using Prism.Mvvm;

namespace SimulatorServerApp.Services;

public class PlcServer :BindableBase, IPlc
{
    private object _Lock = 0;
    
    private ObservableCollection<PlcTagDto> _TagsList =new();

    public ObservableCollection<PlcTagDto> TagsList
    {
        get=>_TagsList;
        set=>SetProperty(ref _TagsList, value);
    }
    
    #region Methods

    

    public object ReadTag(PlcTagDto tag)
    {
        var t = GetTag(tag);

        return t == null ? tag.Value : t.Value;
    }

    public void WriteTag(PlcTagDto tag)
    {
        var t = GetTag(tag);
        if (t != null) t.Value = tag.Value;
        
    }

    public bool Alive()
    {
        return true;
    }
    private PlcTagDto GetTag(PlcTagDto tag )
    {
        PlcTagDto res = null;
        try
        {
            lock (_Lock)
            {
                res = TagsList.FirstOrDefault(_ => _.ControllerConnection.ConnectionString == tag.ControllerConnection.ConnectionString && _.TagParameters.ParameterString == tag.TagParameters.ParameterString);
                if(res == null)
                {
                    res = tag;
                    TagsList.Add(res);
                }
            }
        }
        catch (Exception ex)
        {
        }

        return res;
    }

    #endregion
}
