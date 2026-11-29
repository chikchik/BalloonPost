using System;

namespace Gameson
{
    public static class TimeUtils
    {
        public static int Timestamp => (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp);
            return dateTime;
        }
    }
}