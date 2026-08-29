namespace RJCodeUI_M1.TestAndDemo
{
    partial class FormDailyAttendance
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblDate = new RJCodeUI_M1.RJControls.RJLabel();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDepartment = new RJCodeUI_M1.RJControls.RJLabel();
            this.cbDepartment = new RJCodeUI_M1.RJControls.RJComboBox();
            this.lblStatus = new RJCodeUI_M1.RJControls.RJLabel();
            this.cbStatus = new RJCodeUI_M1.RJControls.RJComboBox();
            this.lblSearch = new RJCodeUI_M1.RJControls.RJLabel();
            this.txtSearch = new RJCodeUI_M1.RJControls.RJTextBox();
            this.btnSearch = new RJCodeUI_M1.RJControls.RJButton();
            this.dgvDaily = new RJCodeUI_M1.RJControls.RJDataGridView();
            this.btnExport = new RJCodeUI_M1.RJControls.RJButton();
            this.btnRefresh = new RJCodeUI_M1.RJControls.RJButton();
            this.pnlClientArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaily)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlClientArea
            // 
            this.pnlClientArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlClientArea.Controls.Add(this.btnRefresh);
            this.pnlClientArea.Controls.Add(this.btnExport);
            this.pnlClientArea.Controls.Add(this.dgvDaily);
            this.pnlClientArea.Controls.Add(this.btnSearch);
            this.pnlClientArea.Controls.Add(this.txtSearch);
            this.pnlClientArea.Controls.Add(this.lblSearch);
            this.pnlClientArea.Controls.Add(this.cbStatus);
            this.pnlClientArea.Controls.Add(this.lblStatus);
            this.pnlClientArea.Controls.Add(this.cbDepartment);
            this.pnlClientArea.Controls.Add(this.lblDepartment);
            this.pnlClientArea.Controls.Add(this.dtpDate);
            this.pnlClientArea.Controls.Add(this.lblDate);
            this.pnlClientArea.Location = new System.Drawing.Point(1, 41);
            this.pnlClientArea.Size = new System.Drawing.Size(958, 518);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblDate.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(129)))), ((int)(((byte)(132)))));
            this.lblDate.LinkLabel = false;
            this.lblDate.Location = new System.Drawing.Point(25, 12);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(117, 14);
            this.lblDate.Style = RJCodeUI_M1.RJControls.LabelStyle.Normal;
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Fecha de Asistencia:";
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDate.Font = new System.Drawing.Font("Verdana", 9.5F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(28, 30);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(135, 23);
            this.dtpDate.TabIndex = 1;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblDepartment.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(129)))), ((int)(((byte)(132)))));
            this.lblDepartment.LinkLabel = false;
            this.lblDepartment.Location = new System.Drawing.Point(175, 12);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(95, 14);
            this.lblDepartment.Style = RJCodeUI_M1.RJControls.LabelStyle.Normal;
            this.lblDepartment.TabIndex = 3;
            this.lblDepartment.Text = "Departamento:";
            // 
            // cbDepartment
            // 
            this.cbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.cbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.cbDepartment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(129)))), ((int)(((byte)(132)))));
            this.cbDepartment.BorderSize = 1;
            this.cbDepartment.Customizable = false;
            this.cbDepartment.DataSource = null;
            this.cbDepartment.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.cbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cbDepartment.DropDownTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(129)))), ((int)(((byte)(132)))));
            this.cbDepartment.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(97)))), ((int)(((byte)(212)))));
            this.cbDepartment.Location = new System.Drawing.Point(178, 28);
            this.cbDepartment.Name = "cbDepartment";
            this.cbDepartment.Padding = new System.Windows.Forms.Padding(1);
            this.cbDepartment.SelectedIndex = -1;
            this.cbDepartment.Size = new System.Drawing.Size(195, 28);
            this.cbDepartment.Style = RJCodeUI_M1.RJControls.ControlStyle.Glass;
            this.cbDepartment.TabIndex = 4;
            this.cbDepartment.OnSelectedIndexChanged += new System.EventHandler(this.cbDepartment_OnSelectedIndexChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblStatus.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(129)))), ((int)(((byte)(132)))));
            this.lblStatus.LinkLabel = false;
            this.lblStatus.Location = new System.Drawing.Point(385, 12);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(53, 14);
            this.lblStatus.Style = RJCodeUI_M1.RJControls.LabelStyle.Normal;
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Estado:";
            // 
            // cbStatus
            // 
            this.cbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
            this.cbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
            this.cbStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(129)))), ((int)(((byte)(132)))));
            this.cbStatus.BorderSize = 1;
            this.cbStatus.Customizable = false;
            this.cbStatus.DataSource = null;
            this.cbStatus.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cbStatus.DropDownTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(129)))), ((int)(((byte)(132)))));
            this.cbStatus.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(97)))), ((int)(((byte)(212)))));
            this.cbStatus.Items.AddRange(new object[] {
            "Todos",
            "A Tiempo",
            "Retardo",
            "Incompleto",
            "Ausente"});
            this.cbStatus.Location = new System.Drawing.Point(388, 28);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Padding = new System.Windows.Forms.Padding(1);
            this.cbStatus.SelectedIndex = 0;
            this.cbStatus.Size = new System.Drawing.Size(140, 28);
            this.cbStatus.Style = RJCodeUI_M1.RJControls.ControlStyle.Glass;
            this.cbStatus.TabIndex = 6;
            this.cbStatus.OnSelectedIndexChanged += new System.EventHandler(this.cbStatus_OnSelectedIndexChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.lblSearch.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(129)))), ((int)(((byte)(132)))));
            this.lblSearch.LinkLabel = false;
            this.lblSearch.Location = new System.Drawing.Point(540, 12);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(53, 14);
            this.lblSearch.Style = RJCodeUI_M1.RJControls.LabelStyle.Normal;
            this.lblSearch.TabIndex = 7;
            this.lblSearch.Text = "Buscar:";
            // 
            // txtSearch
            // 
            this.txtSearch._Customizable = false;
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.txtSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(129)))), ((int)(((byte)(132)))));
            this.txtSearch.BorderRadius = 0;
            this.txtSearch.BorderSize = 1;
            this.txtSearch.Font = new System.Drawing.Font("Verdana", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(543, 28);
            this.txtSearch.MultiLine = false;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Padding = new System.Windows.Forms.Padding(6);
            this.txtSearch.PasswordChar = false;
            this.txtSearch.PlaceHolderColor = System.Drawing.Color.DarkGray;
            this.txtSearch.PlaceHolderText = "Empleado o PIN...";
            this.txtSearch.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSearch.Size = new System.Drawing.Size(329, 29);
            this.txtSearch.Style = RJCodeUI_M1.RJControls.TextBoxStyle.MatteBorder;
            this.txtSearch.TabIndex = 8;
            this.txtSearch.onTextChanged += new System.EventHandler(this.txtSearch_onTextChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(97)))), ((int)(((byte)(212)))));
            this.btnSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(97)))), ((int)(((byte)(212)))));
            this.btnSearch.BorderRadius = 0;
            this.btnSearch.BorderSize = 1;
            this.btnSearch.Design = RJCodeUI_M1.RJControls.ButtonDesign.IconButton;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.IconChar = FontAwesome.Sharp.IconChar.Search;
            this.btnSearch.IconColor = System.Drawing.Color.White;
            this.btnSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSearch.IconSize = 18;
            this.btnSearch.Location = new System.Drawing.Point(878, 28);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(48, 29);
            this.btnSearch.Style = RJCodeUI_M1.RJControls.ControlStyle.Solid;
            this.btnSearch.TabIndex = 9;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dgvDaily
            // 
            this.dgvDaily.AllowUserToAddRows = false;
            this.dgvDaily.AllowUserToDeleteRows = false;
            this.dgvDaily.AllowUserToResizeRows = false;
            this.dgvDaily.AlternatingRowsColor = System.Drawing.Color.Empty;
            this.dgvDaily.AlternatingRowsColorApply = false;
            this.dgvDaily.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDaily.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDaily.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.dgvDaily.BorderRadius = 13;
            this.dgvDaily.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDaily.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDaily.ColumnHeaderColor = System.Drawing.Color.MediumPurple;
            this.dgvDaily.ColumnHeaderFont = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDaily.ColumnHeaderHeight = 38;
            this.dgvDaily.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.MediumPurple;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDaily.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDaily.ColumnHeadersHeight = 38;
            this.dgvDaily.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDaily.ColumnHeaderTextColor = System.Drawing.Color.White;
            this.dgvDaily.ColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDaily.Customizable = false;
            this.dgvDaily.DgvBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.dgvDaily.EnableHeadersVisualStyles = false;
            this.dgvDaily.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvDaily.Location = new System.Drawing.Point(28, 68);
            this.dgvDaily.MultiSelect = false;
            this.dgvDaily.Name = "dgvDaily";
            this.dgvDaily.ReadOnly = true;
            this.dgvDaily.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dgvDaily.RowHeaderColor = System.Drawing.Color.WhiteSmoke;
            this.dgvDaily.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(199)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDaily.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDaily.RowHeadersVisible = false;
            this.dgvDaily.RowHeadersWidth = 30;
            this.dgvDaily.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvDaily.RowHeight = 36;
            this.dgvDaily.RowsColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(199)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Gray;
            this.dgvDaily.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDaily.RowsTextColor = System.Drawing.Color.Gray;
            this.dgvDaily.RowTemplate.Height = 36;
            this.dgvDaily.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(199)))), ((int)(((byte)(241)))));
            this.dgvDaily.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDaily.SelectionTextColor = System.Drawing.Color.Gray;
            this.dgvDaily.Size = new System.Drawing.Size(898, 380);
            this.dgvDaily.TabIndex = 10;
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(159)))), ((int)(((byte)(113)))));
            this.btnExport.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(159)))), ((int)(((byte)(113)))));
            this.btnExport.BorderRadius = 10;
            this.btnExport.BorderSize = 1;
            this.btnExport.Design = RJCodeUI_M1.RJControls.ButtonDesign.Custom;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.IconChar = FontAwesome.Sharp.IconChar.FileExport;
            this.btnExport.IconColor = System.Drawing.Color.White;
            this.btnExport.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnExport.IconSize = 20;
            this.btnExport.Location = new System.Drawing.Point(28, 456);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(185, 40);
            this.btnExport.Style = RJCodeUI_M1.RJControls.ControlStyle.Solid;
            this.btnExport.TabIndex = 12;
            this.btnExport.Text = "Exportar Reporte";
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(85)))), ((int)(((byte)(230)))));
            this.btnRefresh.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(85)))), ((int)(((byte)(230)))));
            this.btnRefresh.BorderRadius = 10;
            this.btnRefresh.BorderSize = 1;
            this.btnRefresh.Design = RJCodeUI_M1.RJControls.ButtonDesign.IconButton;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.IconChar = FontAwesome.Sharp.IconChar.SyncAlt;
            this.btnRefresh.IconColor = System.Drawing.Color.White;
            this.btnRefresh.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRefresh.IconSize = 20;
            this.btnRefresh.Location = new System.Drawing.Point(792, 456);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(134, 40);
            this.btnRefresh.Style = RJCodeUI_M1.RJControls.ControlStyle.Solid;
            this.btnRefresh.TabIndex = 13;
            this.btnRefresh.Text = "Refrescar";
            this.btnRefresh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // FormDailyAttendance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(97)))), ((int)(((byte)(212)))));
            this.BorderSize = 1;
            this.Caption = "Reporte de Asistencia Diaria";
            this.ClientSize = new System.Drawing.Size(960, 560);
            this.FormIcon = FontAwesome.Sharp.IconChar.CalendarCheck;
            this.Name = "FormDailyAttendance";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Text = "Reporte de Asistencia Diaria";
            this.Load += new System.EventHandler(this.FormDailyAttendance_Load);
            this.pnlClientArea.ResumeLayout(false);
            this.pnlClientArea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDaily)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private RJControls.RJLabel lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private RJControls.RJLabel lblDepartment;
        private RJControls.RJComboBox cbDepartment;
        private RJControls.RJLabel lblStatus;
        private RJControls.RJComboBox cbStatus;
        private RJControls.RJLabel lblSearch;
        private RJControls.RJTextBox txtSearch;
        private RJControls.RJButton btnSearch;
        private RJControls.RJDataGridView dgvDaily;
        private RJControls.RJButton btnExport;
        private RJControls.RJButton btnRefresh;
    }
}
