using System;
using System.Windows.Forms;

namespace SchedulingSimulator
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void btnCpu_Click(object sender, EventArgs e)
        {
            var form = new CpuForm();
            form.ShowDialog();
        }

        private void btnDisk_Click(object sender, EventArgs e)
        {
            var form = new DiskForm();
            form.ShowDialog();
        }
    }
}
