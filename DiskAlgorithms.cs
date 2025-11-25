using System;
using System.Collections.Generic;
using System.Linq;

namespace SchedulingSimulator
{
    public static class DiskAlgorithms
    {
        public static (List<long> Path, List<(long From, long To, long Dist)> Steps, long Total, double Average)
            RunDiskAlgorithm(string algName, long head, List<long> req, string dir, long diskSize)
        {
            var path = new List<long> { head };
            var steps = new List<(long From, long To, long Dist)>();

            void MoveTo(long from, long to)
            {
                long dist = Math.Abs(from - to);
                steps.Add((from, to, dist));
                path.Add(to);
            }

            // Work on a copy so caller's list is safe.
            var r = new List<long>(req);

            if (algName == "FCFS")
            {
                foreach (var x in r) MoveTo(path[^1], x);
            }
            else if (algName == "SSTF")
            {
                var pending = new List<long>(r);
                while (pending.Count > 0)
                {
                    long cur = path[^1];
                    long next = pending.OrderBy(x => Math.Abs(x - cur)).First();
                    pending.Remove(next);
                    MoveTo(cur, next);
                }
            }
            else if (algName == "SCAN")
            {
                bool right = dir == "right";
                var left = r.Where(x => x < head).OrderByDescending(x => x).ToList();
                var rightList = r.Where(x => x >= head).OrderBy(x => x).ToList();

                if (right)
                {
                    foreach (var x in rightList) MoveTo(path[^1], x);
                    MoveTo(path[^1], diskSize - 1);
                    foreach (var x in left) MoveTo(path[^1], x);
                }
                else
                {
                    foreach (var x in left) MoveTo(path[^1], x);
                    MoveTo(path[^1], 0);
                    foreach (var x in rightList) MoveTo(path[^1], x);
                }
            }
            else if (algName == "C-SCAN")
            {
                bool right = dir == "right";
                var left = r.Where(x => x < head).OrderBy(x => x).ToList();
                var rightList = r.Where(x => x >= head).OrderBy(x => x).ToList();

                if (right)
                {
                    foreach (var x in rightList) MoveTo(path[^1], x);
                    MoveTo(path[^1], diskSize - 1);
                    MoveTo(path[^1], 0);
                    foreach (var x in left) MoveTo(path[^1], x);
                }
                else
                {
                    foreach (var x in left.OrderByDescending(x => x)) MoveTo(path[^1], x);
                    MoveTo(path[^1], 0);
                    MoveTo(path[^1], diskSize - 1);
                    foreach (var x in rightList) MoveTo(path[^1], x);
                }
            }
            else if (algName == "LOOK")
            {
                bool right = dir == "right";
                var left = r.Where(x => x < head).OrderByDescending(x => x).ToList();
                var rightList = r.Where(x => x >= head).OrderBy(x => x).ToList();

                if (right)
                {
                    foreach (var x in rightList) MoveTo(path[^1], x);
                    foreach (var x in left) MoveTo(path[^1], x);
                }
                else
                {
                    foreach (var x in left) MoveTo(path[^1], x);
                    foreach (var x in rightList) MoveTo(path[^1], x);
                }
            }
            else if (algName == "C-LOOK")
            {
                bool right = dir == "right";
                var left = r.Where(x => x < head).OrderBy(x => x).ToList();
                var rightList = r.Where(x => x >= head).OrderBy(x => x).ToList();

                if (right)
                {
                    foreach (var x in rightList) MoveTo(path[^1], x);
                    if (left.Count > 0)
                    {
                        MoveTo(path[^1], left.First());
                        foreach (var x in left.Skip(1)) MoveTo(path[^1], x);
                    }
                }
                else
                {
                    foreach (var x in left.OrderByDescending(x => x)) MoveTo(path[^1], x);
                    if (rightList.Count > 0)
                    {
                        MoveTo(path[^1], rightList.First());
                        foreach (var x in rightList.Skip(1)) MoveTo(path[^1], x);
                    }
                }
            }

            long total = steps.Sum(s => s.Dist);
            double avg = req.Count > 0 ? (double)total / req.Count : 0.0;

            return (path, steps, total, avg);
        }
    }
}
