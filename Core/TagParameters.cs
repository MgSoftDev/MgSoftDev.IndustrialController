using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.Core;

public class TagParameters
{
    public TagParameters(string displayTagName, string displayTagType, Dictionary<string, object> parameters)
    {
        DisplayTagName = displayTagName;
        DisplayTagType = displayTagType;
        Parameters     = parameters ?? new Dictionary<string, object>();
    }
 
    public string DisplayTagName { get; set; }
   
    public string DisplayTagType { get; set; }
    
    public Dictionary<string, object> Parameters { get; protected set; }
    [ JsonIgnore ]
    public virtual string ParameterString=>$"{string.Join("|", Parameters.Select(x=>x.Key + ":" + x.Value).OrderBy(o=>o))}";
}
