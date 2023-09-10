using System.Collections.Generic;
using System.Text;
using libplctag;
using libplctag.DataTypes;

namespace IndustrialController.AllenBradley.LibPlcTagNetCore.Mappers;


public class OmronStringPlcMapper : PlcMapperBase<string>
{
    public override int? ElementSize=> 255;

    public override string Decode(Tag tag, int offset)
    {
        return tag.GetString(offset);
    }

    public override void Encode(Tag tag, int offset, string value)
    {
        value = value ?? "";
        var data = new List<byte>() {(byte)(value.Length +value.Length %2 ),0x0 };
        data.AddRange( Encoding.UTF8.GetBytes(value));
        if(data.Count % 2 == 1)
            data.Add(0x0);
        tag.SetBuffer(data.ToArray());		
    }
	
	
}


