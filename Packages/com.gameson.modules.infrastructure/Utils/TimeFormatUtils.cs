using System;

namespace Gameson
{
    public static class TimeFormatUtils
    {
        private static string H = "h";
        private static string D = "d";
        private static string M = "m";
        private static string S = "s";

        public static void SetLetters(string d, string h, string m, string s)
        {
            D = d;
            H = h;
            M = m;
            S = s;
        }

        public static string ToLongHourCounter(long ticks, bool alwaysHours = false)
        {
            TimeSpan timeSpan = TimeSpan.FromTicks(ticks);
            string hours = timeSpan.Hours > 0 || alwaysHours ? ((int)Math.Truncate(timeSpan.TotalHours)).ToString("###00") + ":" : string.Empty;
            return string.Format("{0}{1:00}:{2:00}", hours, timeSpan.Minutes, timeSpan.Seconds);
        }

        public static string ToStringLongHourMinutesDuration(long ticks)
        {
            TimeSpan timeSpan = TimeSpan.FromTicks(ticks);
            string time = string.Empty;
            if (timeSpan.TotalDays >= 1)
            {
                time += (int)Math.Truncate(timeSpan.TotalDays) + D;
                if (timeSpan.Hours > 0)
                {
                    time += " ";
                    time += timeSpan.Hours + H;
                }
            }
            else if (timeSpan.TotalHours >= 1)
            {
                time += (int)Math.Truncate(timeSpan.TotalHours) + H;
                if (timeSpan.Minutes > 0)
                {
                    time += " ";
                    time += timeSpan.Minutes + M;
                }
            }
            else if (timeSpan.TotalMinutes >= 1)
            {
                time += timeSpan.Minutes + M;
                if (timeSpan.Seconds > 0)
                {
                    time += " ";
                    time += timeSpan.Seconds + S;
                }
            }
            else
            {
                time += timeSpan.Seconds + S;
            }

            return time;
        }

        public static string ToStringLongDaysDuration(long ticks)
        {
            TimeSpan timeSpan = TimeSpan.FromTicks(ticks);
            string time = string.Empty;
            if (timeSpan.TotalDays >= 1)
            {
                time += (int)Math.Truncate(timeSpan.TotalDays) + D;
                if (timeSpan.Hours > 0 || timeSpan.Minutes > 0)
                {
                    time += " ";
                    time += timeSpan.Hours + H;
                }

                if (timeSpan.Minutes > 0)
                {
                    time += " ";
                    time += timeSpan.Minutes + M;
                }
            }
            else
            {
                time = ToStringLongHourMinutesDuration(ticks);
            }

            return time;
        }
    }
}
