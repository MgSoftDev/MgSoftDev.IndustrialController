using System;
using System.Collections.Generic;
using MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet.Helpers.Enums;
using MgSoftDev.IndustrialController.Core;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.AllenBradley.LibPlcTagNet;

public class LibPlcTagParameters : TagParameters
{
    public LibPlcTagParameters(string displayTagName, string displayTagType,string tagName, TagType tagType, int[] arrayDimensions, TimeSpan timeout, bool? allowPacking= null, bool? useConnectedMessaging = null) : base(
        displayTagName, displayTagType, new Dictionary<string, object>()
        {
            {nameof(TagName), tagName},
            {nameof(TagType), tagType},
            {nameof(ArrayDimensions), arrayDimensions},
            {nameof(Timeout), timeout},
            {nameof(AllowPacking), allowPacking},
            {nameof(UseConnectedMessaging), useConnectedMessaging}
        })
    {
        TagName               = tagName;
        TagType               = tagType;
        ArrayDimensions       = arrayDimensions;
        Timeout               = timeout;
        AllowPacking          = allowPacking;
        UseConnectedMessaging = useConnectedMessaging;
    }
    public LibPlcTagParameters(string displayTagName, string displayTagType,string tagName, TagType tagType) 
    :this(displayTagName, displayTagType,tagName,tagType, null, TimeSpan.FromSeconds(10), null, null)
    {
    }
    public LibPlcTagParameters(string displayTagName, string displayTagType,string tagName, TagType tagType, int[] arrayDimensions) 
        :this(displayTagName, displayTagType,tagName,tagType, arrayDimensions, TimeSpan.FromSeconds(10), null, null)
    {
    }
    
    #region Properties
    [JsonIgnore]
    public string TagName { get; set; }
    [JsonIgnore]
    public TagType TagType { get; set; }
    [JsonIgnore]
    public int[] ArrayDimensions { get; set; } = null;
    [JsonIgnore]
    public bool? AllowPacking { get; set; } = null;
    [JsonIgnore]
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(10);
    [JsonIgnore]
    public bool? UseConnectedMessaging { get; set; } = null;

    #endregion
}
