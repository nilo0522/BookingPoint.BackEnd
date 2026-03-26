namespace HotelBooking.API.Services.Validations.Props
{
    public class DateTimeOffsetProperty : Property
    {
        protected DateTimeOffset? Value;

        public DateTimeOffsetProperty(DateTimeOffset? val, string name, bool required) : base(name, required)
        {
            Value = val;
            IsNull = val == null;
            Prepare(name);
        }

        public DateTimeOffsetProperty Range(DateTimeOffset min, DateTimeOffset max)
        {
            return this.Min(min).Max(max);
        }

        public DateTimeOffsetProperty Min(DateTimeOffset min)
        {
            if (!Validate) return this;
            if (Value != null && Value < min)
                Errors.Add($"Must be {min} or above");
            return this;
        }

        public DateTimeOffsetProperty Max(DateTimeOffset max)
        {
            if (!Validate) return this;
            if (Value != null && Value > max)
                Errors.Add($"Must be {max} or below");
            return this;
        }
    }
}