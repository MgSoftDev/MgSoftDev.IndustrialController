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

        if (t == null) return tag.Value;
        
        if (t.ValueType != tag.ValueType)
        {
            t.ErrorCode     = "SimulatorServer_WrongType";
            t.ErrorCodeText = "Wrong type";

            throw new Exception("Wrong type the expected type is " + t.ValueType + " but the given type is " + tag.ValueType + " for tag " + tag.TagParameters.ParameterString);
        }
        else
            return t.Value ;
        
    }

    public void WriteTag(PlcTagDto tag)
    {
        var t = GetTag(tag);
        if (t == null) return;

        if (t.ValueType != tag.ValueType)
        {
            t.ErrorCode     = "SimulatorServer_WrongType";
            t.ErrorCodeText = "Wrong type";

            throw new Exception("Wrong type the expected type is " + t.ValueType + " but the given type is " + tag.ValueType + " for tag " + tag.TagParameters.ParameterString);
        }
        else
            t.Value = tag.Value;
        
        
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
