using System.Collections.Generic;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix.Helpers;
using MgSoftDev.IndustrialController.Core;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.Logix;

public class LogixTagParameters : TagParameters
{
    public LogixTagParameters(string displayTagName, string displayTagType, string tagName, TagType tagType) : this(displayTagName, displayTagType, tagName, tagType, 1, false) { }
    public LogixTagParameters(string displayTagName, string displayTagType, string tagName, TagType tagType, int length) : this(displayTagName, displayTagType, tagName, tagType, length, false) { }

    public LogixTagParameters(string displayTagName, string displayTagType, string tagName, TagType tagType, int length, bool alignArray) : base(
        displayTagName, displayTagType, new Dictionary<string, object>()
        {
            {nameof(TagName), tagName},
            {nameof(TagType), tagType},
            {nameof(Length), length},
            {nameof(AlignArray), alignArray}
        })
    {
        TagName    = tagName;
        TagType    = tagType;
        Length     = length;
        AlignArray = alignArray;
    }

    #region Properties

    [ JsonIgnore ]
    public string TagName { get; set; }

    [ JsonIgnore ]
    public TagType TagType { get; set; }

    [ JsonIgnore ]
    public int Length { get; set; } = 1;

    [ JsonIgnore ]
    public bool AlignArray { get; set; }

    #endregion
}
