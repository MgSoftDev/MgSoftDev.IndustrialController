using System;
using System.Globalization;
using System.Windows.Data;
using MgSoftDev.IndustrialController.Simulator.Dtos;
using Newtonsoft.Json;

namespace SimulatorServerApp.Helpers.Converters;

public class JsonConverter: IMultiValueConverter
{
    // public object Convert(object values[], Type targetType, object parameter, CultureInfo culture)
    // {
    //     if (value is not PlcTagDto val)
    //         return null;
    //
    //     // Convert Object to JSON
    //     return JsonConvert.SerializeObject(val.Value);
    // }
    //
    // public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    // {
    //     if (value is not PlcTagDto val)
    //         return null;
    //
    //     // Convert JSON to Object
    //     return JsonConvert.DeserializeObject((string)value, val.ValueType);
    // }

    #region Implementation of IMultiValueConverter

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length<2 && (values[0] == null || values[1] is not Type))
            return null;

        // Convert Object to JSON
        return JsonConvert.SerializeObject(values[0]);
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        if (value == null)
            return null;
        return new []{ JsonConvert.DeserializeObject((string)value, targetTypes[1]), targetTypes[1] };
    }

    #endregion
}