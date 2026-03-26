
namespace HotelBooking.API.Services.DTO
{
    //[ExportTsInterface(OutputDir = "Models/")]
    //[TsDefaultExport(false)]
    public class ExtendedPageDetails
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public bool HasPrevious { get; set; }
        public bool HasNext { get; set; }
    }
}
