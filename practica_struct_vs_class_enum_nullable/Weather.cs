using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_struct_vs_class_enum_nullable
{
    internal class Weather
    {
        public string City;
        public double? Temperature;

        public Weather(string city, double? temperature)
        {
            City = city;
            Temperature = temperature;
        }

        public override string ToString()
        {
            string temperatureText = Temperature?.ToString() + "°C" ?? "Нет данных";
            return $"{City}: {temperatureText}";
        }
    }
}
