using System;
using System.Collections.Generic;
using System.Linq;

namespace SchedulingSimulator
{
    public static class CpuAlgorithms
    {
        public static List<Proc> CloneList(List<Proc> s)
            => s.Select(p => new Proc(p.Id, p.Arrival, p.Burst, p.Priority)).ToList();

        public static List<Proc> RunFcfs(List<Proc> procs)
        {
            var order = procs.OrderBy(p => p.Arrival).ToList();
            int current = 0;
            foreach (var p in order)
            {
                current = Math.Max(current, p.Arrival);
                p.Start = current;
                p.Response = p.Start - p.Arrival;
                p.Slices.Add((current, current + p.Burst));
                current += p.Burst;
                p.Finish = current;
                p.Turnaround = p.Finish - p.Arrival;
                p.Waiting = p.Turnaround - p.Burst;
            }
            return order;
        }

        public static List<Proc> RunSjfNonPreemptive(List<Proc> procs)
        {
            var ready = new List<Proc>();
            var remaining = procs.OrderBy(p => p.Arrival).ToList();

            int current = 0;
            var done = new List<Proc>();

            while (remaining.Any() || ready.Any())
            {
                ready.AddRange(remaining.Where(p => p.Arrival <= current));
                remaining.RemoveAll(p => p.Arrival <= current);

                if (!ready.Any())
                {
                    current = remaining.First().Arrival;
                    continue;
                }

                var p = ready.OrderBy(p => p.Burst).First();
                ready.Remove(p);

                p.Start = current;
                p.Response = current - p.Arrival;
                p.Slices.Add((current, current + p.Burst));
                current += p.Burst;
                p.Finish = current;
                p.Turnaround = p.Finish - p.Arrival;
                p.Waiting = p.Turnaround - p.Burst;
                done.Add(p);
            }
            return done;
        }

        public static List<Proc> RunSjfPreemptive(List<Proc> procs) // SRTF
        {
            int current = 0;
            int finished = 0;
            var list = procs.OrderBy(p => p.Arrival).ToList();

            while (finished < list.Count)
            {
                var available = list.Where(p => p.Arrival <= current && p.Remaining > 0).ToList();
                if (!available.Any())
                {
                    current = list.Where(p => p.Remaining > 0).Min(p => p.Arrival);
                    continue;
                }

                var p = available.OrderBy(p => p.Remaining).First();

                if (p.Start == -1) p.Start = current;
                if (p.Response == -1) p.Response = current - p.Arrival;

                p.Slices.Add((current, current + 1));
                p.Remaining--;
                current++;

                if (p.Remaining == 0)
                {
                    p.Finish = current;
                    p.Turnaround = p.Finish - p.Arrival;
                    p.Waiting = p.Turnaround - p.Burst;
                    finished++;
                }
            }
            return list;
        }

        public static List<Proc> RunPriorityNonPreemptive(List<Proc> procs)
        {
            var ready = new List<Proc>();
            var remaining = procs.OrderBy(p => p.Arrival).ToList();

            int current = 0;
            var done = new List<Proc>();

            while (remaining.Any() || ready.Any())
            {
                ready.AddRange(remaining.Where(p => p.Arrival <= current));
                remaining.RemoveAll(p => p.Arrival <= current);

                if (!ready.Any())
                {
                    current = remaining.First().Arrival;
                    continue;
                }

                // Lower number = Higher priority usually, but let's assume standard convention:
                // If user didn't specify, we'll assume smaller int = higher priority.
                var p = ready.OrderBy(p => p.Priority).First();
                ready.Remove(p);

                p.Start = current;
                p.Response = current - p.Arrival;
                p.Slices.Add((current, current + p.Burst));
                current += p.Burst;
                p.Finish = current;
                p.Turnaround = p.Finish - p.Arrival;
                p.Waiting = p.Turnaround - p.Burst;
                done.Add(p);
            }
            return done;
        }

        public static List<Proc> RunPriorityPreemptive(List<Proc> procs)
        {
            int current = 0;
            int finished = 0;
            var list = procs.OrderBy(p => p.Arrival).ToList();

            while (finished < list.Count)
            {
                var available = list.Where(p => p.Arrival <= current && p.Remaining > 0).ToList();
                if (!available.Any())
                {
                    current = list.Where(p => p.Remaining > 0).Min(p => p.Arrival);
                    continue;
                }

                var p = available.OrderBy(p => p.Priority).First();

                if (p.Start == -1) p.Start = current;
                if (p.Response == -1) p.Response = current - p.Arrival;

                p.Slices.Add((current, current + 1));
                p.Remaining--;
                current++;

                if (p.Remaining == 0)
                {
                    p.Finish = current;
                    p.Turnaround = p.Finish - p.Arrival;
                    p.Waiting = p.Turnaround - p.Burst;
                    finished++;
                }
            }
            return list;
        }

        public static List<Proc> RunRoundRobin(List<Proc> procs, int quantum)
        {
            var queue = new Queue<Proc>();
            var wait = procs.OrderBy(p => p.Arrival).ToList();
            int current = 0;

            while (queue.Any() || wait.Any())
            {
                while (wait.Any() && wait.First().Arrival <= current)
                {
                    queue.Enqueue(wait.First());
                    wait.RemoveAt(0);
                }

                if (!queue.Any())
                {
                    current = wait.First().Arrival;
                    continue;
                }

                var p = queue.Dequeue();
                if (p.Start == -1) p.Start = current;
                if (p.Response == -1) p.Response = current - p.Arrival;

                int run = Math.Min(quantum, p.Remaining);
                p.Slices.Add((current, current + run));
                p.Remaining -= run;
                current += run;

                while (wait.Any() && wait.First().Arrival <= current)
                {
                    queue.Enqueue(wait.First());
                    wait.RemoveAt(0);
                }

                if (p.Remaining > 0) queue.Enqueue(p);
                else
                {
                    p.Finish = current;
                    p.Turnaround = current - p.Arrival;
                    p.Waiting = p.Turnaround - p.Burst;
                }
            }
            return procs;
        }
    }
}
