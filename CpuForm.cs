using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SchedulingSimulator
{
    public partial class CpuForm : Form
    {
        private List<Proc> _cpuProcesses = new List<Proc>();
        private List<Proc> _cpuResults = new List<Proc>();

        public CpuForm()
        {
            InitializeComponent();
            cmbCpuAlg.SelectedIndex = 0;
            cmbCpuTimeUnit.SelectedIndex = 0;
            SetupCpuGrid();
        }

        private void SetupCpuGrid()
        {
            dgvCpuResults.Columns.Clear();
            dgvCpuResults.Columns.Add("PID", "PID");
            dgvCpuResults.Columns.Add("Arrival", "Arrival");
            dgvCpuResults.Columns.Add("Burst", "Burst");
            dgvCpuResults.Columns.Add("Start", "Start");
            dgvCpuResults.Columns.Add("Finish", "Finish");
            dgvCpuResults.Columns.Add("Turnaround", "Turnaround");
            dgvCpuResults.Columns.Add("Waiting", "Waiting");
            dgvCpuResults.Columns.Add("Response", "Response");
        }

        private void btnCpuAdd_Click(object sender, EventArgs e)
        {
            string pid = txtCpuPid.Text.Trim();
            if (string.IsNullOrEmpty(pid))
            {
                MessageBox.Show("Please enter a Process ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (_cpuProcesses.Any(p => p.Id == pid))
            {
                MessageBox.Show("Process ID must be unique.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int arrival = (int)numCpuArrival.Value;
            int burst = (int)numCpuBurst.Value;

            _cpuProcesses.Add(new Proc(pid, arrival, burst));
            
            txtCpuPid.Text = "P" + (_cpuProcesses.Count + 1);
            
            MessageBox.Show($"Added {pid} (Arr: {arrival}, Burst: {burst})", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCpuClear_Click(object sender, EventArgs e)
        {
            _cpuProcesses.Clear();
            _cpuResults.Clear();
            dgvCpuResults.Rows.Clear();
            panelCpuGantt.Invalidate();
            lblCpuAvgTurn.Text = "Average Turnaround Time:";
            lblCpuAvgWait.Text = "Average Waiting Time:";
            txtCpuPid.Text = "P1";
        }

        private void cmbCpuAlg_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isRoundRobin = cmbCpuAlg.SelectedItem.ToString() == "Round Robin";
            lblCpuQuantum.Visible = isRoundRobin;
            numCpuQuantum.Visible = isRoundRobin;
        }

        private void btnCpuCalculate_Click(object sender, EventArgs e)
        {
            if (_cpuProcesses.Count == 0)
            {
                MessageBox.Show("No processes to schedule.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string alg = cmbCpuAlg.SelectedItem.ToString();
            int quantum = (int)numCpuQuantum.Value;

            var input = CpuAlgorithms.CloneList(_cpuProcesses);

            switch (alg)
            {
                case "FCFS":
                    _cpuResults = CpuAlgorithms.RunFcfs(input);
                    break;
                case "SJF (Non-Preemptive)":
                    _cpuResults = CpuAlgorithms.RunSjfNonPreemptive(input);
                    break;
                case "SRTF":
                    _cpuResults = CpuAlgorithms.RunSjfPreemptive(input);
                    break;
                case "Round Robin":
                    _cpuResults = CpuAlgorithms.RunRoundRobin(input, quantum);
                    break;
            }

            DisplayCpuResults();
        }

        private void DisplayCpuResults()
        {
            dgvCpuResults.Rows.Clear();
            double totalTurn = 0;
            double totalWait = 0;

            foreach (var p in _cpuResults)
            {
                dgvCpuResults.Rows.Add(p.Id, p.Arrival, p.Burst, p.Start, p.Finish, p.Turnaround, p.Waiting, p.Response);
                totalTurn += p.Turnaround;
                totalWait += p.Waiting;
            }

            if (_cpuResults.Count > 0)
            {
                string unit = "ms";
                if (cmbCpuTimeUnit.SelectedItem != null)
                {
                    unit = cmbCpuTimeUnit.SelectedItem.ToString();
                }

                lblCpuAvgTurn.Text = $"Average Turnaround Time: {FormatTime(totalTurn / _cpuResults.Count, unit)}";
                lblCpuAvgWait.Text = $"Average Waiting Time: {FormatTime(totalWait / _cpuResults.Count, unit)}";
            }

            panelCpuGantt.Invalidate();
        }
        

        private void panelCpuGantt_Paint(object sender, PaintEventArgs e)
        {
            if (_cpuResults == null || _cpuResults.Count == 0) return;

            Graphics g = e.Graphics;
            int x = 10;
            int y = 20;
            int height = 40;
            int scale = 20;

            var rawSlices = new List<(string id, int start, int end)>();
            foreach (var p in _cpuResults)
            {
                foreach (var s in p.Slices)
                {
                    rawSlices.Add((p.Id, s.start, s.end));
                }
            }
            rawSlices = rawSlices.OrderBy(s => s.start).ToList();

            var slices = new List<(string id, int start, int end)>();
            if (rawSlices.Count > 0)
            {
                var current = rawSlices[0];
                for (int i = 1; i < rawSlices.Count; i++)
                {
                    var next = rawSlices[i];
                    if (next.id == current.id && next.start == current.end)
                    {
                        // Merge
                        current = (current.id, current.start, next.end);
                    }
                    else
                    {
                        slices.Add(current);
                        current = next;
                    }
                }
                slices.Add(current);
            }

            foreach (var s in slices)
            {
                int width = (s.end - s.start) * scale;
                Rectangle rect = new Rectangle(x + (s.start * scale), y, width, height);
                
                g.FillRectangle(Brushes.LightBlue, rect);
                g.DrawRectangle(Pens.Black, rect);
                
                // Center text
                SizeF textSize = g.MeasureString(s.id, this.Font);
                float textX = rect.X + (rect.Width - textSize.Width) / 2;
                float textY = rect.Y + (rect.Height - textSize.Height) / 2;

                g.DrawString(s.id, this.Font, Brushes.Black, textX, textY);
                g.DrawString(s.start.ToString(), this.Font, Brushes.Black, rect.X, rect.Y + height + 2);
            }

            if (slices.Count > 0)
            {
                var last = slices.Last();
                int finalX = x + (last.end * scale);
                g.DrawString(last.end.ToString(), this.Font, Brushes.Black, finalX, y + height + 2);
            }
        }

        private string FormatTime(double value, string unit)
        {
            // value is in the 'unit' units.
            // We want to break it down into smaller units, but not larger ones than 'unit'.
            
            List<string> parts = new List<string>();
            double remainder = value;

            if (unit == "Hours")
            {
                int h = (int)remainder;
                remainder = (remainder - h) * 60;
                parts.Add($"{h}h");
                
                int m = (int)remainder;
                remainder = (remainder - m) * 60;
                parts.Add($"{m}m");

                int s = (int)remainder;
                remainder = (remainder - s) * 1000;
                parts.Add($"{s}s");

                int ms = (int)Math.Round(remainder);
                parts.Add($"{ms}ms");
            }
            else if (unit == "Minutes")
            {
                int m = (int)remainder;
                remainder = (remainder - m) * 60;
                parts.Add($"{m}m");

                int s = (int)remainder;
                remainder = (remainder - s) * 1000;
                parts.Add($"{s}s");

                int ms = (int)Math.Round(remainder);
                parts.Add($"{ms}ms");
            }
            else if (unit == "Seconds")
            {
                int s = (int)remainder;
                remainder = (remainder - s) * 1000;
                parts.Add($"{s}s");

                int ms = (int)Math.Round(remainder);
                parts.Add($"{ms}ms");
            }
            else // Milliseconds or default
            {
                parts.Add($"{value:F2}ms");
            }

            // Filter out zero parts? The prompt says "show hours, minutes, seconds..." 
            // which might imply showing them even if zero, OR just the available slots.
            // "Mixed units" usually hides zero parts, e.g. "1h 30s" (0m).
            // But "show hours, minutes..." could be interpreted as a fixed format.
            // Given "mixed units" in the first sentence, I will hide trailing zeros or keep it clean.
            // However, "1h 0m 0s 0ms" is very verbose.
            // Let's stick to showing non-zero parts, BUT if the user explicitly asked for the list, 
            // maybe they want the precision.
            // "If the user selects hours, show hours, minutes, seconds, and milliseconds."
            // I will show all parts to be safe and strictly compliant.
            
            return string.Join(" ", parts);
        }
    }
}
