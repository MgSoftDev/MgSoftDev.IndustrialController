using System;
using System.Numerics;
using MgSoftDev.IndustrialController.Core;
using Newtonsoft.Json;

namespace MgSoftDev.IndustrialController.Siemens.S7_Plc;

public class S7TagParameters : TagParameters
{
    public S7TagParameters(string displayTagName, string displayTagType, DataType dataType, int db, VarType varType, int startByteAdr, byte bitAdr = 0, int varCount = 1) : base(null, null, null)
    {
        DataType       = dataType;
        Db             = db;
        StartByteAdr   = startByteAdr;
        VarType        = varType;
        VarCount       = varCount;
        BitAdr         = bitAdr;
        DisplayTagName = $"{displayTagName}  [{DataType.ToString()} {Db}.{StartByteAdr}.{BitAdr}]";
        DisplayTagType = $"{displayTagType}";
        Ini();
    }

    public S7TagParameters(string displayTagName, string displayTagType, string address) : base(null, null, null)
    {
        Parse(address, out var dataType, out var dbNumber, out var varType, out var startByte, out var bitNumber);
        DataType     = dataType;
        Db           = dbNumber;
        StartByteAdr = startByte;
        VarType      = varType;
        BitAdr       = ( byte ) bitNumber;
        
        DisplayTagName = $"{displayTagName}  [{DataType.ToString()} {Db}.{StartByteAdr}.{BitAdr}]";
        DisplayTagType = $"{displayTagType}";
        Ini();
    }


    #region Properties
    [JsonIgnore]
    public DataType DataType     { get; }
    [JsonIgnore]
    public int      Db           { get; }
    [JsonIgnore]
    public int      StartByteAdr { get; }
    [JsonIgnore]
    public VarType  VarType      { get; }
    [JsonIgnore]
    public int      VarCount     { get; }
    [JsonIgnore]
    public byte     BitAdr       { get; }

    #endregion

    #region Methods

    void Ini()
    {
        Parameters.Add(nameof(DataType), DataType);
        Parameters.Add(nameof(Db), Db);
        Parameters.Add(nameof(StartByteAdr), StartByteAdr);
        Parameters.Add(nameof(VarType), VarType);
        Parameters.Add(nameof(VarCount), VarCount);
        Parameters.Add(nameof(BitAdr), BitAdr);
    }

    public static void Parse(string input, out DataType dataType, out int dbNumber, out VarType varType, out int address, out int bitNumber)
    {
        bitNumber = -1;
        dbNumber  = 0;

        switch ( input.Substring(0, 2) )
        {
            case "DB":
                string[] strings = input.Split(new char[] {'.'});

                if (strings.Length < 2) throw new Exception("To few periods for DB address");

                dataType = S7_Plc.DataType.DataBlock;
                dbNumber = int.Parse(strings[ 0 ].Substring(2));
                address  = int.Parse(strings[ 1 ].Substring(3));

                string dbType = strings[ 1 ].Substring(0, 3);

                switch ( dbType )
                {
                    case "DBB":
                        varType = S7_Plc.VarType.Byte;

                        return;
                    case "DBW":
                        varType = S7_Plc.VarType.Word;

                        return;
                    case "DBD":
                        varType = S7_Plc.VarType.DWord;

                        return;
                    case "DBX":
                        bitNumber = int.Parse(strings[ 2 ]);

                        if (bitNumber > 7) throw new Exception("Bit can only be 0-7");

                        varType = S7_Plc.VarType.Bit;

                        return;
                    default: throw new Exception();
                }
            case "IB":
            case "EB":
                // Input byte
                dataType = S7_Plc.DataType.Input;
                dbNumber = 0;
                address  = int.Parse(input.Substring(2));
                varType  = S7_Plc.VarType.Byte;

                return;
            case "IW":
            case "EW":
                // Input word
                dataType = S7_Plc.DataType.Input;
                dbNumber = 0;
                address  = int.Parse(input.Substring(2));
                varType  = S7_Plc.VarType.Word;

                return;
            case "ID":
            case "ED":
                // Input double-word
                dataType = S7_Plc.DataType.Input;
                dbNumber = 0;
                address  = int.Parse(input.Substring(2));
                varType  = S7_Plc.VarType.DWord;

                return;
            case "QB":
            case "AB":
            case "OB":
                // Output byte
                dataType = S7_Plc.DataType.Output;
                dbNumber = 0;
                address  = int.Parse(input.Substring(2));
                varType  = S7_Plc.VarType.Byte;

                return;
            case "QW":
            case "AW":
            case "OW":
                // Output word
                dataType = S7_Plc.DataType.Output;
                dbNumber = 0;
                address  = int.Parse(input.Substring(2));
                varType  = S7_Plc.VarType.Word;

                return;
            case "QD":
            case "AD":
            case "OD":
                // Output double-word
                dataType = S7_Plc.DataType.Output;
                dbNumber = 0;
                address  = int.Parse(input.Substring(2));
                varType  = S7_Plc.VarType.DWord;

                return;
            case "MB":
                // Memory byte
                dataType = S7_Plc.DataType.Memory;
                dbNumber = 0;
                address  = int.Parse(input.Substring(2));
                varType  = S7_Plc.VarType.Byte;

                return;
            case "MW":
                // Memory word
                dataType = S7_Plc.DataType.Memory;
                dbNumber = 0;
                address  = int.Parse(input.Substring(2));
                varType  = S7_Plc.VarType.Word;

                return;
            case "MD":
                // Memory double-word
                dataType = S7_Plc.DataType.Memory;
                dbNumber = 0;
                address  = int.Parse(input.Substring(2));
                varType  = S7_Plc.VarType.DWord;

                return;
            default:
                switch ( input.Substring(0, 1) )
                {
                    case "E":
                    case "I":
                        // Input
                        dataType = S7_Plc.DataType.Input;
                        varType  = S7_Plc.VarType.Bit;

                        break;
                    case "Q":
                    case "A":
                    case "O":
                        // Output
                        dataType = S7_Plc.DataType.Output;
                        varType  = S7_Plc.VarType.Bit;

                        break;
                    case "M":
                        // Memory
                        dataType = S7_Plc.DataType.Memory;
                        varType  = S7_Plc.VarType.Bit;

                        break;
                    case "T":
                        // Timer
                        dataType = S7_Plc.DataType.Timer;
                        dbNumber = 0;
                        address  = int.Parse(input.Substring(1));
                        varType  = S7_Plc.VarType.Timer;

                        return;
                    case "Z":
                    case "C":
                        // Counter
                        dataType = S7_Plc.DataType.Counter;
                        dbNumber = 0;
                        address  = int.Parse(input.Substring(1));
                        varType  = S7_Plc.VarType.Counter;

                        return;
                    default: throw new Exception(string.Format("{0} is not a valid address", input.Substring(0, 1)));
                }

                string txt2 = input.Substring(1);

                if (txt2.IndexOf(".") == -1) throw new Exception("To few periods for DB address");

                address   = int.Parse(txt2.Substring(0, txt2.IndexOf(".")));
                bitNumber = int.Parse(txt2.Substring(txt2.IndexOf(".") + 1));

                if (bitNumber > 7) throw new Exception("Bit can only be 0-7");

                return;
        }
    }

    #endregion
}
