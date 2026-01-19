using System.Collections.Generic;
using MgSoftDev.IndustrialController.Core;
using MgSoftDev.IndustrialController.Emerson.ASComm.SRTP.Helpers;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.Emerson.ASComm.SRTP;

public class SrtpTagParameters : TagParameters
{
    public SrtpTagParameters(string displayTagName, string displayTagType, string tagName, DataType dataType) : this(displayTagName, displayTagType, tagName, dataType, 1, 80) { }
    public SrtpTagParameters(string displayTagName, string displayTagType, string tagName, DataType dataType, int elements) : this(displayTagName, displayTagType, tagName, dataType, elements, 80) { }

    public SrtpTagParameters(string displayTagName, string displayTagType, string tagName, DataType dataType, int elements, int stringLength) : base(
        displayTagName, displayTagType, new Dictionary<string, object>()
        {
            {nameof(TagName), tagName},
            {nameof(DataType), dataType},
            {nameof(Elements), elements},
            {nameof(StringLength), stringLength}
        })
    {
        TagName      = tagName;
        DataType     = dataType;
        Elements     = elements;
        StringLength = stringLength;
    }

    #region Properties

    [ JsonIgnore ]
    public string TagName { get; set; }

    [ JsonIgnore ]
    public DataType DataType { get; set; }

    [ JsonIgnore ]
    public int Elements { get; set; } = 1;

    [ JsonIgnore ]
    public int StringLength { get; set; }

    #endregion
}
