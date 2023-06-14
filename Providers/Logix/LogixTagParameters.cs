using System.Collections.Generic;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers;
using MgSoftDev.IndustrialController.Core;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;

public class LogixTagParameters: TagParameters
{
    
    public LogixTagParameters(string tagName, TagType tagType):base(tagName,tagType.ToString(),new Dictionary<string, object>(){{nameof(Length),1},{nameof(AlignArray),false}} )
    {
        TagName = tagName;
        TagType = tagType;
    }
    public LogixTagParameters(string tagName, TagType tagType, int length):base(tagName,tagType.ToString(),new Dictionary<string, object>(){{nameof(Length),length},{nameof(AlignArray),false}} )
    {
        TagName = tagName;
        TagType = tagType;
        Length = length;
    }
    public LogixTagParameters(string tagName, TagType tagType, int length, bool alignArray):base(tagName,tagType.ToString(),new Dictionary<string, object>(){{nameof(Length),length},{nameof(AlignArray),alignArray}} )
    {
        TagName = tagName;
        TagType = tagType;
        Length = length;
        AlignArray = alignArray;
    }
    #region Properties

    public string TagName { get; set; }

    public TagType TagType { get; set; }

    public int  Length     { get; set; } =1;
    public bool AlignArray { get; set; }
    
    

    #endregion
}
