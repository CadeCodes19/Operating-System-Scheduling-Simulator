namespace SchedulingSimulator
{
    partial class CpuForm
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
            this.grpCpuResults = new System.Windows.Forms.GroupBox();
            this.lblCpuAvgWait = new System.Windows.Forms.Label();
            this.lblCpuAvgTurn = new System.Windows.Forms.Label();
            this.dgvCpuResults = new System.Windows.Forms.DataGridView();
            this.panelCpuGantt = new System.Windows.Forms.Panel();
            this.grpCpuInput = new System.Windows.Forms.GroupBox();
            this.btnCpuClear = new System.Windows.Forms.Button();
            this.btnCpuCalculate = new System.Windows.Forms.Button();
            this.btnCpuAdd = new System.Windows.Forms.Button();
            this.cmbCpuTimeUnit = new System.Windows.Forms.ComboBox();
            this.lblCpuTimeUnit = new System.Windows.Forms.Label();
            this.numCpuQuantum = new System.Windows.Forms.NumericUpDown();
            this.lblCpuQuantum = new System.Windows.Forms.Label();
            this.cmbCpuAlg = new System.Windows.Forms.ComboBox();
            this.lblCpuAlg = new System.Windows.Forms.Label();
            this.numCpuBurst = new System.Windows.Forms.NumericUpDown();
            this.lblCpuBurst = new System.Windows.Forms.Label();
            this.numCpuArrival = new System.Windows.Forms.NumericUpDown();
            this.lblCpuArrival = new System.Windows.Forms.Label();
            this.txtCpuPid = new System.Windows.Forms.TextBox();
            this.lblCpuPid = new System.Windows.Forms.Label();
            this.grpCpuResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCpuResults)).BeginInit();
            this.grpCpuInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuQuantum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuBurst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuArrival)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCpuResults
            // 
            this.grpCpuResults.Controls.Add(this.lblCpuAvgWait);
            this.grpCpuResults.Controls.Add(this.lblCpuAvgTurn);
            this.grpCpuResults.Controls.Add(this.dgvCpuResults);
            this.grpCpuResults.Controls.Add(this.panelCpuGantt);
            this.grpCpuResults.Location = new System.Drawing.Point(12, 160);
            this.grpCpuResults.Name = "grpCpuResults";
            this.grpCpuResults.Size = new System.Drawing.Size(960, 480);
            this.grpCpuResults.TabIndex = 1;
            this.grpCpuResults.TabStop = false;
            this.grpCpuResults.Text = "Results";
            // 
            // lblCpuAvgWait
            // 
            this.lblCpuAvgWait.AutoSize = true;
            this.lblCpuAvgWait.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCpuAvgWait.Location = new System.Drawing.Point(300, 450);
            this.lblCpuAvgWait.Name = "lblCpuAvgWait";
            this.lblCpuAvgWait.Size = new System.Drawing.Size(128, 15);
            this.lblCpuAvgWait.TabIndex = 3;
            this.lblCpuAvgWait.Text = "Average Waiting Time:";
            // 
            // lblCpuAvgTurn
            // 
            this.lblCpuAvgTurn.AutoSize = true;
            this.lblCpuAvgTurn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCpuAvgTurn.Location = new System.Drawing.Point(10, 450);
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
            this.dgvCpuResults.Size = new System.Drawing.Size(948, 290);
            this.dgvCpuResults.TabIndex = 1;
            // 
            // panelCpuGantt
            // 
            this.panelCpuGantt.AutoScroll = true;
            this.panelCpuGantt.BackColor = System.Drawing.Color.White;
            this.panelCpuGantt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCpuGantt.Location = new System.Drawing.Point(6, 22);
            this.panelCpuGantt.Name = "panelCpuGantt";
            this.panelCpuGantt.Size = new System.Drawing.Size(948, 120);
            this.panelCpuGantt.TabIndex = 0;
            this.panelCpuGantt.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCpuGantt_Paint);
            // 
            // grpCpuInput
            // 
            this.grpCpuInput.Controls.Add(this.btnCpuClear);
            this.grpCpuInput.Controls.Add(this.btnCpuCalculate);
            this.grpCpuInput.Controls.Add(this.btnCpuAdd);
            this.grpCpuInput.Controls.Add(this.cmbCpuTimeUnit);
            this.grpCpuInput.Controls.Add(this.lblCpuTimeUnit);
            this.grpCpuInput.Controls.Add(this.numCpuQuantum);
            this.grpCpuInput.Controls.Add(this.lblCpuQuantum);
            this.grpCpuInput.Controls.Add(this.cmbCpuAlg);
            this.grpCpuInput.Controls.Add(this.lblCpuAlg);
            this.grpCpuInput.Controls.Add(this.numCpuBurst);
            this.grpCpuInput.Controls.Add(this.lblCpuBurst);
            this.grpCpuInput.Controls.Add(this.numCpuArrival);
            this.grpCpuInput.Controls.Add(this.lblCpuArrival);
            this.grpCpuInput.Controls.Add(this.txtCpuPid);
            this.grpCpuInput.Controls.Add(this.lblCpuPid);
            this.grpCpuInput.Location = new System.Drawing.Point(12, 12);
            this.grpCpuInput.Name = "grpCpuInput";
            this.grpCpuInput.Size = new System.Drawing.Size(960, 140);
            this.grpCpuInput.TabIndex = 0;
            this.grpCpuInput.TabStop = false;
            this.grpCpuInput.Text = "Input";
            // 
            // btnCpuClear
            // 
            this.btnCpuClear.Location = new System.Drawing.Point(850, 90);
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
            this.btnCpuCalculate.Location = new System.Drawing.Point(730, 90);
            this.btnCpuCalculate.Name = "btnCpuCalculate";
            this.btnCpuCalculate.Size = new System.Drawing.Size(100, 30);
            this.btnCpuCalculate.TabIndex = 13;
            this.btnCpuCalculate.Text = "Calculate";
            this.btnCpuCalculate.UseVisualStyleBackColor = true;
            this.btnCpuCalculate.Click += new System.EventHandler(this.btnCpuCalculate_Click);
            // 
            // btnCpuAdd
            // 
            this.btnCpuAdd.Location = new System.Drawing.Point(610, 90);
            this.btnCpuAdd.Name = "btnCpuAdd";
            this.btnCpuAdd.Size = new System.Drawing.Size(100, 30);
            this.btnCpuAdd.TabIndex = 12;
            this.btnCpuAdd.Text = "Add Process";
            this.btnCpuAdd.UseVisualStyleBackColor = true;
            this.btnCpuAdd.Click += new System.EventHandler(this.btnCpuAdd_Click);
            // 
            // cmbCpuTimeUnit
            // 
            this.cmbCpuTimeUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCpuTimeUnit.FormattingEnabled = true;
            this.cmbCpuTimeUnit.Items.AddRange(new object[] {
            "Milliseconds",
            "Seconds",
            "Minutes",
            "Hours"});
            this.cmbCpuTimeUnit.Location = new System.Drawing.Point(620, 40);
            this.cmbCpuTimeUnit.Name = "cmbCpuTimeUnit";
            this.cmbCpuTimeUnit.Size = new System.Drawing.Size(100, 23);
            this.cmbCpuTimeUnit.TabIndex = 15;
            // 
            // lblCpuTimeUnit
            // 
            this.lblCpuTimeUnit.AutoSize = true;
            this.lblCpuTimeUnit.Location = new System.Drawing.Point(550, 43);
            this.lblCpuTimeUnit.Name = "lblCpuTimeUnit";
            this.lblCpuTimeUnit.Size = new System.Drawing.Size(61, 15);
            this.lblCpuTimeUnit.TabIndex = 16;
            this.lblCpuTimeUnit.Text = "Time Unit:";
            // 
            // numCpuQuantum
            // 
            this.numCpuQuantum.Location = new System.Drawing.Point(450, 95);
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
            this.lblCpuQuantum.Location = new System.Drawing.Point(350, 97);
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
            "SRTF",
            "Round Robin"});
            this.cmbCpuAlg.Location = new System.Drawing.Point(100, 94);
            this.cmbCpuAlg.Name = "cmbCpuAlg";
            this.cmbCpuAlg.Size = new System.Drawing.Size(200, 23);
            this.cmbCpuAlg.TabIndex = 9;
            this.cmbCpuAlg.SelectedIndexChanged += new System.EventHandler(this.cmbCpuAlg_SelectedIndexChanged);
            // 
            // lblCpuAlg
            // 
            this.lblCpuAlg.AutoSize = true;
            this.lblCpuAlg.Location = new System.Drawing.Point(20, 97);
            this.lblCpuAlg.Name = "lblCpuAlg";
            this.lblCpuAlg.Size = new System.Drawing.Size(64, 15);
            this.lblCpuAlg.TabIndex = 8;
            this.lblCpuAlg.Text = "Algorithm:";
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
            // CpuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.grpCpuResults);
            this.Controls.Add(this.grpCpuInput);
            this.Name = "CpuForm";
            this.Text = "CPU Scheduling";
            this.grpCpuResults.ResumeLayout(false);
            this.grpCpuResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCpuResults)).EndInit();
            this.grpCpuInput.ResumeLayout(false);
            this.grpCpuInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuQuantum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuBurst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCpuArrival)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCpuResults;
        private System.Windows.Forms.Label lblCpuAvgWait;
        private System.Windows.Forms.Label lblCpuAvgTurn;
        private System.Windows.Forms.DataGridView dgvCpuResults;
        private System.Windows.Forms.Panel panelCpuGantt;
        private System.Windows.Forms.GroupBox grpCpuInput;
        private System.Windows.Forms.Button btnCpuClear;
        private System.Windows.Forms.Button btnCpuCalculate;
        private System.Windows.Forms.Button btnCpuAdd;
        private System.Windows.Forms.NumericUpDown numCpuQuantum;
        private System.Windows.Forms.Label lblCpuQuantum;
        private System.Windows.Forms.ComboBox cmbCpuAlg;
        private System.Windows.Forms.Label lblCpuAlg;
        private System.Windows.Forms.NumericUpDown numCpuBurst;
        private System.Windows.Forms.Label lblCpuBurst;
        private System.Windows.Forms.NumericUpDown numCpuArrival;
        private System.Windows.Forms.Label lblCpuArrival;
        private System.Windows.Forms.TextBox txtCpuPid;
        private System.Windows.Forms.Label lblCpuPid;
        private System.Windows.Forms.ComboBox cmbCpuTimeUnit;
        private System.Windows.Forms.Label lblCpuTimeUnit;
    }
}
