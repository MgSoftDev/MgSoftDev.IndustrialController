using System.Collections.ObjectModel;
using MgSoftDev.IndustrialController.Simulator.Dtos;

namespace MgSoftDev.IndustrialController.Simulator.Contracts;

public interface IPlc
{
    ObservableCollection<PlcTagDto> TagsList { get; set; }
    PlcTagDto                       ReadTag(PlcTagDto  tag);
    void                            WriteTag(PlcTagDto tag);
    bool                            Alive();
    
}
