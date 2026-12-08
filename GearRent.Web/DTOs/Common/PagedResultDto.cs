namespace GearRent.Web.DTOs.Common
{
    public class PagedResultDto<T>
    {
        public List<T> Items { get; set; } = new();

        public long TotalCount { get; set; }
    }
}
