using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Validations
{
    public static class ReflectionExtensions
    {
        public static bool IsMarkedAsNullable(this PropertyInfo p) => new NullabilityInfoContext().Create(p).WriteState is NullabilityState.Nullable;

        public static bool IsString(this PropertyInfo p) => p.PropertyType == typeof(string);

        public static bool IsInteger(this PropertyInfo p) => p.PropertyType == typeof(int);

        public static bool IsBoolean(this PropertyInfo p) => p.PropertyType == typeof(bool);

        public static bool IsDouble(this PropertyInfo p) => p.PropertyType == typeof(double);

        public static bool IsDate(this PropertyInfo p) => p.PropertyType == typeof(DateTime);
    }
}
