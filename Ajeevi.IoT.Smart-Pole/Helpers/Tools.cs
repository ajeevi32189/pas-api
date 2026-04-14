using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

public class Tools
{
    public IEnumerable<DateTime> GenerateDates(DateTime startDate, DateTime endDate, string frequencyType, string weekday = null, int? dayOfMonth = null)
    {
        switch (frequencyType.ToLower())
        {
            case "per_day":
                return GeneratePerDay(startDate, endDate);
            case "per_week":
                if (string.IsNullOrEmpty(weekday)) throw new ArgumentException("Weekday is required for 'per_week'");
                return GeneratePerWeek(startDate, endDate, weekday);
            case "per_month":
                if (dayOfMonth == null) throw new ArgumentException("Day of month is required for 'per_month'");
                return GeneratePerMonth(startDate, endDate, dayOfMonth.Value);
            default:
                throw new ArgumentException("Invalid frequency type. Choose from 'per_day', 'per_week', or 'per_month'.");
        }
    }

    private IEnumerable<DateTime> GeneratePerDay(DateTime startDate, DateTime endDate)
    {
        for (var currentDate = startDate; currentDate <= endDate; currentDate = currentDate.AddDays(1))
        {
            yield return currentDate;
        }
    }

    private IEnumerable<DateTime> GeneratePerWeek(DateTime startDate, DateTime endDate, string weekday)
    {
        var weekdayMap = new Dictionary<string, DayOfWeek>
        {
            { "monday", DayOfWeek.Monday },
            { "tuesday", DayOfWeek.Tuesday },
            { "wednesday", DayOfWeek.Wednesday },
            { "thursday", DayOfWeek.Thursday },
            { "friday", DayOfWeek.Friday },
            { "saturday", DayOfWeek.Saturday },
            { "sunday", DayOfWeek.Sunday }
        };

        if (!weekdayMap.ContainsKey(weekday.ToLower()))
            throw new ArgumentException("Invalid weekday name.");

        DayOfWeek targetWeekday = weekdayMap[weekday.ToLower()];
        var currentDate = startDate;

        // Find the first occurrence of the desired weekday
        while (currentDate.DayOfWeek != targetWeekday)
        {
            currentDate = currentDate.AddDays(1);
        }

        // Generate every week on the specified weekday
        while (currentDate <= endDate)
        {
            yield return currentDate;
            currentDate = currentDate.AddDays(7); // Add one week
        }
    }

    private IEnumerable<DateTime> GeneratePerMonth(DateTime startDate, DateTime endDate, int dayOfMonth)
    {
        var currentDate = new DateTime(startDate.Year, startDate.Month, 1);

        while (currentDate <= endDate)
        {
            // We will generate the dates before attempting to return them
            DateTime? newDate = TryGenerateDate(currentDate, dayOfMonth);

            if (newDate.HasValue && newDate.Value >= startDate && newDate.Value <= endDate)
            {
                yield return newDate.Value;
            }

            // Move to the next month
            currentDate = currentDate.AddMonths(1);
        }
    }

    private DateTime? TryGenerateDate(DateTime currentDate, int dayOfMonth)
    {
        try
        {
            // Try to create the specified day (e.g., 15th) in the current month
            return new DateTime(currentDate.Year, currentDate.Month, dayOfMonth);
        }
        catch (ArgumentOutOfRangeException)
        {
            // Return null if the day does not exist in the month (e.g., 30th February)
            return null;
        }
    }

    //public static long GenerateId()
    //{
    //    return Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));
    //}

    private static long lastTimestamp = 0;
    private static readonly object lockObj = new object();

    public static long GenerateId()
    {
        lock (lockObj)
        {
            long timestamp = DateTime.UtcNow.Ticks / TimeSpan.TicksPerMillisecond;

            // Ensure uniqueness by incrementing if the same timestamp is encountered
            if (timestamp <= lastTimestamp)
            {
                timestamp = lastTimestamp + 1;
            }

            lastTimestamp = timestamp;
            return timestamp;
        }
    }
    public static int Generate4DigitCode()
    {
        Random rnd = new Random();
        return rnd.Next(1000, 9999);
    }


    public static int Generate5DigitCode()
    {
        Random rnd = new Random();
        return rnd.Next(10000, 99999);
    }

    public static int Generate6DigitCode()
    {
        Random rnd = new Random();
        return rnd.Next(100000, 999999);
    }

    public static int Generate3DigitCode()
    {
        Random rnd = new Random();
        return rnd.Next(100, 999);
    }

    // Function to get the file extension from Base64 string
    public static string? GetFileExtensionFromBase64(string base64String)
    {
        if (base64String.Contains("data:"))
        {
            string mimeType = base64String.Split(';')[0].Split(':')[1];

            return mimeType switch
            {
                // 🖼️ Image Formats
                "image/png" => ".png",
                "image/jpeg" => ".jpg",
                "image/jpg" => ".jpg",
                "image/gif" => ".gif",
                "image/bmp" => ".bmp",
                "image/tiff" => ".tiff",
                "image/webp" => ".webp",
                "image/svg+xml" => ".svg",

                // 🎥 Video Formats
                "video/mp4" => ".mp4",
                "video/mpeg" => ".mpeg",
                "video/ogg" => ".ogv",
                "video/webm" => ".webm",
                "video/x-msvideo" => ".avi",
                "video/quicktime" => ".mov",
                "video/x-matroska" => ".mkv",
                "video/3gpp" => ".3gp",
                "video/x-flv" => ".flv",

                // 🎵 Audio Formats
                "audio/mpeg" => ".mp3",
                "audio/ogg" => ".ogg",
                "audio/wav" => ".wav",
                "audio/webm" => ".weba",
                "audio/aac" => ".aac",
                "audio/x-wav" => ".wav",
                "audio/x-flac" => ".flac",
                "audio/midi" => ".mid",
                "audio/x-midi" => ".midi",
                "audio/x-ms-wma" => ".wma",
                "audio/aiff" => ".aiff",

                // 📄 Document Formats
                "application/pdf" => ".pdf",
                "application/msword" => ".doc",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => ".docx",
                "application/vnd.ms-excel" => ".xls",
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" => ".xlsx",
                "application/vnd.ms-powerpoint" => ".ppt",
                "application/vnd.openxmlformats-officedocument.presentationml.presentation" => ".pptx",
                "application/rtf" => ".rtf",
                "application/zip" => ".zip",
                "application/x-rar-compressed" => ".rar",
                "application/x-7z-compressed" => ".7z",
                "application/json" => ".json",
                "text/plain" => ".txt",
                "text/csv" => ".csv",
                "text/html" => ".html",
                "application/xml" => ".xml",

                _ => null // Return null for unsupported formats
            };
        }
        return null;
    }

    // Function to extract the actual Base64 data (remove header if present)
    public static string GetBase64Data(string base64String)
    {
        if (base64String.Contains(","))
        {
            return base64String.Split(',')[1];
        }
        return base64String;
    }

    /// <summary>
    /// Validates if the given string is a valid DateTime.
    /// </summary>
    public static bool IsValidDateTime(string input, string format = "yyyy-MM-dd HH:mm:ss")
    {
        return DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    /// <summary>
    /// Validates if the given string is a valid date.
    /// </summary>
    public static bool IsValidDate(string input, string format = "yyyy-MM-dd")
    {
        return DateTime.TryParseExact(input, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    /// <summary>
    /// Validates if the given string is a valid integer.
    /// </summary>
    public static bool IsValidInteger(string input)
    {
        return long.TryParse(input.Trim(), out _);
    }

    /// <summary>
    /// Validates if the given string is a valid decimal number.
    /// </summary>
    public static bool IsValidDecimal(string input)
    {
        return decimal.TryParse(input.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out _);
    }

    /// <summary>
    /// Validates if the given string is not null, not empty, and trimmed.
    /// </summary>
    public static bool IsValidString(string input)
    {
        return !string.IsNullOrWhiteSpace(input.Trim());
    }

    /// <summary>
    /// Validates if the given string is a valid email.
    /// </summary>
    public static bool IsValidEmail(string input)
    {
        if (string.IsNullOrWhiteSpace(input.Trim())) return false;
        string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    /// Validates if the given string is a valid 10-digit mobile number (India).
    /// </summary>
    public static bool IsValidMobile(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string pattern = @"^[6-9]\d{9}$"; // Starts with 6-9 and has 10 digits
        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    /// Validates if the given string is a valid Indian PAN (Permanent Account Number).
    /// </summary>
    public static bool IsValidPAN(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string pattern = @"^[A-Z]{5}[0-9]{4}[A-Z]{1}$";
        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    /// Validates if the given string is a valid Indian GST number.
    /// </summary>
    public static bool IsValidGST(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string pattern = @"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}[Z]{1}[0-9A-Z]{1}$";
        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    /// Validates if the given string is a valid Indian CIN (Corporate Identification Number).
    /// </summary>
    public static bool IsValidCIN(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string pattern = @"^[L|U]{1}[0-9]{5}[A-Z]{2}[0-9]{4}[A-Z]{3}[0-9]{6}$";
        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    /// Validates if the given string can be converted to a Boolean.
    /// </summary>
    public static bool IsValidBoolean(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;

        string lowerInput = input.Trim().ToLower();
        return lowerInput == "true" || lowerInput == "false" || lowerInput == "1" || lowerInput == "0" ||
               lowerInput == "yes" || lowerInput == "no" || lowerInput == "y" || lowerInput == "n";
    }
    public static DateTime? GetValidDateTime(string dateTimeStr)
    {
        try
        {
            return DateTime.Parse(dateTimeStr, CultureInfo.InvariantCulture);
        }
        catch
        {
            return null;
        }
    }

    public static long? GetValidLong(string input)
    {
        try
        {
            if (long.TryParse(input.Trim(), out long result))
            {
                return result;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }
    public static double? GetValidDouble(string input)
    {
        try
        {
            if (double.TryParse(input.Trim(), out double result))
            {
                return result;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }
    public static decimal? GetValidDecimal(string input)
    {
        try
        {
            if (decimal.TryParse(input.Trim(), out decimal result))
            {
                return result;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    public static int? GetValidInteger(string input)
    {
        try
        {

            if (int.TryParse(input.Trim(), out int result))
            {
                return result;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    public static bool? GetValidBool(string input)
    {
        try
        {
            if (bool.TryParse(input.Trim(), out bool result))
            {
                return result;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    public static T Sanitize<T>(T model) where T : class
    {

        if (model == null)
            throw new ArgumentNullException(nameof(model));

        var specialCharsPattern = new Regex("[,]");

        foreach (PropertyInfo prop in typeof(T).GetProperties())
        {
            if (prop.PropertyType == typeof(string) && prop.CanWrite)
            {
                string value = (string)prop.GetValue(model);
                if (!string.IsNullOrEmpty(value))
                {
                    prop.SetValue(model, specialCharsPattern.Replace(value, " "));
                }
            }
        }

        return model;

    }


    public static bool GetStatusFromActiveString(string status)
    {
        if (!string.IsNullOrEmpty(status) && status.ToLower() == "ONLINE")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static string GetStatusActiveStringfromBool(bool status)
    {
        if (status == true)
        {
            return "ONLINE";
        }
        else
        {
            return "OFFLINE";
        }
    }

    public static (DateTime fromDate, DateTime toDate) GetWeekDateRange(string yearWeek)
    {

        if (yearWeek.Length != 6 || !int.TryParse(yearWeek.Substring(0, 4), out int year) || !int.TryParse(yearWeek.Substring(4, 2), out int week))
        {
            throw new ArgumentException("Input must be in 'yyyyww' format, e.g., '202515'");
        }

        // Get the first Thursday of the year, which is always in the first ISO week
        DateTime jan1 = new DateTime(year, 1, 1);
        int daysOffset = DayOfWeek.Thursday - jan1.DayOfWeek;
        DateTime firstThursday = jan1.AddDays(daysOffset);

        // Get ISO week 1's Monday
        var cal = CultureInfo.InvariantCulture.Calendar;
        int firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        DateTime firstMonday = firstThursday.AddDays(-3);

        // Now calculate the week's Monday
        DateTime weekStart = firstMonday.AddDays((week - 1) * 7);
        DateTime weekEnd = weekStart.AddDays(6);

        return (weekStart, weekEnd);


    }

    public static string GetYearWeek(DateTime date)
    {
        // Use ISO 8601 week definition: week starts on Monday and the first week has at least 4 days
        CultureInfo cul = CultureInfo.InvariantCulture;
        Calendar cal = cul.Calendar;

        // Get ISO 8601 week number
        int weekNum = cal.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

        // Handle special case: if date is in the first days of January but belongs to the last week of previous year
        // or last days of December but belongs to week 1 of next year
        int year = date.Year;

        if (weekNum >= 52 && date.Month == 1)
        {
            year -= 1;
        }
        else if (weekNum == 1 && date.Month == 12)
        {
            year += 1;
        }

        return $"{year}{weekNum.ToString("D2")}";
    }

    public static string GetDayNameOrToday(DateTime date)
    {
        try
        {
            DateTime today = DateTime.Today;

            if (date.Date == today)
            {
                return "Today";
            }

            return date.DayOfWeek.ToString();
        }
        catch
        {
            return null;
        }
    }

    public static string GetDueInText(DateTime dueDate)
    {
        DateTime today = DateTime.Today;
        int daysDiff = (dueDate.Date - today).Days;

        if (daysDiff == 0)
        {
            return "Due Today";
        }
        else if (daysDiff > 0)
        {
            return $"Due in {daysDiff} days";
        }
        else // Expired
        {
            if (daysDiff == -1)
            {
                return "Expired Yesterday";
            }
            else
            {
                return $"Expired {-daysDiff} days ago";
            }
        }
    }

    public static string GetMediaType(string mediaPath)
    {
        string extension = Path.GetExtension(mediaPath).ToLower();

        string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp", ".tiff", ".svg" };
        string[] videoExtensions = { ".mp4", ".avi", ".mov", ".mkv", ".flv", ".wmv", ".webm" };
        string[] documentExtensions = { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".rtf" };

        if (Array.Exists(imageExtensions, ext => ext == extension))
        {
            return "IMAGE";
        }
        else if (Array.Exists(videoExtensions, ext => ext == extension))
        {
            return "VIDEO";
        }
        else if (Array.Exists(documentExtensions, ext => ext == extension))
        {
            return "DOCUMENT";
        }
        else
        {
            return "UNKNOWN";
        }
    }

    public static string GenerateSalt()
    {
        var bytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(bytes);
        }
        return Convert.ToBase64String(bytes);
    }

    public static string HashPassword(string password, string salt)
    {
        using (var sha256 = SHA256.Create())
        {
            var combined = Encoding.UTF8.GetBytes(password + salt);
            var hash = sha256.ComputeHash(combined);
            return Convert.ToBase64String(hash);
        }
    }
    public static bool IsStrongPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        // Minimum 8 characters, 1 upper, 1 lower, 1 number, 1 special char
        var pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$";

        return Regex.IsMatch(password, pattern);
    }

}
