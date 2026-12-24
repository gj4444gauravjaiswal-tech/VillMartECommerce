namespace MyApp.Application.Common.Models
{
    public class PaginationResponseDto<T>
    {
        public List<T> Data { get; set; } = new();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }

        public static PaginationResponseDto<T> Create(List<T> data, int totalRecords, int pageNumber, int pageSize)
        {
            int safePageNumber = pageNumber < 1 ? 1 : pageNumber;
            int safePageSize = pageSize < 1 ? 10 : pageSize;
            int totalPages = safePageSize > 0
                ? (int)Math.Ceiling(totalRecords / (double)safePageSize)
                : 0;

            return new PaginationResponseDto<T>
            {
                Data = data,
                PageNumber = safePageNumber,
                PageSize = safePageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages
            };
        }
    }
}
