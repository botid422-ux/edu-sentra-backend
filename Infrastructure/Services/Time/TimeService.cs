    public static class DateAndTime
    {
        public static System.DateTime NP
        {
            get
            {
                var utcNow = System.DateTime.UtcNow;
                var nst = TimeZoneInfo.CreateCustomTimeZone("NST", TimeSpan.FromHours(5.75), "Nepal Standard Time", "Nepal Daylight Time");
                return TimeZoneInfo.ConvertTimeFromUtc(utcNow, nst);
            }

            set
            {
                // Setter is intentionally left empty to make NST a read-only property
            }
        }
    }
