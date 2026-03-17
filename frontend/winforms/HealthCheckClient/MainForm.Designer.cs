namespace HealthCheckClient
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView gridCheckups;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtReservationNo;
        private System.Windows.Forms.TextBox txtPatient;
        private System.Windows.Forms.TextBox txtBirthDate;
        private System.Windows.Forms.TextBox txtPhoneNo;
        private System.Windows.Forms.TextBox txtExamType;
        private System.Windows.Forms.TextBox txtDoctor;
        private System.Windows.Forms.TextBox txtCurrentStatus;
        private System.Windows.Forms.TextBox txtMemo;
        private System.Windows.Forms.ListBox lstExamItems;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.ComboBox cboChangeStatus;
        private System.Windows.Forms.Button btnUpdateStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSearch = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gridCheckups = new System.Windows.Forms.DataGridView();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.cboChangeStatus = new System.Windows.Forms.ComboBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lstExamItems = new System.Windows.Forms.ListBox();
            this.txtMemo = new System.Windows.Forms.TextBox();
            this.txtCurrentStatus = new System.Windows.Forms.TextBox();
            this.txtDoctor = new System.Windows.Forms.TextBox();
            this.txtExamType = new System.Windows.Forms.TextBox();
            this.txtPhoneNo = new System.Windows.Forms.TextBox();
            this.txtBirthDate = new System.Windows.Forms.TextBox();
            this.txtPatient = new System.Windows.Forms.TextBox();
            this.txtReservationNo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCheckups)).BeginInit();
            this.panelDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSearch
            // 
            this.panelSearch.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelSearch.Controls.Add(this.btnSearch);
            this.panelSearch.Controls.Add(this.cboStatus);
            this.panelSearch.Controls.Add(this.label2);
            this.panelSearch.Controls.Add(this.txtPatientName);
            this.panelSearch.Controls.Add(this.label1);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(0, 0);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(1264, 68);
            this.panelSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(427, 18);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(105, 30);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "접수대기 조회";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cboStatus
            // 
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(282, 22);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(121, 20);
            this.cboStatus.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(224, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "진행상태";
            // 
            // txtPatientName
            // 
            this.txtPatientName.Location = new System.Drawing.Point(82, 22);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(121, 21);
            this.txtPatientName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "수검자명";
            // 
            // gridCheckups
            // 
            this.gridCheckups.AllowUserToAddRows = false;
            this.gridCheckups.AllowUserToDeleteRows = false;
            this.gridCheckups.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridCheckups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridCheckups.Location = new System.Drawing.Point(12, 74);
            this.gridCheckups.MultiSelect = false;
            this.gridCheckups.Name = "gridCheckups";
            this.gridCheckups.ReadOnly = true;
            this.gridCheckups.RowTemplate.Height = 23;
            this.gridCheckups.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCheckups.Size = new System.Drawing.Size(712, 575);
            this.gridCheckups.TabIndex = 1;
            this.gridCheckups.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCheckups_CellClick);
            // 
            // panelDetail
            // 
            this.panelDetail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelDetail.BackColor = System.Drawing.Color.White;
            this.panelDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDetail.Controls.Add(this.btnUpdateStatus);
            this.panelDetail.Controls.Add(this.cboChangeStatus);
            this.panelDetail.Controls.Add(this.lblMessage);
            this.panelDetail.Controls.Add(this.lstExamItems);
            this.panelDetail.Controls.Add(this.txtMemo);
            this.panelDetail.Controls.Add(this.txtCurrentStatus);
            this.panelDetail.Controls.Add(this.txtDoctor);
            this.panelDetail.Controls.Add(this.txtExamType);
            this.panelDetail.Controls.Add(this.txtPhoneNo);
            this.panelDetail.Controls.Add(this.txtBirthDate);
            this.panelDetail.Controls.Add(this.txtPatient);
            this.panelDetail.Controls.Add(this.txtReservationNo);
            this.panelDetail.Controls.Add(this.label3);
            this.panelDetail.Location = new System.Drawing.Point(741, 74);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Size = new System.Drawing.Size(511, 575);
            this.panelDetail.TabIndex = 2;
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Location = new System.Drawing.Point(361, 515);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(125, 33);
            this.btnUpdateStatus.TabIndex = 12;
            this.btnUpdateStatus.Text = "상태 저장";
            this.btnUpdateStatus.UseVisualStyleBackColor = true;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // cboChangeStatus
            // 
            this.cboChangeStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChangeStatus.FormattingEnabled = true;
            this.cboChangeStatus.Location = new System.Drawing.Point(199, 522);
            this.cboChangeStatus.Name = "cboChangeStatus";
            this.cboChangeStatus.Size = new System.Drawing.Size(144, 20);
            this.cboChangeStatus.TabIndex = 11;
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(22, 531);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 12);
            this.lblMessage.TabIndex = 10;
            // 
            // lstExamItems
            // 
            this.lstExamItems.FormattingEnabled = true;
            this.lstExamItems.ItemHeight = 12;
            this.lstExamItems.Location = new System.Drawing.Point(24, 305);
            this.lstExamItems.Name = "lstExamItems";
            this.lstExamItems.Size = new System.Drawing.Size(462, 124);
            this.lstExamItems.TabIndex = 9;
            // 
            // txtMemo
            // 
            this.txtMemo.Location = new System.Drawing.Point(24, 442);
            this.txtMemo.Multiline = true;
            this.txtMemo.Name = "txtMemo";
            this.txtMemo.ReadOnly = true;
            this.txtMemo.Size = new System.Drawing.Size(462, 57);
            this.txtMemo.TabIndex = 8;
            // 
            // txtCurrentStatus
            // 
            this.txtCurrentStatus.Location = new System.Drawing.Point(24, 266);
            this.txtCurrentStatus.Name = "txtCurrentStatus";
            this.txtCurrentStatus.ReadOnly = true;
            this.txtCurrentStatus.Size = new System.Drawing.Size(462, 21);
            this.txtCurrentStatus.TabIndex = 7;
            // 
            // txtDoctor
            // 
            this.txtDoctor.Location = new System.Drawing.Point(24, 226);
            this.txtDoctor.Name = "txtDoctor";
            this.txtDoctor.ReadOnly = true;
            this.txtDoctor.Size = new System.Drawing.Size(462, 21);
            this.txtDoctor.TabIndex = 6;
            // 
            // txtExamType
            // 
            this.txtExamType.Location = new System.Drawing.Point(24, 186);
            this.txtExamType.Name = "txtExamType";
            this.txtExamType.ReadOnly = true;
            this.txtExamType.Size = new System.Drawing.Size(462, 21);
            this.txtExamType.TabIndex = 5;
            // 
            // txtPhoneNo
            // 
            this.txtPhoneNo.Location = new System.Drawing.Point(24, 146);
            this.txtPhoneNo.Name = "txtPhoneNo";
            this.txtPhoneNo.ReadOnly = true;
            this.txtPhoneNo.Size = new System.Drawing.Size(462, 21);
            this.txtPhoneNo.TabIndex = 4;
            // 
            // txtBirthDate
            // 
            this.txtBirthDate.Location = new System.Drawing.Point(24, 106);
            this.txtBirthDate.Name = "txtBirthDate";
            this.txtBirthDate.ReadOnly = true;
            this.txtBirthDate.Size = new System.Drawing.Size(462, 21);
            this.txtBirthDate.TabIndex = 3;
            // 
            // txtPatient
            // 
            this.txtPatient.Location = new System.Drawing.Point(24, 66);
            this.txtPatient.Name = "txtPatient";
            this.txtPatient.ReadOnly = true;
            this.txtPatient.Size = new System.Drawing.Size(462, 21);
            this.txtPatient.TabIndex = 2;
            // 
            // txtReservationNo
            // 
            this.txtReservationNo.Location = new System.Drawing.Point(24, 26);
            this.txtReservationNo.Name = "txtReservationNo";
            this.txtReservationNo.ReadOnly = true;
            this.txtReservationNo.Size = new System.Drawing.Size(462, 21);
            this.txtReservationNo.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(20, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "검진 접수 상세";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 661);
            this.Controls.Add(this.panelDetail);
            this.Controls.Add(this.gridCheckups);
            this.Controls.Add(this.panelSearch);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "하나의료재단 검진센터 접수 운영 데모";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCheckups)).EndInit();
            this.panelDetail.ResumeLayout(false);
            this.panelDetail.PerformLayout();
            this.ResumeLayout(false);

            BuildColumns();
        }

        private void BuildColumns()
        {
            this.gridCheckups.Columns.Clear();

            this.gridCheckups.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn()
            {
                Name = "colReservationNo",
                DataPropertyName = "ReservationNo",
                HeaderText = "예약번호",
                Width = 110,
                ReadOnly = true
            });

            this.gridCheckups.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn()
            {
                Name = "colPatientName",
                DataPropertyName = "PatientName",
                HeaderText = "수검자명",
                Width = 90,
                ReadOnly = true
            });

            this.gridCheckups.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn()
            {
                Name = "colBirthDate",
                DataPropertyName = "BirthDate",
                HeaderText = "생년월일",
                Width = 90,
                ReadOnly = true
            });

            this.gridCheckups.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn()
            {
                Name = "colPhoneNo",
                DataPropertyName = "PhoneNo",
                HeaderText = "연락처",
                Width = 110,
                ReadOnly = true
            });

            this.gridCheckups.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn()
            {
                Name = "colReservationDate",
                DataPropertyName = "ReservationDate",
                HeaderText = "예약일시",
                Width = 130,
                ReadOnly = true
            });

            this.gridCheckups.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn()
            {
                Name = "colExamType",
                DataPropertyName = "ExamType",
                HeaderText = "검진유형",
                Width = 90,
                ReadOnly = true
            });

            this.gridCheckups.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn()
            {
                Name = "colStatusName",
                DataPropertyName = "StatusName",
                HeaderText = "상태",
                Width = 80,
                ReadOnly = true
            });

            this.gridCheckups.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn()
            {
                Name = "colDoctorName",
                DataPropertyName = "DoctorName",
                HeaderText = "담당의",
                Width = 90,
                ReadOnly = true
            });
        }
    }
}