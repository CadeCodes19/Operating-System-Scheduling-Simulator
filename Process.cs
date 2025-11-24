using System;
using System.Collections.Generic;

namespace SchedulingSimulator
{
    public class Proc
    {
        public string Id { get; set; }
        public int Arrival { get; set; }
        public int Burst { get; set; }
        public int Priority { get; set; } // Added for Priority Scheduling
        public int Remaining { get; set; }
        public int Start { get; set; } = -1;
        public int Finish { get; set; } = -1;
        public int Turnaround { get; set; }
        public int Waiting { get; set; }
        public int Response { get; set; } = -1;
        public List<(int start, int end)> Slices { get; set; } = new List<(int, int)>();

        public Proc(string id, int arrival, int burst, int priority = 0)
        {
            Id = id;
            Arrival = arrival;
            Burst = burst;
            Priority = priority;
            Remaining = burst;
        }
    }
}
