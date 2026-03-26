using HotelBooking.API.Services.Constant;
using HotelBooking.API.Services.Validations.Props;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.API.Services.Validations
{
    public interface IValidator
    {
        ObjectProperty IsObject(object val, string name, bool required = false);
        StringProperty IsString(string val, string name, bool required = false);
        IntProperty IsNumber(int? val, string name, bool required = false);
        DoubleProperty IsNumber(double? val, string name, bool required = false);
        BoolProperty IsBool(bool? val, string name, bool required = false);
        DateTimeProperty IsDateTime(DateTime? val, string name, bool required = false);
        DateTimeOffsetProperty IsDateTimeOffset(DateTimeOffset? val, string name, bool required = false);

        DecimalProperty IsDecimal(decimal? val, string name, bool required = false);
        TimeSpanProperty IsTimeSpan(TimeSpan? val, string name, bool required = false);
        Property IsFailed(string name, string message, bool required = true);
        bool Validate();
        bool ContainsError();
        void AppendError(PropertyInfo propertyInfo, bool isRequired);
        ValidationError AsValidationError();

        string ExtractErrorMessageFromPayload(ValidationError validationError);
    }

    public class Validator : IValidator
    {
        public IEnumerable<Result> Errors { get; private set; }

        private List<Property> Validations = new List<Property>();

        /*
         * Type validations
         */

        public ObjectProperty IsObject(object val, string name, bool required = false)
        {
            var validation = new ObjectProperty(val, name, required);
            Validations.Add(validation);
            return validation;
        }

        public StringProperty IsString(string val, string name, bool required = false)
        {
            var validation = new StringProperty(val, name, required);
            Validations.Add(validation);
            return validation;
        }

        public IntProperty IsNumber(int? val, string name, bool required = false)
        {
            var validation = new IntProperty(val, name, required);
            if (val.HasValue && val <= 0) validation.AddError($"{name} must be greater than 0.");
            Validations.Add(validation);
            return validation;
        }

        public DateTimeOffsetProperty IsDateTimeOffset(DateTimeOffset? val, string name, bool required = false)
        {
            var validation = new DateTimeOffsetProperty(val, name, required);
            Validations.Add(validation);
            return validation;
        }

        public DecimalProperty IsDecimal(decimal? val, string name, bool required = false)
        {
            var validation = new DecimalProperty(val, name, required);
            Validations.Add(validation);
            return validation;
        }

        public DoubleProperty IsNumber(double? val, string name, bool required = false)
        {
            var validation = new DoubleProperty(val, name, required);
            Validations.Add(validation);
            return validation;
        }

        public BoolProperty IsBool(bool? val, string name, bool required = false)
        {
            var validation = new BoolProperty(val, name, required);
            Validations.Add(validation);
            return validation;
        }

        public DateTimeProperty IsDateTime(DateTime? val, string name, bool required = false)
        {
            var validation = new DateTimeProperty(val, name, required);
            Validations.Add(validation);
            return validation;
        }

        public TimeSpanProperty IsTimeSpan(TimeSpan? val, string name, bool required = false)
        {
            var validation = new TimeSpanProperty(val, name, required);
            Validations.Add(validation);
            return validation;
        }

        public Property IsFailed(string name, string message, bool required = false)
        {
            var validation = new Property(name, required);
            validation.AddError(message);
            Validations.Add(validation);
            return validation;
        }
        /*
         * Utils 
         */

        public bool Validate()
        {
            var mapped = Validations.Select(v => v.Results());
            Errors = mapped.Where(v => v.Errors.Length > 0);
            return Errors.Count() <= 0;
        }

        public bool ContainsError()
        {
            return !Validate();
        }

        public ValidationError AsValidationError()
        {
            return new ValidationError() { Payload = Errors };
        }

        public class FieldError
        {
            public string Name { get; set; }
            public List<string> Errors { get; set; }
        }

        public string ExtractErrorMessageFromPayload(ValidationError validationError)
        {
            if (validationError?.Payload is IEnumerable<object> payload)
            {
                var stringBuilder = new StringBuilder();
                foreach (var fieldError in payload)
                {
                    var name = fieldError.GetType().GetProperty("Name")?.GetValue(fieldError, null)?.ToString();
                    var errors =
                        fieldError.GetType().GetProperty("Errors")?.GetValue(fieldError, null) as IEnumerable<string>;

                    if (name != null && errors != null)
                    {
                        foreach (var error in errors)
                        {
                            if (stringBuilder.Length > 0)
                            {
                                stringBuilder.Append("; ");
                            }

                            stringBuilder.Append($"{name}: {error}");
                        }
                    }
                }

                return stringBuilder.ToString();
            }

            return "No payload to process.";
        }


        public void AppendError(PropertyInfo propertyInfo, bool isRequired)
        {
            if (propertyInfo.IsString()) IsString("", propertyInfo.Name, isRequired);

            if (propertyInfo.IsBoolean()) IsBool(null, propertyInfo.Name, isRequired);

            if (propertyInfo.IsDouble()) IsNumber(null, propertyInfo.Name, isRequired);

            if (propertyInfo.IsInteger()) IsNumber(null, propertyInfo.Name, isRequired);

            if (propertyInfo.IsDate()) IsNumber(null, propertyInfo.Name, isRequired);

            if (propertyInfo.PropertyType == typeof(DateTimeOffset) ||
                propertyInfo.PropertyType == typeof(DateTimeOffset?))
            {
                IsDateTimeOffset(null, propertyInfo.Name, isRequired);
            }
        }
    }
}
