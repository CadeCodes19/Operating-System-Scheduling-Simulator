namespace SchedulingSimulator
{
    partial class DiskForm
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
            this.grpDiskResults = new System.Windows.Forms.GroupBox();
            this.lblDiskAvgSeek = new System.Windows.Forms.Label();
            this.lblDiskTotalSeek = new System.Windows.Forms.Label();
            this.dgvDiskSteps = new System.Windows.Forms.DataGridView();
            this.rtbDiskPath = new System.Windows.Forms.RichTextBox();
            this.panelDiskGantt = new System.Windows.Forms.Panel();
            this.grpDiskInput = new System.Windows.Forms.GroupBox();
            this.numDiskSize = new System.Windows.Forms.NumericUpDown();
            this.lblDiskSize = new System.Windows.Forms.Label();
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
            this.grpDiskResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiskSteps)).BeginInit();
            this.grpDiskInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskRequest)).BeginInit();
            this.grpDiskDirection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskHead)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDiskResults
            // 
            this.grpDiskResults.Controls.Add(this.lblDiskAvgSeek);
            this.grpDiskResults.Controls.Add(this.lblDiskTotalSeek);
            this.grpDiskResults.Controls.Add(this.dgvDiskSteps);
            this.grpDiskResults.Controls.Add(this.rtbDiskPath);
            this.grpDiskResults.Controls.Add(this.panelDiskGantt);
            this.grpDiskResults.Location = new System.Drawing.Point(12, 160);
            this.grpDiskResults.Name = "grpDiskResults";
            this.grpDiskResults.Size = new System.Drawing.Size(960, 480);
            this.grpDiskResults.TabIndex = 2;
            this.grpDiskResults.TabStop = false;
            this.grpDiskResults.Text = "Results";
            // 
            // lblDiskAvgSeek
            // 
            this.lblDiskAvgSeek.AutoSize = true;
            this.lblDiskAvgSeek.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDiskAvgSeek.Location = new System.Drawing.Point(300, 450);
            this.lblDiskAvgSeek.Name = "lblDiskAvgSeek";
            this.lblDiskAvgSeek.Size = new System.Drawing.Size(112, 15);
            this.lblDiskAvgSeek.TabIndex = 4;
            this.lblDiskAvgSeek.Text = "Average Seek Time:";
            // 
            // lblDiskTotalSeek
            // 
            this.lblDiskTotalSeek.AutoSize = true;
            this.lblDiskTotalSeek.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDiskTotalSeek.Location = new System.Drawing.Point(10, 450);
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
            this.dgvDiskSteps.Location = new System.Drawing.Point(6, 230);
            this.dgvDiskSteps.Name = "dgvDiskSteps";
            this.dgvDiskSteps.ReadOnly = true;
            this.dgvDiskSteps.RowTemplate.Height = 25;
            this.dgvDiskSteps.Size = new System.Drawing.Size(948, 200);
            this.dgvDiskSteps.TabIndex = 2;
            // 
            // rtbDiskPath
            // 
            this.rtbDiskPath.Location = new System.Drawing.Point(6, 160);
            this.rtbDiskPath.Name = "rtbDiskPath";
            this.rtbDiskPath.ReadOnly = true;
            this.rtbDiskPath.Size = new System.Drawing.Size(948, 60);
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
            this.panelDiskGantt.Size = new System.Drawing.Size(948, 130);
            this.panelDiskGantt.TabIndex = 0;
            this.panelDiskGantt.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDiskGantt_Paint);
            // 
            // grpDiskInput
            // 
            this.grpDiskInput.Controls.Add(this.numDiskSize);
            this.grpDiskInput.Controls.Add(this.lblDiskSize);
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
            this.grpDiskInput.Location = new System.Drawing.Point(12, 12);
            this.grpDiskInput.Name = "grpDiskInput";
            this.grpDiskInput.Size = new System.Drawing.Size(960, 140);
            this.grpDiskInput.TabIndex = 1;
            this.grpDiskInput.TabStop = false;
            this.grpDiskInput.Text = "Input";
            // 
            // btnDiskClear
            // 
            this.btnDiskClear.Location = new System.Drawing.Point(850, 90);
            this.btnDiskClear.Name = "btnDiskClear";
            this.btnDiskClear.Size = new System.Drawing.Size(100, 30);
            this.btnDiskClear.TabIndex = 11;
            this.btnDiskClear.Text = "Clear All";
            this.btnDiskClear.UseVisualStyleBackColor = true;
            this.btnDiskClear.UseVisualStyleBackColor = true;
            this.btnDiskClear.Click += new System.EventHandler(this.btnDiskClear_Click);
            // 
            // numDiskSize
            // 
            this.numDiskSize.Location = new System.Drawing.Point(730, 40);
            this.numDiskSize.Maximum = new decimal(new int[] {
            -1,
            2147483647,
            0,
            0});
            this.numDiskSize.Name = "numDiskSize";
            this.numDiskSize.Size = new System.Drawing.Size(100, 23);
            this.numDiskSize.TabIndex = 12;
            this.numDiskSize.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // lblDiskSize
            // 
            this.lblDiskSize.AutoSize = true;
            this.lblDiskSize.Location = new System.Drawing.Point(730, 20);
            this.lblDiskSize.Name = "lblDiskSize";
            this.lblDiskSize.Size = new System.Drawing.Size(55, 15);
            this.lblDiskSize.TabIndex = 13;
            this.lblDiskSize.Text = "Disk Size:";
            //  
            // btnDiskCalculate
            // 
            this.btnDiskCalculate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDiskCalculate.Location = new System.Drawing.Point(730, 90);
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
            -1,
            2147483647,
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
            this.lblDiskRequest.Text = "Request:";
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
            -1,
            2147483647,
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
            // DiskForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.grpDiskResults);
            this.Controls.Add(this.grpDiskInput);
            this.Name = "DiskForm";
            this.Text = "Disk Scheduling";
            this.grpDiskResults.ResumeLayout(false);
            this.grpDiskResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiskSteps)).EndInit();
            this.grpDiskInput.ResumeLayout(false);
            this.grpDiskInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskRequest)).EndInit();
            this.grpDiskDirection.ResumeLayout(false);
            this.grpDiskDirection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiskHead)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpDiskResults;
        private System.Windows.Forms.Label lblDiskAvgSeek;
        private System.Windows.Forms.Label lblDiskTotalSeek;
        private System.Windows.Forms.DataGridView dgvDiskSteps;
        private System.Windows.Forms.RichTextBox rtbDiskPath;
        private System.Windows.Forms.Panel panelDiskGantt;
        private System.Windows.Forms.GroupBox grpDiskInput;
        private System.Windows.Forms.Button btnDiskClear;
        private System.Windows.Forms.Button btnDiskCalculate;
        private System.Windows.Forms.Button btnDiskRemove;
        private System.Windows.Forms.Button btnDiskAdd;
        private System.Windows.Forms.ListBox lstDiskRequests;
        private System.Windows.Forms.NumericUpDown numDiskRequest;
        private System.Windows.Forms.Label lblDiskRequest;
        private System.Windows.Forms.GroupBox grpDiskDirection;
        private System.Windows.Forms.RadioButton radDiskRight;
        private System.Windows.Forms.RadioButton radDiskLeft;
        private System.Windows.Forms.ComboBox cmbDiskAlg;
        private System.Windows.Forms.Label lblDiskAlg;
        private System.Windows.Forms.NumericUpDown numDiskHead;
        private System.Windows.Forms.Label lblDiskHead;
        private System.Windows.Forms.NumericUpDown numDiskSize;
        private System.Windows.Forms.Label lblDiskSize;
    }
}
