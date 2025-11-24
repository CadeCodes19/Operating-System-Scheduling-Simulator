namespace SchedulingSimulator
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabCpu = new System.Windows.Forms.TabPage();
            this.grpCpuResults = new System.Windows.Forms.GroupBox();
            this.lblCpuAvgWait = new System.Windows.Forms.Label();
            this.lblCpuAvgTurn = new System.Windows.Forms.Label();
            this.dgvCpuResults = new System.Windows.Forms.DataGridView();
            this.panelCpuGantt = new System.Windows.Forms.Panel();
            this.grpCpuInput = new System.Windows.Forms.GroupBox();
            this.btnCpuClear = new System.Windows.Forms.Button();
            this.btnCpuCalculate = new System.Windows.Forms.Button();
            this.btnCpuAdd = new System.Windows.Forms.Button();
            this.numCpuQuantum = new System.Windows.Forms.NumericUpDown();
            this.lblCpuQuantum = new System.Windows.Forms.Label();
            this.cmbCpuAlg = new System.Windows.Forms.ComboBox();
            this.lblCpuAlg = new System.Windows.Forms.Label();
            this.numCpuPriority = new System.Windows.Forms.NumericUpDown();
            this.lblCpuPriority = new System.Windows.Forms.Label();
            this.numCpuBurst = new System.Windows.Forms.NumericUpDown();
            this.lblCpuBurst = new System.Windows.Forms.Label();
            this.numCpuArrival = new System.Windows.Forms.NumericUpDown();
            this.lblCpuArrival = new System.Windows.Forms.Label();
            this.txtCpuPid = new System.Windows.Forms.TextBox();
            this.lblCpuPid = new System.Windows.Forms.Label();
            this.tabDisk = new System.Windows.Forms.TabPage();
            this.grpDiskResults = new System.Windows.Forms.GroupBox();
            this.lblDiskAvgSeek = new System.Windows.Forms.Label();
            this.lblDiskTotalSeek = new System.Windows.Forms.Label();
            this.dgvDiskSteps = new System.Windows.Forms.DataGridView();
            this.rtbDiskPath = new System.Windows.Forms.RichTextBox();
            this.panelDiskGantt = new System.Windows.Forms.Panel();
            this.grpDiskInput = new System.Windows.Forms.GroupBox();
            this.btnDiskClear = new System.Windows.Forms.Button();
            this.btnDiskCalculate = new System.Windows.Forms.Button();
            this.btnDiskRemove = new System.Windows.Forms.Button();
            this.btnDiskAdd = new System.Windows.Forms.Button();
            this.lstDiskRequests = new System.Windows.Forms.ListBox();
            this.numDiskRequest = new System.Windows.Forms.NumericUpDown();
            this.lblDiskRequest = new System.Windows.Forms.Label();
            this.grpDiskDirection = new System.Windows.Forms.GroupBox();
            this.radDiskRight = new System.Windows.Forms.RadioButton();
            this.radDiskLeft = new System.Windows.Forms.RadioButton();
            this.cmbDiskAlg = new System.Windows.Forms.ComboBox();
            this.lblDiskAlg = new System.Windows.Forms.Label();
            this.numDiskHead = new System.Windows.Forms.NumericUpDown();
            this.lblDiskHead = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabCpu.SuspendLayout();
            this.grpCpuResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCpuResults)).BeginInit();
            this.grpCpuInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuQuantum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuPriority)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuBurst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuArrival)).BeginInit();
            this.tabDisk.SuspendLayout();
            this.grpDiskResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiskSteps)).BeginInit();
            this.grpDiskInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskRequest)).BeginInit();
            this.grpDiskDirection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskHead)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabCpu);
            this.tabControl1.Controls.Add(this.tabDisk);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1000, 700);
            this.tabControl1.TabIndex = 0;
            // 
            // tabCpu
            // 
            this.tabCpu.Controls.Add(this.grpCpuResults);
            this.tabCpu.Controls.Add(this.grpCpuInput);
            this.tabCpu.Location = new System.Drawing.Point(4, 24);
            this.tabCpu.Name = "tabCpu";
            this.tabCpu.Padding = new System.Windows.Forms.Padding(3);
            this.tabCpu.Size = new System.Drawing.Size(992, 672);
            this.tabCpu.TabIndex = 0;
            this.tabCpu.Text = "CPU Scheduling";
            this.tabCpu.UseVisualStyleBackColor = true;
            // 
            // grpCpuResults
            // 
            this.grpCpuResults.Controls.Add(this.lblCpuAvgWait);
            this.grpCpuResults.Controls.Add(this.lblCpuAvgTurn);
            this.grpCpuResults.Controls.Add(this.dgvCpuResults);
            this.grpCpuResults.Controls.Add(this.panelCpuGantt);
            this.grpCpuResults.Location = new System.Drawing.Point(8, 160);
            this.grpCpuResults.Name = "grpCpuResults";
            this.grpCpuResults.Size = new System.Drawing.Size(976, 504);
            this.grpCpuResults.TabIndex = 1;
            this.grpCpuResults.TabStop = false;
            this.grpCpuResults.Text = "Results";
            // 
            // lblCpuAvgWait
            // 
            this.lblCpuAvgWait.AutoSize = true;
            this.lblCpuAvgWait.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCpuAvgWait.Location = new System.Drawing.Point(300, 470);
            this.lblCpuAvgWait.Name = "lblCpuAvgWait";
            this.lblCpuAvgWait.Size = new System.Drawing.Size(128, 15);
            this.lblCpuAvgWait.TabIndex = 3;
            this.lblCpuAvgWait.Text = "Average Waiting Time:";
            // 
            // lblCpuAvgTurn
            // 
            this.lblCpuAvgTurn.AutoSize = true;
            this.lblCpuAvgTurn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCpuAvgTurn.Location = new System.Drawing.Point(10, 470);
            this.lblCpuAvgTurn.Name = "lblCpuAvgTurn";
            this.lblCpuAvgTurn.Size = new System.Drawing.Size(149, 15);
            this.lblCpuAvgTurn.TabIndex = 2;
            this.lblCpuAvgTurn.Text = "Average Turnaround Time:";
            // 
            // dgvCpuResults
            // 
            this.dgvCpuResults.AllowUserToAddRows = false;
            this.dgvCpuResults.AllowUserToDeleteRows = false;
            this.dgvCpuResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCpuResults.Location = new System.Drawing.Point(6, 150);
            this.dgvCpuResults.Name = "dgvCpuResults";
            this.dgvCpuResults.ReadOnly = true;
            this.dgvCpuResults.RowTemplate.Height = 25;
            this.dgvCpuResults.Size = new System.Drawing.Size(964, 300);
            this.dgvCpuResults.TabIndex = 1;
            // 
            // panelCpuGantt
            // 
            this.panelCpuGantt.AutoScroll = true;
            this.panelCpuGantt.BackColor = System.Drawing.Color.White;
            this.panelCpuGantt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCpuGantt.Location = new System.Drawing.Point(6, 22);
            this.panelCpuGantt.Name = "panelCpuGantt";
            this.panelCpuGantt.Size = new System.Drawing.Size(964, 120);
            this.panelCpuGantt.TabIndex = 0;
            this.panelCpuGantt.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCpuGantt_Paint);
            // 
            // grpCpuInput
            // 
            this.grpCpuInput.Controls.Add(this.btnCpuClear);
            this.grpCpuInput.Controls.Add(this.btnCpuCalculate);
            this.grpCpuInput.Controls.Add(this.btnCpuAdd);
            this.grpCpuInput.Controls.Add(this.numCpuQuantum);
            this.grpCpuInput.Controls.Add(this.lblCpuQuantum);
            this.grpCpuInput.Controls.Add(this.cmbCpuAlg);
            this.grpCpuInput.Controls.Add(this.lblCpuAlg);
            this.grpCpuInput.Controls.Add(this.numCpuPriority);
            this.grpCpuInput.Controls.Add(this.lblCpuPriority);
            this.grpCpuInput.Controls.Add(this.numCpuBurst);
            this.grpCpuInput.Controls.Add(this.lblCpuBurst);
            this.grpCpuInput.Controls.Add(this.numCpuArrival);
            this.grpCpuInput.Controls.Add(this.lblCpuArrival);
            this.grpCpuInput.Controls.Add(this.txtCpuPid);
            this.grpCpuInput.Controls.Add(this.lblCpuPid);
            this.grpCpuInput.Location = new System.Drawing.Point(8, 6);
            this.grpCpuInput.Name = "grpCpuInput";
            this.grpCpuInput.Size = new System.Drawing.Size(976, 148);
            this.grpCpuInput.TabIndex = 0;
            this.grpCpuInput.TabStop = false;
            this.grpCpuInput.Text = "Input";
            // 
            // btnCpuClear
            // 
            this.btnCpuClear.Location = new System.Drawing.Point(870, 100);
            this.btnCpuClear.Name = "btnCpuClear";
            this.btnCpuClear.Size = new System.Drawing.Size(100, 30);
            this.btnCpuClear.TabIndex = 14;
            this.btnCpuClear.Text = "Clear All";
            this.btnCpuClear.UseVisualStyleBackColor = true;
            this.btnCpuClear.Click += new System.EventHandler(this.btnCpuClear_Click);
            // 
            // btnCpuCalculate
            // 
            this.btnCpuCalculate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCpuCalculate.Location = new System.Drawing.Point(750, 100);
            this.btnCpuCalculate.Name = "btnCpuCalculate";
            this.btnCpuCalculate.Size = new System.Drawing.Size(100, 30);
            this.btnCpuCalculate.TabIndex = 13;
            this.btnCpuCalculate.Text = "Calculate";
            this.btnCpuCalculate.UseVisualStyleBackColor = true;
            this.btnCpuCalculate.Click += new System.EventHandler(this.btnCpuCalculate_Click);
            // 
            // btnCpuAdd
            // 
            this.btnCpuAdd.Location = new System.Drawing.Point(630, 100);
            this.btnCpuAdd.Name = "btnCpuAdd";
            this.btnCpuAdd.Size = new System.Drawing.Size(100, 30);
            this.btnCpuAdd.TabIndex = 12;
            this.btnCpuAdd.Text = "Add Process";
            this.btnCpuAdd.UseVisualStyleBackColor = true;
            this.btnCpuAdd.Click += new System.EventHandler(this.btnCpuAdd_Click);
            // 
            // numCpuQuantum
            // 
            this.numCpuQuantum.Location = new System.Drawing.Point(450, 105);
            this.numCpuQuantum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCpuQuantum.Name = "numCpuQuantum";
            this.numCpuQuantum.Size = new System.Drawing.Size(80, 23);
            this.numCpuQuantum.TabIndex = 11;
            this.numCpuQuantum.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // lblCpuQuantum
            // 
            this.lblCpuQuantum.AutoSize = true;
            this.lblCpuQuantum.Location = new System.Drawing.Point(350, 107);
            this.lblCpuQuantum.Name = "lblCpuQuantum";
            this.lblCpuQuantum.Size = new System.Drawing.Size(94, 15);
            this.lblCpuQuantum.TabIndex = 10;
            this.lblCpuQuantum.Text = "Time Quantum:";
            // 
            // cmbCpuAlg
            // 
            this.cmbCpuAlg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCpuAlg.FormattingEnabled = true;
            this.cmbCpuAlg.Items.AddRange(new object[] {
            "FCFS",
            "SJF (Non-Preemptive)",
            "SJF (Preemptive)",
            "Priority (Non-Preemptive)",
            "Priority (Preemptive)",
            "Round Robin"});
            this.cmbCpuAlg.Location = new System.Drawing.Point(100, 104);
            this.cmbCpuAlg.Name = "cmbCpuAlg";
            this.cmbCpuAlg.Size = new System.Drawing.Size(200, 23);
            this.cmbCpuAlg.TabIndex = 9;
            this.cmbCpuAlg.SelectedIndexChanged += new System.EventHandler(this.cmbCpuAlg_SelectedIndexChanged);
            // 
            // lblCpuAlg
            // 
            this.lblCpuAlg.AutoSize = true;
            this.lblCpuAlg.Location = new System.Drawing.Point(20, 107);
            this.lblCpuAlg.Name = "lblCpuAlg";
            this.lblCpuAlg.Size = new System.Drawing.Size(64, 15);
            this.lblCpuAlg.TabIndex = 8;
            this.lblCpuAlg.Text = "Algorithm:";
            // 
            // numCpuPriority
            // 
            this.numCpuPriority.Location = new System.Drawing.Point(630, 40);
            this.numCpuPriority.Name = "numCpuPriority";
            this.numCpuPriority.Size = new System.Drawing.Size(80, 23);
            this.numCpuPriority.TabIndex = 7;
            // 
            // lblCpuPriority
            // 
            this.lblCpuPriority.AutoSize = true;
            this.lblCpuPriority.Location = new System.Drawing.Point(570, 42);
            this.lblCpuPriority.Name = "lblCpuPriority";
            this.lblCpuPriority.Size = new System.Drawing.Size(48, 15);
            this.lblCpuPriority.TabIndex = 6;
            this.lblCpuPriority.Text = "Priority:";
            // 
            // numCpuBurst
            // 
            this.numCpuBurst.Location = new System.Drawing.Point(450, 40);
            this.numCpuBurst.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numCpuBurst.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCpuBurst.Name = "numCpuBurst";
            this.numCpuBurst.Size = new System.Drawing.Size(80, 23);
            this.numCpuBurst.TabIndex = 5;
            this.numCpuBurst.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblCpuBurst
            // 
            this.lblCpuBurst.AutoSize = true;
            this.lblCpuBurst.Location = new System.Drawing.Point(370, 42);
            this.lblCpuBurst.Name = "lblCpuBurst";
            this.lblCpuBurst.Size = new System.Drawing.Size(66, 15);
            this.lblCpuBurst.TabIndex = 4;
            this.lblCpuBurst.Text = "Burst Time:";
            // 
            // numCpuArrival
            // 
            this.numCpuArrival.Location = new System.Drawing.Point(270, 40);
            this.numCpuArrival.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numCpuArrival.Name = "numCpuArrival";
            this.numCpuArrival.Size = new System.Drawing.Size(80, 23);
            this.numCpuArrival.TabIndex = 3;
            // 
            // lblCpuArrival
            // 
            this.lblCpuArrival.AutoSize = true;
            this.lblCpuArrival.Location = new System.Drawing.Point(190, 42);
            this.lblCpuArrival.Name = "lblCpuArrival";
            this.lblCpuArrival.Size = new System.Drawing.Size(74, 15);
            this.lblCpuArrival.TabIndex = 2;
            this.lblCpuArrival.Text = "Arrival Time:";
            // 
            // txtCpuPid
            // 
            this.txtCpuPid.Location = new System.Drawing.Point(80, 40);
            this.txtCpuPid.Name = "txtCpuPid";
            this.txtCpuPid.Size = new System.Drawing.Size(80, 23);
            this.txtCpuPid.TabIndex = 1;
            this.txtCpuPid.Text = "P1";
            // 
            // lblCpuPid
            // 
            this.lblCpuPid.AutoSize = true;
            this.lblCpuPid.Location = new System.Drawing.Point(20, 43);
            this.lblCpuPid.Name = "lblCpuPid";
            this.lblCpuPid.Size = new System.Drawing.Size(51, 15);
            this.lblCpuPid.TabIndex = 0;
            this.lblCpuPid.Text = "Proc ID:";
            // 
            // tabDisk
            // 
            this.tabDisk.Controls.Add(this.grpDiskResults);
            this.tabDisk.Controls.Add(this.grpDiskInput);
            this.tabDisk.Location = new System.Drawing.Point(4, 24);
            this.tabDisk.Name = "tabDisk";
            this.tabDisk.Padding = new System.Windows.Forms.Padding(3);
            this.tabDisk.Size = new System.Drawing.Size(992, 672);
            this.tabDisk.TabIndex = 1;
            this.tabDisk.Text = "Disk Scheduling";
            this.tabDisk.UseVisualStyleBackColor = true;
            // 
            // grpDiskResults
            // 
            this.grpDiskResults.Controls.Add(this.lblDiskAvgSeek);
            this.grpDiskResults.Controls.Add(this.lblDiskTotalSeek);
            this.grpDiskResults.Controls.Add(this.dgvDiskSteps);
            this.grpDiskResults.Controls.Add(this.rtbDiskPath);
            this.grpDiskResults.Controls.Add(this.panelDiskGantt);
            this.grpDiskResults.Location = new System.Drawing.Point(8, 160);
            this.grpDiskResults.Name = "grpDiskResults";
            this.grpDiskResults.Size = new System.Drawing.Size(976, 504);
            this.grpDiskResults.TabIndex = 2;
            this.grpDiskResults.TabStop = false;
            this.grpDiskResults.Text = "Results";
            // 
            // lblDiskAvgSeek
            // 
            this.lblDiskAvgSeek.AutoSize = true;
            this.lblDiskAvgSeek.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDiskAvgSeek.Location = new System.Drawing.Point(300, 470);
            this.lblDiskAvgSeek.Name = "lblDiskAvgSeek";
            this.lblDiskAvgSeek.Size = new System.Drawing.Size(112, 15);
            this.lblDiskAvgSeek.TabIndex = 4;
            this.lblDiskAvgSeek.Text = "Average Seek Time:";
            // 
            // lblDiskTotalSeek
            // 
            this.lblDiskTotalSeek.AutoSize = true;
            this.lblDiskTotalSeek.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDiskTotalSeek.Location = new System.Drawing.Point(10, 470);
            this.lblDiskTotalSeek.Name = "lblDiskTotalSeek";
            this.lblDiskTotalSeek.Size = new System.Drawing.Size(95, 15);
            this.lblDiskTotalSeek.TabIndex = 3;
            this.lblDiskTotalSeek.Text = "Total Seek Time:";
            // 
            // dgvDiskSteps
            // 
            this.dgvDiskSteps.AllowUserToAddRows = false;
            this.dgvDiskSteps.AllowUserToDeleteRows = false;
            this.dgvDiskSteps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiskSteps.Location = new System.Drawing.Point(6, 250);
            this.dgvDiskSteps.Name = "dgvDiskSteps";
            this.dgvDiskSteps.ReadOnly = true;
            this.dgvDiskSteps.RowTemplate.Height = 25;
            this.dgvDiskSteps.Size = new System.Drawing.Size(964, 200);
            this.dgvDiskSteps.TabIndex = 2;
            // 
            // rtbDiskPath
            // 
            this.rtbDiskPath.Location = new System.Drawing.Point(6, 180);
            this.rtbDiskPath.Name = "rtbDiskPath";
            this.rtbDiskPath.ReadOnly = true;
            this.rtbDiskPath.Size = new System.Drawing.Size(964, 60);
            this.rtbDiskPath.TabIndex = 1;
            this.rtbDiskPath.Text = "";
            // 
            // panelDiskGantt
            // 
            this.panelDiskGantt.AutoScroll = true;
            this.panelDiskGantt.BackColor = System.Drawing.Color.White;
            this.panelDiskGantt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDiskGantt.Location = new System.Drawing.Point(6, 22);
            this.panelDiskGantt.Name = "panelDiskGantt";
            this.panelDiskGantt.Size = new System.Drawing.Size(964, 150);
            this.panelDiskGantt.TabIndex = 0;
            this.panelDiskGantt.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDiskGantt_Paint);
            // 
            // grpDiskInput
            // 
            this.grpDiskInput.Controls.Add(this.btnDiskClear);
            this.grpDiskInput.Controls.Add(this.btnDiskCalculate);
            this.grpDiskInput.Controls.Add(this.btnDiskRemove);
            this.grpDiskInput.Controls.Add(this.btnDiskAdd);
            this.grpDiskInput.Controls.Add(this.lstDiskRequests);
            this.grpDiskInput.Controls.Add(this.numDiskRequest);
            this.grpDiskInput.Controls.Add(this.lblDiskRequest);
            this.grpDiskInput.Controls.Add(this.grpDiskDirection);
            this.grpDiskInput.Controls.Add(this.cmbDiskAlg);
            this.grpDiskInput.Controls.Add(this.lblDiskAlg);
            this.grpDiskInput.Controls.Add(this.numDiskHead);
            this.grpDiskInput.Controls.Add(this.lblDiskHead);
            this.grpDiskInput.Location = new System.Drawing.Point(8, 6);
            this.grpDiskInput.Name = "grpDiskInput";
            this.grpDiskInput.Size = new System.Drawing.Size(976, 148);
            this.grpDiskInput.TabIndex = 1;
            this.grpDiskInput.TabStop = false;
            this.grpDiskInput.Text = "Input";
            // 
            // btnDiskClear
            // 
            this.btnDiskClear.Location = new System.Drawing.Point(870, 100);
            this.btnDiskClear.Name = "btnDiskClear";
            this.btnDiskClear.Size = new System.Drawing.Size(100, 30);
            this.btnDiskClear.TabIndex = 11;
            this.btnDiskClear.Text = "Clear All";
            this.btnDiskClear.UseVisualStyleBackColor = true;
            this.btnDiskClear.Click += new System.EventHandler(this.btnDiskClear_Click);
            // 
            // btnDiskCalculate
            // 
            this.btnDiskCalculate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDiskCalculate.Location = new System.Drawing.Point(750, 100);
            this.btnDiskCalculate.Name = "btnDiskCalculate";
            this.btnDiskCalculate.Size = new System.Drawing.Size(100, 30);
            this.btnDiskCalculate.TabIndex = 10;
            this.btnDiskCalculate.Text = "Calculate";
            this.btnDiskCalculate.UseVisualStyleBackColor = true;
            this.btnDiskCalculate.Click += new System.EventHandler(this.btnDiskCalculate_Click);
            // 
            // btnDiskRemove
            // 
            this.btnDiskRemove.Location = new System.Drawing.Point(450, 70);
            this.btnDiskRemove.Name = "btnDiskRemove";
            this.btnDiskRemove.Size = new System.Drawing.Size(80, 25);
            this.btnDiskRemove.TabIndex = 9;
            this.btnDiskRemove.Text = "Remove";
            this.btnDiskRemove.UseVisualStyleBackColor = true;
            this.btnDiskRemove.Click += new System.EventHandler(this.btnDiskRemove_Click);
            // 
            // btnDiskAdd
            // 
            this.btnDiskAdd.Location = new System.Drawing.Point(450, 40);
            this.btnDiskAdd.Name = "btnDiskAdd";
            this.btnDiskAdd.Size = new System.Drawing.Size(80, 25);
            this.btnDiskAdd.TabIndex = 8;
            this.btnDiskAdd.Text = "Add";
            this.btnDiskAdd.UseVisualStyleBackColor = true;
            this.btnDiskAdd.Click += new System.EventHandler(this.btnDiskAdd_Click);
            // 
            // lstDiskRequests
            // 
            this.lstDiskRequests.FormattingEnabled = true;
            this.lstDiskRequests.ItemHeight = 15;
            this.lstDiskRequests.Location = new System.Drawing.Point(550, 22);
            this.lstDiskRequests.Name = "lstDiskRequests";
            this.lstDiskRequests.Size = new System.Drawing.Size(120, 109);
            this.lstDiskRequests.TabIndex = 7;
            // 
            // numDiskRequest
            // 
            this.numDiskRequest.Location = new System.Drawing.Point(350, 42);
            this.numDiskRequest.Maximum = new decimal(new int[] {
            199,
            0,
            0,
            0});
            this.numDiskRequest.Name = "numDiskRequest";
            this.numDiskRequest.Size = new System.Drawing.Size(80, 23);
            this.numDiskRequest.TabIndex = 6;
            // 
            // lblDiskRequest
            // 
            this.lblDiskRequest.AutoSize = true;
            this.lblDiskRequest.Location = new System.Drawing.Point(250, 44);
            this.lblDiskRequest.Name = "lblDiskRequest";
            this.lblDiskRequest.Size = new System.Drawing.Size(94, 15);
            this.lblDiskRequest.TabIndex = 5;
            this.lblDiskRequest.Text = "Request (0-199):";
            // 
            // grpDiskDirection
            // 
            this.grpDiskDirection.Controls.Add(this.radDiskRight);
            this.grpDiskDirection.Controls.Add(this.radDiskLeft);
            this.grpDiskDirection.Location = new System.Drawing.Point(20, 80);
            this.grpDiskDirection.Name = "grpDiskDirection";
            this.grpDiskDirection.Size = new System.Drawing.Size(200, 50);
            this.grpDiskDirection.TabIndex = 4;
            this.grpDiskDirection.TabStop = false;
            this.grpDiskDirection.Text = "Direction";
            // 
            // radDiskRight
            // 
            this.radDiskRight.AutoSize = true;
            this.radDiskRight.Checked = true;
            this.radDiskRight.Location = new System.Drawing.Point(100, 22);
            this.radDiskRight.Name = "radDiskRight";
            this.radDiskRight.Size = new System.Drawing.Size(53, 19);
            this.radDiskRight.TabIndex = 1;
            this.radDiskRight.TabStop = true;
            this.radDiskRight.Text = "Right";
            this.radDiskRight.UseVisualStyleBackColor = true;
            // 
            // radDiskLeft
            // 
            this.radDiskLeft.AutoSize = true;
            this.radDiskLeft.Location = new System.Drawing.Point(20, 22);
            this.radDiskLeft.Name = "radDiskLeft";
            this.radDiskLeft.Size = new System.Drawing.Size(45, 19);
            this.radDiskLeft.TabIndex = 0;
            this.radDiskLeft.Text = "Left";
            this.radDiskLeft.UseVisualStyleBackColor = true;
            // 
            // cmbDiskAlg
            // 
            this.cmbDiskAlg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiskAlg.FormattingEnabled = true;
            this.cmbDiskAlg.Items.AddRange(new object[] {
            "FCFS",
            "SSTF",
            "SCAN",
            "C-SCAN",
            "LOOK",
            "C-LOOK"});
            this.cmbDiskAlg.Location = new System.Drawing.Point(350, 104);
            this.cmbDiskAlg.Name = "cmbDiskAlg";
            this.cmbDiskAlg.Size = new System.Drawing.Size(150, 23);
            this.cmbDiskAlg.TabIndex = 3;
            this.cmbDiskAlg.SelectedIndexChanged += new System.EventHandler(this.cmbDiskAlg_SelectedIndexChanged);
            // 
            // lblDiskAlg
            // 
            this.lblDiskAlg.AutoSize = true;
            this.lblDiskAlg.Location = new System.Drawing.Point(250, 107);
            this.lblDiskAlg.Name = "lblDiskAlg";
            this.lblDiskAlg.Size = new System.Drawing.Size(64, 15);
            this.lblDiskAlg.TabIndex = 2;
            this.lblDiskAlg.Text = "Algorithm:";
            // 
            // numDiskHead
            // 
            this.numDiskHead.Location = new System.Drawing.Point(120, 42);
            this.numDiskHead.Maximum = new decimal(new int[] {
            199,
            0,
            0,
            0});
            this.numDiskHead.Name = "numDiskHead";
            this.numDiskHead.Size = new System.Drawing.Size(80, 23);
            this.numDiskHead.TabIndex = 1;
            this.numDiskHead.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblDiskHead
            // 
            this.lblDiskHead.AutoSize = true;
            this.lblDiskHead.Location = new System.Drawing.Point(20, 44);
            this.lblDiskHead.Name = "lblDiskHead";
            this.lblDiskHead.Size = new System.Drawing.Size(85, 15);
            this.lblDiskHead.TabIndex = 0;
            this.lblDiskHead.Text = "Head Position:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.tabControl1);
            this.Name = "MainForm";
            this.Text = "Scheduling Simulator";
            this.tabControl1.ResumeLayout(false);
            this.tabCpu.ResumeLayout(false);
            this.grpCpuResults.ResumeLayout(false);
            this.grpCpuResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCpuResults)).EndInit();
            this.grpCpuInput.ResumeLayout(false);
            this.grpCpuInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuQuantum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuPriority)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuBurst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuArrival)).EndInit();
            this.tabDisk.ResumeLayout(false);
            this.grpDiskResults.ResumeLayout(false);
            this.grpDiskResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiskSteps)).EndInit();
            this.grpDiskInput.ResumeLayout(false);
            this.grpDiskInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskRequest)).EndInit();
            this.grpDiskDirection.ResumeLayout(false);
            this.grpDiskDirection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskHead)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabCpu;
        private System.Windows.Forms.TabPage tabDisk;
        private System.Windows.Forms.GroupBox grpCpuInput;
        private System.Windows.Forms.Label lblCpuPid;
        private System.Windows.Forms.TextBox txtCpuPid;
        private System.Windows.Forms.Label lblCpuArrival;
        private System.Windows.Forms.NumericUpDown numCpuArrival;
        private System.Windows.Forms.Label lblCpuBurst;
        private System.Windows.Forms.NumericUpDown numCpuBurst;
        private System.Windows.Forms.Label lblCpuPriority;
        private System.Windows.Forms.NumericUpDown numCpuPriority;
        private System.Windows.Forms.Label lblCpuAlg;
        private System.Windows.Forms.ComboBox cmbCpuAlg;
        private System.Windows.Forms.Label lblCpuQuantum;
        private System.Windows.Forms.NumericUpDown numCpuQuantum;
        private System.Windows.Forms.Button btnCpuAdd;
        private System.Windows.Forms.Button btnCpuCalculate;
        private System.Windows.Forms.Button btnCpuClear;
        private System.Windows.Forms.GroupBox grpCpuResults;
        private System.Windows.Forms.Panel panelCpuGantt;
        private System.Windows.Forms.DataGridView dgvCpuResults;
        private System.Windows.Forms.Label lblCpuAvgTurn;
        private System.Windows.Forms.Label lblCpuAvgWait;
        private System.Windows.Forms.GroupBox grpDiskInput;
        private System.Windows.Forms.Label lblDiskHead;
        private System.Windows.Forms.NumericUpDown numDiskHead;
        private System.Windows.Forms.Label lblDiskAlg;
        private System.Windows.Forms.ComboBox cmbDiskAlg;
        private System.Windows.Forms.GroupBox grpDiskDirection;
        private System.Windows.Forms.RadioButton radDiskRight;
        private System.Windows.Forms.RadioButton radDiskLeft;
        private System.Windows.Forms.Label lblDiskRequest;
        private System.Windows.Forms.NumericUpDown numDiskRequest;
        private System.Windows.Forms.ListBox lstDiskRequests;
        private System.Windows.Forms.Button btnDiskAdd;
        private System.Windows.Forms.Button btnDiskRemove;
        private System.Windows.Forms.Button btnDiskCalculate;
        private System.Windows.Forms.Button btnDiskClear;
        private System.Windows.Forms.GroupBox grpDiskResults;
        private System.Windows.Forms.Panel panelDiskGantt;
        private System.Windows.Forms.RichTextBox rtbDiskPath;
        private System.Windows.Forms.DataGridView dgvDiskSteps;
        private System.Windows.Forms.Label lblDiskTotalSeek;
        private System.Windows.Forms.Label lblDiskAvgSeek;
    }
}
