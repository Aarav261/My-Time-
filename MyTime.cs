namespace MyTime;

public class MyTime
{
    private int _hours;
    private int _minutes;
    private int _seconds;
    
    public MyTime(int hours, int minutes, int seconds)
    {
        SetTime(hours, minutes, seconds);
    }
    
    public void SetTime(int hours, int minutes, int seconds)
    {
        if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59 || seconds < 0 || seconds > 59)
            throw new ArgumentException("Invalid hour, minute, or second!");
        _hours = hours;
        _minutes = minutes;
        _seconds = seconds;
    }
    
    public void SetHours(int hours)
    {
        if (hours < 0 || hours > 23)
            throw new ArgumentException("Invalid hour, minute, or second!");
        _hours = hours;
    }
    
    public void SetMinutes(int minutes)
    {
        if (minutes < 0 || minutes > 59)
            throw new ArgumentException("Invalid hour, minute, or second!");
        _minutes = minutes;
    }
    
    public void SetSeconds(int seconds)
    {
        if (seconds < 0 || seconds > 59)
            throw new ArgumentException("Invalid hour, minute, or second!");
        _seconds = seconds;
    }
    
    public int GetHours()
    {
        return _hours;
    }
    
    public int GetMinutes()
    {
        return _minutes;
    }
    
    public int GetSeconds()
    {
        return _seconds;
    }
    
    public override string ToString()
    {
        return $"{_hours:D2}:{_minutes:D2}:{_seconds:D2}";
    }
    
    public MyTime NextSecond()
    {
        _seconds++;
        if (_seconds >= 60)
        {
            _seconds = 0;
            NextMinute();
        }
        return this;
    }
    
    public MyTime PreviousSecond()
    {
        _seconds--;
        if (_seconds < 0)
        {
            _seconds = 59;
            PreviousMinute();
        }

        return this;
    }
    
    public MyTime NextMinute()
    {
        _minutes++;
        if (_minutes >= 60)
        {
            _minutes = 0;
            NextHour();
        }
        return this;
    }
    
    public MyTime PreviousMinute()
    {
        _minutes--;
        if (_minutes < 0)
        {
            _minutes = 59;
            PreviousHour();
        }
        return this;
    }
    
    public MyTime NextHour()
    {
        _hours++;
        if (_hours >= 24)
        {
            _hours = 0;
        }
        return this;
    }
    
    public MyTime PreviousHour()
    {
        _hours--;
        if (_hours < 0)
        {
            _hours = 23;
        }
        return this;
    }
    
    
    
    
    
}

