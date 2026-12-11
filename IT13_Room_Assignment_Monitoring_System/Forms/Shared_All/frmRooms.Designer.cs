namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmRooms
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tlpSplit;
        private System.Windows.Forms.Panel cardInventory;
        private System.Windows.Forms.Panel pnlInvHeader;
        private System.Windows.Forms.Label lblInvTitle;
        private System.Windows.Forms.Button btnAddRoom;
        private System.Windows.Forms.Button btnAssignClass;
        private System.Windows.Forms.Button btnEditRoom;
        private System.Windows.Forms.Button btnDeleteRoom;
        private System.Windows.Forms.DateTimePicker dtpAvailabilityDate;
        private System.Windows.Forms.Label lblUtilization;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuilding;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomStatus;
        private System.Windows.Forms.Panel cardCalendar;
        private System.Windows.Forms.Panel pnlCalHeader;
        private System.Windows.Forms.Label lblCalTitle;
        private System.Windows.Forms.DataGridView dgvAvailability;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCalRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT4;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.colRoomNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuilding = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoomType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoomStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAvailability = new System.Windows.Forms.DataGridView();
            this.colCalRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpSplit = new System.Windows.Forms.TableLayoutPanel();
            this.cardInventory = new System.Windows.Forms.Panel();
            this.pnlInvHeader = new System.Windows.Forms.Panel();
            this.btnAddRoom = new System.Windows.Forms.Button();
            this.btnAssignClass = new System.Windows.Forms.Button();
            this.btnEditRoom = new System.Windows.Forms.Button();
            this.btnDeleteRoom = new System.Windows.Forms.Button();
            this.lblInvTitle = new System.Windows.Forms.Label();
            this.cardCalendar = new System.Windows.Forms.Panel();
            this.pnlCalHeader = new System.Windows.Forms.Panel();
            this.lblCalTitle = new System.Windows.Forms.Label();
            this.dtpAvailabilityDate = new System.Windows.Forms.DateTimePicker();
            this.lblUtilization = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailability)).BeginInit();
            this.tlpSplit.SuspendLayout();
            this.cardInventory.SuspendLayout();
            this.pnlInvHeader.SuspendLayout();
            this.cardCalendar.SuspendLayout();
            this.pnlCalHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvInventory
            // 
            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.AllowUserToDeleteRows = false;
            this.dgvInventory.AllowUserToResizeRows = false;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.dgvInventory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            this.dgvInventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventory.BackgroundColor = System.Drawing.Color.White;
            this.dgvInventory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvInventory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvInventory.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.dgvInventory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dgvInventory.ColumnHeadersHeight = 40;
            this.dgvInventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvInventory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRoomNum,
            this.colBuilding,
            this.colRoomType,
            this.colCap,
            this.colRoomStatus});
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle15.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvInventory.DefaultCellStyle = dataGridViewCellStyle15;
            this.dgvInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInventory.EnableHeadersVisualStyles = false;
            this.dgvInventory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(231)))), ((int)(((byte)(226)))));
            this.dgvInventory.Location = new System.Drawing.Point(21, 74);
            this.dgvInventory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvInventory.MultiSelect = false;
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.ReadOnly = true;
            this.dgvInventory.RowHeadersVisible = false;
            this.dgvInventory.RowHeadersWidth = 51;
            this.dgvInventory.RowTemplate.Height = 36;
            this.dgvInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventory.Size = new System.Drawing.Size(1325, 278);
            this.dgvInventory.TabIndex = 0;
            // 
            // colRoomNum
            // 
            this.colRoomNum.HeaderText = "Room Number";
            this.colRoomNum.MinimumWidth = 6;
            this.colRoomNum.Name = "colRoomNum";
            this.colRoomNum.ReadOnly = true;
            // 
            // colBuilding
            // 
            this.colBuilding.HeaderText = "Room Type";
            this.colBuilding.MinimumWidth = 6;
            this.colBuilding.Name = "colBuilding";
            this.colBuilding.ReadOnly = true;
            // 
            // colRoomType
            // 
            this.colRoomType.HeaderText = "Capacity";
            this.colRoomType.MinimumWidth = 6;
            this.colRoomType.Name = "colRoomType";
            this.colRoomType.ReadOnly = true;
            // 
            // colCap
            // 
            this.colCap.HeaderText = "Operational";
            this.colCap.MinimumWidth = 6;
            this.colCap.Name = "colCap";
            this.colCap.ReadOnly = true;
            // 
            // colRoomStatus
            // 
            this.colRoomStatus.HeaderText = "Day Utilization";
            this.colRoomStatus.MinimumWidth = 6;
            this.colRoomStatus.Name = "colRoomStatus";
            this.colRoomStatus.ReadOnly = true;
            // 
            // dgvAvailability
            // 
            this.dgvAvailability.AllowUserToAddRows = false;
            this.dgvAvailability.AllowUserToDeleteRows = false;
            this.dgvAvailability.AllowUserToResizeRows = false;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.dgvAvailability.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvAvailability.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAvailability.BackgroundColor = System.Drawing.Color.White;
            this.dgvAvailability.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAvailability.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAvailability.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.dgvAvailability.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.dgvAvailability.ColumnHeadersHeight = 40;
            this.dgvAvailability.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAvailability.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCalRoom,
            this.colT1,
            this.colT2,
            this.colT3,
            this.colT4});
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle18.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAvailability.DefaultCellStyle = dataGridViewCellStyle18;
            this.dgvAvailability.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAvailability.EnableHeadersVisualStyles = false;
            this.dgvAvailability.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(231)))), ((int)(((byte)(226)))));
            this.dgvAvailability.Location = new System.Drawing.Point(21, 67);
            this.dgvAvailability.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvAvailability.MultiSelect = false;
            this.dgvAvailability.Name = "dgvAvailability";
            this.dgvAvailability.ReadOnly = true;
            this.dgvAvailability.RowHeadersVisible = false;
            this.dgvAvailability.RowHeadersWidth = 51;
            this.dgvAvailability.RowTemplate.Height = 36;
            this.dgvAvailability.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAvailability.Size = new System.Drawing.Size(1317, 323);
            this.dgvAvailability.TabIndex = 0;
            this.dgvAvailability.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAvailability_CellFormatting);
            // 
            // colCalRoom
            // 
            this.colCalRoom.HeaderText = "Room";
            this.colCalRoom.MinimumWidth = 6;
            this.colCalRoom.Name = "colCalRoom";
            this.colCalRoom.ReadOnly = true;
            // 
            // colT1
            // 
            this.colT1.HeaderText = "08:00 - 10:00 AM";
            this.colT1.MinimumWidth = 6;
            this.colT1.Name = "colT1";
            this.colT1.ReadOnly = true;
            // 
            // colT2
            // 
            this.colT2.HeaderText = "10:00 - 12:00 PM";
            this.colT2.MinimumWidth = 6;
            this.colT2.Name = "colT2";
            this.colT2.ReadOnly = true;
            // 
            // colT3
            // 
            this.colT3.HeaderText = "01:00 - 03:00 PM";
            this.colT3.MinimumWidth = 6;
            this.colT3.Name = "colT3";
            this.colT3.ReadOnly = true;
            // 
            // colT4
            // 
            this.colT4.HeaderText = "03:00 - 05:00 PM";
            this.colT4.MinimumWidth = 6;
            this.colT4.Name = "colT4";
            this.colT4.ReadOnly = true;
            // 
            // tlpSplit
            // 
            this.tlpSplit.ColumnCount = 1;
            this.tlpSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSplit.Controls.Add(this.cardInventory, 0, 0);
            this.tlpSplit.Controls.Add(this.cardCalendar, 0, 1);
            this.tlpSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSplit.Location = new System.Drawing.Point(32, 30);
            this.tlpSplit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tlpSplit.Name = "tlpSplit";
            this.tlpSplit.RowCount = 2;
            this.tlpSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpSplit.Size = new System.Drawing.Size(1369, 806);
            this.tlpSplit.TabIndex = 0;
            // 
            // cardInventory
            // 
            this.cardInventory.BackColor = System.Drawing.Color.White;
            this.cardInventory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardInventory.Controls.Add(this.dgvInventory);
            this.cardInventory.Controls.Add(this.pnlInvHeader);
            this.cardInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardInventory.Location = new System.Drawing.Point(0, 0);
            this.cardInventory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.cardInventory.Name = "cardInventory";
            this.cardInventory.Padding = new System.Windows.Forms.Padding(21, 20, 21, 20);
            this.cardInventory.Size = new System.Drawing.Size(1369, 374);
            this.cardInventory.TabIndex = 0;
            // 
            // pnlInvHeader
            // 
            this.pnlInvHeader.Controls.Add(this.btnAddRoom);
            this.pnlInvHeader.Controls.Add(this.btnAssignClass);
            this.pnlInvHeader.Controls.Add(this.btnEditRoom);
            this.pnlInvHeader.Controls.Add(this.btnDeleteRoom);
            this.pnlInvHeader.Controls.Add(this.lblInvTitle);
            this.pnlInvHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInvHeader.Location = new System.Drawing.Point(21, 20);
            this.pnlInvHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlInvHeader.Name = "pnlInvHeader";
            this.pnlInvHeader.Size = new System.Drawing.Size(1325, 54);
            this.pnlInvHeader.TabIndex = 1;
            // 
            // btnAddRoom
            // 
            this.btnAddRoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.btnAddRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddRoom.FlatAppearance.BorderSize = 0;
            this.btnAddRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddRoom.ForeColor = System.Drawing.Color.White;
            this.btnAddRoom.Location = new System.Drawing.Point(788, 2);
            this.btnAddRoom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(160, 39);
            this.btnAddRoom.TabIndex = 0;
            this.btnAddRoom.Text = "+ Add Room";
            this.btnAddRoom.UseVisualStyleBackColor = false;
            this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);
            // 
            // btnAssignClass
            // 
            this.btnAssignClass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAssignClass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(233)))), ((int)(((byte)(231)))));
            this.btnAssignClass.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnAssignClass.Enabled = false;
            this.btnAssignClass.FlatAppearance.BorderSize = 0;
            this.btnAssignClass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignClass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAssignClass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.btnAssignClass.Location = new System.Drawing.Point(614, 2);
            this.btnAssignClass.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAssignClass.Name = "btnAssignClass";
            this.btnAssignClass.Size = new System.Drawing.Size(160, 39);
            this.btnAssignClass.TabIndex = 1;
            this.btnAssignClass.Text = "Assign Class";
            this.btnAssignClass.UseVisualStyleBackColor = false;
            this.btnAssignClass.Click += new System.EventHandler(this.btnAssignClass_Click);
            // 
            // btnEditRoom
            // 
            this.btnEditRoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(233)))), ((int)(((byte)(231)))));
            this.btnEditRoom.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnEditRoom.Enabled = false;
            this.btnEditRoom.FlatAppearance.BorderSize = 0;
            this.btnEditRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEditRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.btnEditRoom.Location = new System.Drawing.Point(958, 2);
            this.btnEditRoom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEditRoom.Name = "btnEditRoom";
            this.btnEditRoom.Size = new System.Drawing.Size(107, 39);
            this.btnEditRoom.TabIndex = 2;
            this.btnEditRoom.Text = "Edit";
            this.btnEditRoom.UseVisualStyleBackColor = false;
            // 
            // btnDeleteRoom
            // 
            this.btnDeleteRoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(233)))), ((int)(((byte)(231)))));
            this.btnDeleteRoom.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnDeleteRoom.Enabled = false;
            this.btnDeleteRoom.FlatAppearance.BorderSize = 0;
            this.btnDeleteRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.btnDeleteRoom.Location = new System.Drawing.Point(1073, 2);
            this.btnDeleteRoom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDeleteRoom.Name = "btnDeleteRoom";
            this.btnDeleteRoom.Size = new System.Drawing.Size(107, 39);
            this.btnDeleteRoom.TabIndex = 3;
            this.btnDeleteRoom.Text = "Delete";
            this.btnDeleteRoom.UseVisualStyleBackColor = false;
            // 
            // lblInvTitle
            // 
            this.lblInvTitle.AutoSize = true;
            this.lblInvTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblInvTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblInvTitle.Location = new System.Drawing.Point(0, 7);
            this.lblInvTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvTitle.Name = "lblInvTitle";
            this.lblInvTitle.Size = new System.Drawing.Size(165, 28);
            this.lblInvTitle.TabIndex = 4;
            this.lblInvTitle.Text = "Room Inventory";
            // 
            // cardCalendar
            // 
            this.cardCalendar.BackColor = System.Drawing.Color.White;
            this.cardCalendar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardCalendar.Controls.Add(this.dgvAvailability);
            this.cardCalendar.Controls.Add(this.pnlCalHeader);
            this.cardCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardCalendar.Location = new System.Drawing.Point(4, 390);
            this.cardCalendar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cardCalendar.Name = "cardCalendar";
            this.cardCalendar.Padding = new System.Windows.Forms.Padding(21, 20, 21, 20);
            this.cardCalendar.Size = new System.Drawing.Size(1361, 412);
            this.cardCalendar.TabIndex = 1;
            // 
            // pnlCalHeader
            // 
            this.pnlCalHeader.Controls.Add(this.lblCalTitle);
            this.pnlCalHeader.Controls.Add(this.dtpAvailabilityDate);
            this.pnlCalHeader.Controls.Add(this.lblUtilization);
            this.pnlCalHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCalHeader.Location = new System.Drawing.Point(21, 20);
            this.pnlCalHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCalHeader.Name = "pnlCalHeader";
            this.pnlCalHeader.Size = new System.Drawing.Size(1317, 47);
            this.pnlCalHeader.TabIndex = 1;
            // 
            // lblCalTitle
            // 
            this.lblCalTitle.AutoSize = true;
            this.lblCalTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblCalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblCalTitle.Location = new System.Drawing.Point(0, 5);
            this.lblCalTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCalTitle.Name = "lblCalTitle";
            this.lblCalTitle.Size = new System.Drawing.Size(441, 28);
            this.lblCalTitle.TabIndex = 0;
            this.lblCalTitle.Text = "Visual Room Availability Matrix (Wednesday)";
            // 
            // dtpAvailabilityDate
            // 
            this.dtpAvailabilityDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpAvailabilityDate.CustomFormat = "dddd, MMMM d, yyyy";
            this.dtpAvailabilityDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpAvailabilityDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAvailabilityDate.Location = new System.Drawing.Point(1006, 2);
            this.dtpAvailabilityDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpAvailabilityDate.Name = "dtpAvailabilityDate";
            this.dtpAvailabilityDate.Size = new System.Drawing.Size(279, 27);
            this.dtpAvailabilityDate.TabIndex = 1;
            // 
            // lblUtilization
            // 
            this.lblUtilization.AutoSize = true;
            this.lblUtilization.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUtilization.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.lblUtilization.Location = new System.Drawing.Point(480, 14);
            this.lblUtilization.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUtilization.Name = "lblUtilization";
            this.lblUtilization.Size = new System.Drawing.Size(178, 20);
            this.lblUtilization.TabIndex = 2;
            this.lblUtilization.Text = "Booked slots: 0 / 0 (0%)";
            // 
            // frmRooms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.tlpSplit);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmRooms";
            this.Padding = new System.Windows.Forms.Padding(32, 30, 32, 30);
            this.Size = new System.Drawing.Size(1433, 866);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailability)).EndInit();
            this.tlpSplit.ResumeLayout(false);
            this.cardInventory.ResumeLayout(false);
            this.pnlInvHeader.ResumeLayout(false);
            this.pnlInvHeader.PerformLayout();
            this.cardCalendar.ResumeLayout(false);
            this.pnlCalHeader.ResumeLayout(false);
            this.pnlCalHeader.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
