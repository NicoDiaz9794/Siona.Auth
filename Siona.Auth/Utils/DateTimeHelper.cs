namespace Siona.Auth.Utils
{
	public static class DateTimeHelper
	{
		private static readonly TimeZoneInfo ColombiaTimeZone =
			TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");

		public static DateTime GetColombiaTime()
		{
			return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ColombiaTimeZone);
		}

		public static DateTime ConvertFromUtcToColombia(DateTime utcDateTime)
		{
			return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, ColombiaTimeZone);
		}

		public static DateTime ConvertFromColombiaToUtc(DateTime colombiaDateTime)
		{
			return TimeZoneInfo.ConvertTimeToUtc(colombiaDateTime, ColombiaTimeZone);
		}
	}
}