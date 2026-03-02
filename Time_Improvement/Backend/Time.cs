namespace Backend
{
    public class Time
    {
        private int _hours;
        private int _minutes;
        private int _seconds;
        private int _milliseconds;

        public Time(int hour = 0, int minute = 0, int second = 0, int millisecond = 0)
        {
            SetTime(hour, minute, second, millisecond);
        }

        public int Hour => _hours;
        public int Minute => _minutes;
        public int Second => _seconds;
        public int Millisecond => _milliseconds;



        
        private void SetTime(int hour, int minute, int second, int millisecond)
        {
            if (hour < 0 || hour > 23) throw new ArgumentOutOfRangeException(nameof(hour), "Hour must be between 0 and 23.");
            if (minute < 0 || minute > 59) throw new ArgumentOutOfRangeException(nameof(minute), "Minute must be between 0 and 59.");
            if (second < 0 || second > 59) throw new ArgumentOutOfRangeException(nameof(second), "Second must be between 0 and 59.");
            if (millisecond < 0 || millisecond > 999) throw new ArgumentOutOfRangeException(nameof(millisecond), "Millisecond must be between 0 and 999.");
            _hours = hour;
            _minutes = minute;
            _seconds = second;
            _milliseconds = millisecond;
        }


        public override string ToString()

        {
            int localhour;
            string tt = "AM";
            if (Hour == 12)
            {
                tt = "PM";
                localhour = Hour;
                return $"{localhour:00}:{Minute:00}:{Second:00}.{Millisecond:000} {tt}";
            }
            else if (Hour > 12)
            {
                tt = "PM";
                localhour = Hour - 12;
                return $"{localhour:00}:{Minute:00}:{Second:00}.{Millisecond:000} {tt}";
            }
            else if (Hour == 00)
            {
                tt = "AM";
                localhour = 12;
                return $"{localhour:00}:{Minute:00}:{Second:00}.{Millisecond:000} {tt}";
            }


            return $"{Hour:00}:{Minute:00}:{Second:00}.{Millisecond:000} {tt}";
        }

        public int ToMilliseconds()
        {
            var hours = Hour * 3600000;
            var minutes = Minute * 60000;
            var seconds = Second * 1000;
            var milliseconds = Millisecond;

            return hours + minutes + seconds + milliseconds;
        }

        public int ToSeconds()
        {
            return ToMilliseconds() / 1000;
        }
        public int ToMinutes()
        {
            return ToMilliseconds() / 60000;
        }
        public Time Add(Time t)
        {
            var totalMillisenconds = Millisecond + t.Millisecond;
            var extraSeconds = totalMillisenconds / 1000;
            var milliseconds = totalMillisenconds % 1000;

            var totalSeconds = Second + extraSeconds + t.Second;
            var extraMinutes = totalSeconds / 60;
            var seconds = totalSeconds % 60;

            var totalMinutes = Minute + extraMinutes + t.Minute;
            var extraHour = totalMinutes / 60;
            var minutes = totalMinutes % 60;

            var totalHour = Hour + extraHour + t.Hour;
            var hours = totalHour % 24;
            var newHour = new Time(hours, minutes, seconds, milliseconds);

            return newHour;
        }

        public bool IsOtherDay(Time t)
        {
            return ToMilliseconds() + t.ToMilliseconds() >= 86400000;

        }
    }
}
