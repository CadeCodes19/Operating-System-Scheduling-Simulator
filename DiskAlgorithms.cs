using System;
using System.Collections.Generic;
using System.Linq;

namespace SchedulingSimulator
{
    public static class DiskAlgorithms
    {
        public static (List<int> Path, List<(int From, int To, int Dist)> Steps, int Total, double Average)
            RunDiskAlgorithm(string algName, int head, List<int> req, string dir)
        {
            var path = new List<int> { head };
            var steps = new List<(int From, int To, int Dist)>();

            void MoveTo(int from, int to)
            {
                int dist = Math.Abs(from - to);
                steps.Add((from, to, dist));
                path.Add(to);
            }

            // Work on a copy so caller's list is safe.
            var r = new List<int>(req);

            if (algName == "FCFS")
            {
                foreach (var x in r) MoveTo(path[^1], x);
            }
            else if (algName == "SSTF")
            {
                var pending = new List<int>(r);
                while (pending.Count > 0)
                {
                    int cur = path[^1];
                    int next = pending.OrderBy(x => Math.Abs(x - cur)).First();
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
                    MoveTo(path[^1], 199);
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
                    MoveTo(path[^1], 199);
                    MoveTo(path[^1], 0);
                    foreach (var x in left) MoveTo(path[^1], x);
                }
                else
                {
                    foreach (var x in left.OrderByDescending(x => x)) MoveTo(path[^1], x);
                    MoveTo(path[^1], 0);
                    MoveTo(path[^1], 199);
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

            int total = steps.Sum(s => s.Dist);
            double avg = req.Count > 0 ? (double)total / req.Count : 0.0;

            return (path, steps, total, avg);
        }
    }
}
