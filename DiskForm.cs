using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SchedulingSimulator
{
    public partial class DiskForm : Form
    {
        private List<long> _diskRequests = new List<long>();
        private List<long> _diskPath = new List<long>();
        private long _currentDiskSize = 200;

        public DiskForm()
        {
            InitializeComponent();
            cmbDiskAlg.SelectedIndex = 0;
            SetupDiskGrid();
        }

        private void SetupDiskGrid()
        {
            dgvDiskSteps.Columns.Clear();
            dgvDiskSteps.Columns.Add("Step", "Step");
            dgvDiskSteps.Columns.Add("From", "From");
            dgvDiskSteps.Columns.Add("To", "To");
            dgvDiskSteps.Columns.Add("Distance", "Distance");
        }

        private void btnDiskAdd_Click(object sender, EventArgs e)
        {
            long req = (long)numDiskRequest.Value;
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
            long head = (long)numDiskHead.Value;
            long diskSize = (long)numDiskSize.Value;
            _currentDiskSize = diskSize;
            string dir = radDiskRight.Checked ? "right" : "left";

            var result = DiskAlgorithms.RunDiskAlgorithm(alg, head, _diskRequests, dir, diskSize);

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

            g.DrawLine(Pens.Black, xOffset, yOffset, xOffset + w, yOffset);
            g.DrawString("0", this.Font, Brushes.Black, xOffset, yOffset - 15);
            g.DrawString((_currentDiskSize - 1).ToString(), this.Font, Brushes.Black, xOffset + w - 20, yOffset - 15);

            float stepHeight = (float)h / _diskPath.Count;
            if (stepHeight < 10) stepHeight = 10;

            PointF[] points = new PointF[_diskPath.Count];

            for (int i = 0; i < _diskPath.Count; i++)
            {
                long val = _diskPath[i];
                float x = xOffset + ((float)val / (_currentDiskSize - 1) * w);
                float y = yOffset + (i * stepHeight) + 10;

                points[i] = new PointF(x, y);

                g.FillEllipse(Brushes.Red, x - 3, y - 3, 6, 6);
                g.DrawString(val.ToString(), this.Font, Brushes.Black, x + 5, y - 5);
            }

            g.DrawLines(Pens.Blue, points);
        }
    }
}
