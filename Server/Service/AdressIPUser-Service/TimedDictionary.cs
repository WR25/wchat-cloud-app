namespace WhatsappCloudApp.Server.Service.AdressIPUser_Service
{
    using System;
    using System.Collections.Generic;
    using System.Timers;

    public class TimedDictionary<TKey, TValue>
    {
        private Dictionary<TKey, TValue> _dictionary = new Dictionary<TKey, TValue>();
        private Dictionary<TKey, Timer> _timers = new Dictionary<TKey, Timer>();
        private readonly double _duration;

        public TimedDictionary(double durationInMilliseconds)
        {
            _duration = durationInMilliseconds;
        }

        public void Add(TKey key, TValue value)
        {
            if (_dictionary.ContainsKey(key))
            {
                // Reset the timer if the key already exists
                _timers[key].Stop();
                _timers[key].Start();
            }
            else
            {
                _dictionary.Add(key, value);
                var timer = new Timer(_duration);
                timer.Elapsed += (sender, e) => RemoveKey(key);
                timer.AutoReset = false; // Ensure the timer runs only once
                timer.Start();
                _timers.Add(key, timer);
            }
        }

        private void RemoveKey(TKey key)
        {
            if (_dictionary.ContainsKey(key))
            {
                _dictionary.Remove(key);
                _timers[key].Dispose(); // Clean up the timer
                _timers.Remove(key);
                Console.WriteLine($"Key {key} removed after {_duration} milliseconds.");
            }
        }

        // Method to display the current items in the dictionary (for testing)
        public void DisplayItems()
        {
            foreach (var item in _dictionary)
            {
              
            }
        }
        public TValue Get(TKey key)
        {
            return _dictionary[key];
        }
    }

}
