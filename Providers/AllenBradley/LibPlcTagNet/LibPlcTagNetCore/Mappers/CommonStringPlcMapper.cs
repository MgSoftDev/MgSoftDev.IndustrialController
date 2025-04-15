using System;
using System.Collections.Generic;
using System.Text;
using libplctag;
using libplctag.DataTypes;

namespace IndustrialController.AllenBradley.LibPlcTagNetCore.Mappers;

public class CommonStringPlcMapper: PlcMapperBase<string>
{
    public override int? ElementSize => base.PlcType switch
                                        {
                                            PlcType.ControlLogix=> 88,
                                            PlcType.Plc5        => 84,
                                            PlcType.Slc500      => 84,
                                            PlcType.LogixPccc   => 84,
                                            PlcType.Micro800    => 256,
                                            PlcType.MicroLogix  => 84,
                                            _                   => throw new NotImplementedException(),
                                        };

    public  int? LenSize => base.PlcType switch
                            {
                                PlcType.ControlLogix=> 4,
                                PlcType.Plc5        => 2,
                                PlcType.Slc500      => 2,
                                PlcType.LogixPccc   => 2,
                                PlcType.Micro800    => 2,
                                PlcType.MicroLogix  => 2,
                                _                   => throw new NotImplementedException(),
                            };

    public override string Decode(Tag tag, int offset)
    {
		
        return tag.GetString(offset);
    }

    public override void Encode(Tag tag, int offset, string value)
    {
		
        value = value ?? "";
        var data = new List<byte>() { (byte)(value.Length) };
        for (int i = data.Count; i < LenSize; i++)
            data.Add(0x0);
			
			
        data.AddRange(Encoding.UTF8.GetBytes(value));
		
		
        for(int i =data.Count; i< ElementSize;i++)
            data.Add(0x20);
		
		
        tag.SetBuffer(data.ToArray());
    }
}
