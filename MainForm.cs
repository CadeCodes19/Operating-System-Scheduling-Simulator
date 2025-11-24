using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SchedulingSimulator
{
    public partial class MainForm : Form
    {
        // CPU Data
        private List<Proc> _cpuProcesses = new List<Proc>();
        private List<Proc> _cpuResults = new List<Proc>();

        // Disk Data
        private List<int> _diskRequests = new List<int>();
        private List<int> _diskPath = new List<int>();

        public MainForm()
        {
            InitializeComponent();
            
            // Defaults
            cmbCpuAlg.SelectedIndex = 0;
            cmbDiskAlg.SelectedIndex = 0;
            
            // Setup DataGridViews
            SetupCpuGrid();
            SetupDiskGrid();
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

        private void SetupDiskGrid()
        {
            dgvDiskSteps.Columns.Clear();
            dgvDiskSteps.Columns.Add("Step", "Step");
            dgvDiskSteps.Columns.Add("From", "From");
            dgvDiskSteps.Columns.Add("To", "To");
            dgvDiskSteps.Columns.Add("Distance", "Distance");
        }

        // ==========================================
        // CPU SCHEDULING EVENTS
        // ==========================================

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
            int priority = (int)numCpuPriority.Value;

            _cpuProcesses.Add(new Proc(pid, arrival, burst, priority));
            
            // Auto-increment PID for convenience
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

            bool isPriority = cmbCpuAlg.SelectedItem.ToString().Contains("Priority");
            lblCpuPriority.Visible = isPriority;
            numCpuPriority.Visible = isPriority;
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

            // Clone list to avoid modifying original inputs across multiple runs
            var input = CpuAlgorithms.CloneList(_cpuProcesses);

            switch (alg)
            {
                case "FCFS":
                    _cpuResults = CpuAlgorithms.RunFcfs(input);
                    break;
                case "SJF (Non-Preemptive)":
                    _cpuResults = CpuAlgorithms.RunSjfNonPreemptive(input);
                    break;
                case "SJF (Preemptive)":
                    _cpuResults = CpuAlgorithms.RunSjfPreemptive(input);
                    break;
                case "Priority (Non-Preemptive)":
                    _cpuResults = CpuAlgorithms.RunPriorityNonPreemptive(input);
                    break;
                case "Priority (Preemptive)":
                    _cpuResults = CpuAlgorithms.RunPriorityPreemptive(input);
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
                lblCpuAvgTurn.Text = $"Average Turnaround Time: {totalTurn / _cpuResults.Count:F2}";
                lblCpuAvgWait.Text = $"Average Waiting Time: {totalWait / _cpuResults.Count:F2}";
            }

            panelCpuGantt.Invalidate(); // Trigger repaint
        }

        private void panelCpuGantt_Paint(object sender, PaintEventArgs e)
        {
            if (_cpuResults == null || _cpuResults.Count == 0) return;

            Graphics g = e.Graphics;
            int x = 10;
            int y = 20;
            int height = 40;
            int scale = 20; // Pixels per time unit

            // Collect all slices
            var slices = new List<(string id, int start, int end)>();
            foreach (var p in _cpuResults)
            {
                foreach (var s in p.Slices)
                {
                    slices.Add((p.Id, s.start, s.end));
                }
            }
            slices = slices.OrderBy(s => s.start).ToList();

            // Draw slices
            foreach (var s in slices)
            {
                int width = (s.end - s.start) * scale;
                Rectangle rect = new Rectangle(x + (s.start * scale), y, width, height);
                
                // Draw box
                g.FillRectangle(Brushes.LightBlue, rect);
                g.DrawRectangle(Pens.Black, rect);
                
                // Draw PID
                g.DrawString(s.id, this.Font, Brushes.Black, rect.X + 2, rect.Y + 12);
                
                // Draw Start Time
                g.DrawString(s.start.ToString(), this.Font, Brushes.Black, rect.X, rect.Y + height + 2);
            }

            // Draw final end time
            if (slices.Count > 0)
            {
                var last = slices.Last();
                int finalX = x + (last.end * scale);
                g.DrawString(last.end.ToString(), this.Font, Brushes.Black, finalX, y + height + 2);
            }
        }

        // ==========================================
        // DISK SCHEDULING EVENTS
        // ==========================================

        private void btnDiskAdd_Click(object sender, EventArgs e)
        {
            int req = (int)numDiskRequest.Value;
            _diskRequests.Add(req);
            lstDiskRequests.Items.Add(req);
        }

        private void btnDiskRemove_Click(object sender, EventArgs e)
        {
            if (lstDiskRequests.SelectedIndex != -1)
            {
                int idx = lstDiskRequests.SelectedIndex;
                _diskRequests.RemoveAt(idx);
                lstDiskRequests.Items.RemoveAt(idx);
            }
        }

        private void btnDiskClear_Click(object sender, EventArgs e)
        {
            _diskRequests.Clear();
            lstDiskRequests.Items.Clear();
            _diskPath.Clear();
            dgvDiskSteps.Rows.Clear();
            rtbDiskPath.Clear();
            panelDiskGantt.Invalidate();
            lblDiskTotalSeek.Text = "Total Seek Time:";
            lblDiskAvgSeek.Text = "Average Seek Time:";
        }

        private void cmbDiskAlg_SelectedIndexChanged(object sender, EventArgs e)
        {
            string alg = cmbDiskAlg.SelectedItem.ToString();
            bool needsDir = alg == "SCAN" || alg == "C-SCAN" || alg == "LOOK" || alg == "C-LOOK";
            grpDiskDirection.Visible = needsDir;
        }

        private void btnDiskCalculate_Click(object sender, EventArgs e)
        {
            if (_diskRequests.Count == 0)
            {
                MessageBox.Show("No disk requests.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string alg = cmbDiskAlg.SelectedItem.ToString();
            int head = (int)numDiskHead.Value;
            string dir = radDiskRight.Checked ? "right" : "left";

            var result = DiskAlgorithms.RunDiskAlgorithm(alg, head, _diskRequests, dir);

            // Update UI
            _diskPath = result.Path;
            rtbDiskPath.Text = string.Join(" -> ", result.Path);

            dgvDiskSteps.Rows.Clear();
            for (int i = 0; i < result.Steps.Count; i++)
            {
                var s = result.Steps[i];
                dgvDiskSteps.Rows.Add(i + 1, s.From, s.To, s.Dist);
            }

            lblDiskTotalSeek.Text = $"Total Seek Time: {result.Total}";
            lblDiskAvgSeek.Text = $"Average Seek Time: {result.Average:F2}";

            panelDiskGantt.Invalidate();
        }

        private void panelDiskGantt_Paint(object sender, PaintEventArgs e)
        {
            if (_diskPath == null || _diskPath.Count < 2) return;

            Graphics g = e.Graphics;
            int w = panelDiskGantt.Width - 40;
            int h = panelDiskGantt.Height - 40;
            int xOffset = 20;
            int yOffset = 20;

            // Draw axis (0 to 199)
            g.DrawLine(Pens.Black, xOffset, yOffset, xOffset + w, yOffset);
            g.DrawString("0", this.Font, Brushes.Black, xOffset, yOffset - 15);
            g.DrawString("199", this.Font, Brushes.Black, xOffset + w - 20, yOffset - 15);

            // Plot points
            // X coordinate is proportional to cylinder value (0-199)
            // Y coordinate increases with time (step index)

            float stepHeight = (float)h / _diskPath.Count;
            if (stepHeight < 10) stepHeight = 10; // Min height

            PointF[] points = new PointF[_diskPath.Count];

            for (int i = 0; i < _diskPath.Count; i++)
            {
                float val = _diskPath[i];
                float x = xOffset + (val / 199.0f * w);
                float y = yOffset + (i * stepHeight) + 10; // Start slightly below axis

                points[i] = new PointF(x, y);

                // Draw point
                g.FillEllipse(Brushes.Red, x - 3, y - 3, 6, 6);
                g.DrawString(val.ToString(), this.Font, Brushes.Black, x + 5, y - 5);
            }

            // Draw lines connecting points
            g.DrawLines(Pens.Blue, points);
        }
    }
}
