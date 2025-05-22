using System.Collections.Generic;
using MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink.Helpers;
using MgSoftDev.IndustrialController.Core;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.AllenBradley.Ingear.ABLink;

public class ABLinkTagParameters : TagParameters
{
    public ABLinkTagParameters(string displayTagName, string displayTagType, string tagName, int length = 1) : base(displayTagName, displayTagType, new Dictionary<string, object>()
    {
        {nameof(TagName), tagName},
        {nameof(TagType), TagType.UNKNOWN},
        {nameof(Length), length}
    })
    {
        TagName = tagName;
        TagType = TagType.UNKNOWN;
        Length  = length;
    }

    #region Properties

    [ JsonIgnore ]
    public string TagName { get; set; }

    [ JsonIgnore ]
    public TagType TagType { get; set; }

    [ JsonIgnore ]
    public int Length { get; set; } = 1;

    #endregion
}
