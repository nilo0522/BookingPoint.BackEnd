using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Validations.Props
{
    public class BoolProperty : Property
    {

        protected bool? Value;
        protected string? VarName;

        public BoolProperty(bool? val, string name, bool required) : base(name, required)
        {
            Value = val;
            IsNull = val == null;
            VarName = name;
            Prepare(name);
        }

        public BoolProperty True()
        {
            if (!Validate) return this;
            if (Value != null && Value != true)
                Errors.Add($"{VarName} must be true");
            return this;
        }

        public BoolProperty False()
        {
            if (!Validate) return this;
            if (Value != null && Value != false)
                Errors.Add($"{VarName} must be false");
            return this;
        }
    }
}
