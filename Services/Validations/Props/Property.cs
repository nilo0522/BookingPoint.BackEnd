using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Validations.Props
{
    public class Property
    {
        protected readonly string Name;
        protected bool Required;
        protected bool Validate = true;
        protected bool IsNull = true;
        protected List<string> Errors = new List<string>();

        public Property(string name, bool required)
        {
            Name = name;
            Required = required;
        }

        protected void Prepare(string fieldName)
        {
            if (!Required && IsNull) Validate = false;
            if (Validate && IsNull) Errors.Add($"Please fill out field '{fieldName}'.");
        }

        public Result Results()
        {
            return new Result()
            {
                Name = Name,
                Errors = Errors.ToArray()
            };
        }

        public void AddError(string message)
        {
            Errors.Add(message);
        }
    }
}
