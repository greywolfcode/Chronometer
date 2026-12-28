using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Chronometer
{
    public class DefaultsData
    {
        [JsonPropertyName("event_host_name")]
        public string EventHostName { get; set; }

        [JsonPropertyName("event_name")]
        public string EventName { get; set; }

        [JsonPropertyName("event_hour")]
        public int EventHour { get; set; }

        [JsonPropertyName("event_minute")]
        public int EventMinute { get; set; }

        [JsonPropertyName("time_state")]
        public string TimeState { get; set; }

        [JsonPropertyName("text_colour")]
        public int[] TextColour { get; set; }

        [JsonPropertyName("background_colour")]
        public int[] BackgroundColour { get; set; }

        public DefaultsData()
        {
            EventHostName = "";
            EventName = "";
            EventHour = 0;
            EventMinute = 0;
            TimeState = "pm";
            TextColour = new int[] { 0, 0, 0, 255 };
            BackgroundColour = new int[] { 255, 255, 255, 255 };
        }
        public DefaultsData(string EventHostName, string EventName, int EventHour, int EventMinute, string TimeState, int[] TextColour, int[] BackgroundColour)
        {
            this.EventHostName = EventHostName;
            this.EventName = EventName;
            this.EventHour = EventHour;
            this.EventMinute = EventMinute;
            this.TimeState = TimeState;
            this.TextColour = TextColour;
            this.BackgroundColour = BackgroundColour;
        }
    }
}
