using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Validations.Props
{
    public class DoubleProperty : Property
    {
        protected double? Value;
        public DoubleProperty(double? val, string name, bool required) : base(name, required)
        {
            Value = val;
            IsNull = val == null;
            Prepare(name);
        }

        public DoubleProperty Range(double min, double max)
        {
            return this.Min(min).Max(max);
        }

        public DoubleProperty Min(double min)
        {
            if (!Validate) return this;
            if (Value != null && Value < min)
                Errors.Add($"Must be {min} or above");
            return this;
        }

        public DoubleProperty Max(double max)
        {
            if (!Validate) return this;
            if (Value != null && Value > max)
                Errors.Add($"Must be {max} or below");
            return this;
        }
    }
}
