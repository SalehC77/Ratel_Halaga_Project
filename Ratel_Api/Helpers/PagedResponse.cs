namespace Ratel_Api.Helpers
{
    public class PagedResponse<T>
    {
        public List<T> Data { get; set; }
        public Pagination Pagination { get; set; }

        public PagedResponse(List<T> data, int page, int pageSize, int totalItems, int totalPages)
        {
            Data = data;
            Pagination = new Pagination
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                CurrentPage = page
            };
        }
        public static PagedResponse<T> Success(List<T> data, int totalItems, int page, int pageSize)
        {
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return new PagedResponse<T>(data, page, pageSize, totalItems, totalPages);
        }
        public static PagedResponse<TDest> Map<TSource, TDest>(
        this PagedResponse<TSource> source,
        Func<TSource, TDest> selector)
        {
            var mappedData = source.Data.Select(selector).ToList();

            return new PagedResponse<TDest>(
                mappedData,
                source.Pagination.Page,
                source.Pagination.PageSize,
                source.Pagination.TotalItems,
                source.Pagination.TotalPages);
        }


    }
}
