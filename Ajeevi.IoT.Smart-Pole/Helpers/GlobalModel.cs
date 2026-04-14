
public class GlobalModel
{
    public static string ConnectionString { get; set; }
    public static bool IsMSSQL { get; set; }
    public static bool IsCronJobRunning { get; set; } = false;
    public static List<string> CronJobStatus { get; set; } = new List<string>();

}

public class PagedResponse<T>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }

    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }

    public IEnumerable<T> Data { get; set; }
}
