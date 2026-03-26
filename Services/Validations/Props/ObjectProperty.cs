using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Validations.Props
{
    public class ObjectProperty : Property
    {
        protected object Value;
        public ObjectProperty(object val, string name, bool required) : base(name, required)
        {
            Value = val;
            IsNull = val == null;
            Prepare(name);
        }
    }
}
