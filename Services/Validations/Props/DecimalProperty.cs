namespace HotelBooking.API.Services.Validations.Props
{
    public class DecimalProperty : Property
    {
        protected decimal? Value;

        public DecimalProperty(decimal? val, string name, bool required) : base(name, required)
        {
            Value = val;
            IsNull = val == null;
            Prepare(name);
        }


        public DecimalProperty Min(int min)
        {
            if (!Validate) return this;
            if (Value != null && Value < min)
                Errors.Add($"Must be {min} or above");
            return this;
        }

        public DecimalProperty Max(int max)
        {
            if (!Validate) return this;
            if (Value != null && Value > max)
                Errors.Add($"Must be {max} or below");
            return this;
        }
    }
}