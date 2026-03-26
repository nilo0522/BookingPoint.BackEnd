 
namespace HotelBooking.API.Services.DTO
{
    //[ExportTsInterface(OutputDir = "Models/")]
    //[TsDefaultExport(false)]
    public class ExtendedParameters
    {
        const int MaxPageSize = 500;
        public int PageNumber { get; set; } = 1;
        private int _pageSize = 10;
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
            }
        }
    }
}
