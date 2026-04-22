using Godot;
using System;

namespace PlantGrower
{
    public partial class DayTimer : Node
    {
        private float _timeElapsed = 0.0f;
        private int _currentDay = 0;
        private bool _isPaused = false;

        private Timer _eventWarningTimer;

        public event Action<int> DayChanged;
        public event Action<int> EventWarning;
        public event Action<int> EventTriggered;

        public override void _Ready()
        {
            _eventWarningTimer = new Timer();
            _eventWarningTimer.OneShot = true;
            _eventWarningTimer.Timeout += OnEventWarningTimeout;
            AddChild(_eventWarningTimer);
        }

        public override void _Process(double delta)
        {
            if (_isPaused) return;

            _timeElapsed += (float)delta;

            if (_timeElapsed >= GameConstants.DayDurationSeconds)
            {
                AdvanceDay();
            }

            CheckForEventWarning();
        }

        private void AdvanceDay()
        {
            _timeElapsed -= GameConstants.DayDurationSeconds;
            _currentDay++;
            DayChanged?.Invoke(_currentDay);

            if (IsEventDay(_currentDay))
            {
                EventTriggered?.Invoke(_currentDay);
            }
        }

        private void CheckForEventWarning()
        {
            int nextEventDay = GetNextEventDay(_currentDay);
            if (nextEventDay == 0) return;

            float secondsUntilEvent = (nextEventDay - _currentDay - 1) * GameConstants.DayDurationSeconds 
                                      + (GameConstants.DayDurationSeconds - _timeElapsed);

            if (secondsUntilEvent <= GameConstants.EventWarningSeconds + 0.1f 
                && secondsUntilEvent > GameConstants.EventWarningSeconds - 0.1f)
            {
                EventWarning?.Invoke(nextEventDay);
            }
        }

        private void OnEventWarningTimeout()
        {
        }

        public bool IsEventDay(int day)
        {
            return day > 0 && day % 5 == 0;
        }

        public int GetNextEventDay(int currentDay)
        {
            int nextEvent = ((currentDay / 5) + 1) * 5;
            return nextEvent;
        }

        public EventType GetEventTypeForDay(int day)
        {
            if (!IsEventDay(day)) return EventType.LightRain;

            int eventIndex = (day / 5 - 1) % 10;
            return eventIndex switch
            {
                0 => EventType.LightRain,
                1 => EventType.Lawnmower,
                2 => EventType.HeavyRain,
                3 => EventType.Drought,
                4 => EventType.BeeSwarm,
                5 => EventType.WindStorm,
                6 => EventType.FertilizerDrop,
                7 => EventType.PestInvasion,
                8 => EventType.PerfectWeather,
                9 => EventType.MegaLawnmower,
                _ => EventType.LightRain
            };
        }

        public void Pause()
        {
            _isPaused = true;
        }

        public void Resume()
        {
            _isPaused = false;
        }

        public void Reset()
        {
            _timeElapsed = 0.0f;
            _currentDay = 0;
            _isPaused = false;
        }

        public int GetCurrentDay() => _currentDay;
        public float GetTimeUntilNextDay() => GameConstants.DayDurationSeconds - _timeElapsed;
        public float GetProgressThroughDay() => _timeElapsed / GameConstants.DayDurationSeconds;
    }
}
