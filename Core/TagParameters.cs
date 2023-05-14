using System.Collections.Generic;
using System.Linq;

namespace MgSoftDev.IndustrialController.Core;

public  class  TagParameters
{
    public TagParameters(Dictionary<string, object> parameters )
    {
        Parameters = parameters ?? new Dictionary<string, object>();
    }
    public Dictionary<string, object> Parameters { get; protected set; }
    
    
    #region Overrides of Object

    public override string ToString()
    {
        return $"{string.Join("|", Parameters.Select(x=>x.Key + ":" + x.Value))}";
        
    }

    #endregion
}
