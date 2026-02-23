namespace Movie_Store
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Movies = new System.Windows.Forms.TabPage();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.Movies_Details = new System.Windows.Forms.TabPage();
            this.dvgMovies = new System.Windows.Forms.DataGridView();
            this.Add_Movie = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.txtMType = new System.Windows.Forms.TextBox();
            this.txtPricePerDay = new System.Windows.Forms.TextBox();
            this.txtNoOfCopies = new System.Windows.Forms.TextBox();
            this.txtMName = new System.Windows.Forms.TextBox();
            this.lblMType = new System.Windows.Forms.Label();
            this.lblNoOfCopies = new System.Windows.Forms.Label();
            this.lablPricePerDay = new System.Windows.Forms.Label();
            this.lblMName = new System.Windows.Forms.Label();
            this.Delete_Movie = new System.Windows.Forms.TabPage();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblMId = new System.Windows.Forms.Label();
            this.txtMId = new System.Windows.Forms.TextBox();
            this.Edit_Movie = new System.Windows.Forms.TabPage();
            this.btnEditM = new System.Windows.Forms.Button();
            this.txtEMId = new System.Windows.Forms.TextBox();
            this.lblEMId = new System.Windows.Forms.Label();
            this.txtEMType = new System.Windows.Forms.TextBox();
            this.txtEMPricePerDay = new System.Windows.Forms.TextBox();
            this.txtEMNoOfCopies = new System.Windows.Forms.TextBox();
            this.txtEMName = new System.Windows.Forms.TextBox();
            this.lblEMType = new System.Windows.Forms.Label();
            this.lblEMNoOfCopies = new System.Windows.Forms.Label();
            this.lblEMPricePerDay = new System.Windows.Forms.Label();
            this.lblEMName = new System.Windows.Forms.Label();
            this.Rent_Movie = new System.Windows.Forms.TabPage();
            this.btnRent = new System.Windows.Forms.Button();
            this.txtRNoOfDays = new System.Windows.Forms.TextBox();
            this.txtRMId = new System.Windows.Forms.TextBox();
            this.txtRCId = new System.Windows.Forms.TextBox();
            this.lblRNoOfDays = new System.Windows.Forms.Label();
            this.lblRMID = new System.Windows.Forms.Label();
            this.lblRCID = new System.Windows.Forms.Label();
            this.Back_Movie = new System.Windows.Forms.TabPage();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblRentID = new System.Windows.Forms.Label();
            this.txtRentID = new System.Windows.Forms.TextBox();
            this.Customers = new System.Windows.Forms.TabPage();
            this.tabControl3 = new System.Windows.Forms.TabControl();
            this.Add_Customer = new System.Windows.Forms.TabPage();
            this.btnSCus = new System.Windows.Forms.Button();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtLName = new System.Windows.Forms.TextBox();
            this.txtFName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblLName = new System.Windows.Forms.Label();
            this.lblFName = new System.Windows.Forms.Label();
            this.Edit_Customer = new System.Windows.Forms.TabPage();
            this.txtEditCId = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnECus = new System.Windows.Forms.Button();
            this.txtEditCPhone = new System.Windows.Forms.TextBox();
            this.txtEditCLName = new System.Windows.Forms.TextBox();
            this.txtEditCFName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Delete_Customer = new System.Windows.Forms.TabPage();
            this.btnDelCus = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDelCus = new System.Windows.Forms.TextBox();
            this.Show_Customers = new System.Windows.Forms.TabPage();
            this.dvgCustomers = new System.Windows.Forms.DataGridView();
            this.History = new System.Windows.Forms.TabPage();
            this.dvgHistory = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.Movies.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.Movies_Details.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgMovies)).BeginInit();
            this.Add_Movie.SuspendLayout();
            this.Delete_Movie.SuspendLayout();
            this.Edit_Movie.SuspendLayout();
            this.Rent_Movie.SuspendLayout();
            this.Back_Movie.SuspendLayout();
            this.Customers.SuspendLayout();
            this.tabControl3.SuspendLayout();
            this.Add_Customer.SuspendLayout();
            this.Edit_Customer.SuspendLayout();
            this.Delete_Customer.SuspendLayout();
            this.Show_Customers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgCustomers)).BeginInit();
            this.History.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tabControl1.Controls.Add(this.Movies);
            this.tabControl1.Controls.Add(this.Customers);
            this.tabControl1.Controls.Add(this.History);
            this.tabControl1.Font = new System.Drawing.Font("Ravie", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1308, 745);
            this.tabControl1.TabIndex = 0;
            // 
            // Movies
            // 
            this.Movies.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.Movies.BackColor = System.Drawing.Color.Transparent;
            this.Movies.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Movies.Controls.Add(this.tabControl2);
            this.Movies.Font = new System.Drawing.Font("Ravie", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Movies.ForeColor = System.Drawing.Color.Black;
            this.Movies.Location = new System.Drawing.Point(55, 4);
            this.Movies.Name = "Movies";
            this.Movies.Padding = new System.Windows.Forms.Padding(3);
            this.Movies.Size = new System.Drawing.Size(1249, 737);
            this.Movies.TabIndex = 0;
            this.Movies.Text = "Movies";
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.Movies_Details);
            this.tabControl2.Controls.Add(this.Add_Movie);
            this.tabControl2.Controls.Add(this.Delete_Movie);
            this.tabControl2.Controls.Add(this.Edit_Movie);
            this.tabControl2.Controls.Add(this.Rent_Movie);
            this.tabControl2.Controls.Add(this.Back_Movie);
            this.tabControl2.Font = new System.Drawing.Font("Unispace", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl2.Location = new System.Drawing.Point(6, -2);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(1238, 741);
            this.tabControl2.TabIndex = 0;
            // 
            // Movies_Details
            // 
            this.Movies_Details.Controls.Add(this.dvgMovies);
            this.Movies_Details.Location = new System.Drawing.Point(4, 37);
            this.Movies_Details.Name = "Movies_Details";
            this.Movies_Details.Size = new System.Drawing.Size(1230, 700);
            this.Movies_Details.TabIndex = 5;
            this.Movies_Details.Text = "Movies_Details";
            this.Movies_Details.UseVisualStyleBackColor = true;
            // 
            // dvgMovies
            // 
            this.dvgMovies.AllowUserToAddRows = false;
            this.dvgMovies.AllowUserToDeleteRows = false;
            this.dvgMovies.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Unispace", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dvgMovies.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dvgMovies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgMovies.Location = new System.Drawing.Point(3, 3);
            this.dvgMovies.Name = "dvgMovies";
            this.dvgMovies.ReadOnly = true;
            this.dvgMovies.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvgMovies.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dvgMovies.RowTemplate.Height = 24;
            this.dvgMovies.Size = new System.Drawing.Size(1224, 694);
            this.dvgMovies.TabIndex = 1;
            this.dvgMovies.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_2);
            // 
            // Add_Movie
            // 
            this.Add_Movie.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Add_Movie.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Add_Movie.BackgroundImage")));
            this.Add_Movie.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Add_Movie.Controls.Add(this.button1);
            this.Add_Movie.Controls.Add(this.txtMType);
            this.Add_Movie.Controls.Add(this.txtPricePerDay);
            this.Add_Movie.Controls.Add(this.txtNoOfCopies);
            this.Add_Movie.Controls.Add(this.txtMName);
            this.Add_Movie.Controls.Add(this.lblMType);
            this.Add_Movie.Controls.Add(this.lblNoOfCopies);
            this.Add_Movie.Controls.Add(this.lablPricePerDay);
            this.Add_Movie.Controls.Add(this.lblMName);
            this.Add_Movie.Location = new System.Drawing.Point(4, 37);
            this.Add_Movie.Name = "Add_Movie";
            this.Add_Movie.Size = new System.Drawing.Size(1230, 700);
            this.Add_Movie.TabIndex = 6;
            this.Add_Movie.Text = "Add_Movie";
            this.Add_Movie.Click += new System.EventHandler(this.Add_Movie_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.button1.Location = new System.Drawing.Point(465, 586);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(300, 70);
            this.button1.TabIndex = 16;
            this.button1.Text = "Save";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtMType
            // 
            this.txtMType.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtMType.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMType.Location = new System.Drawing.Point(549, 436);
            this.txtMType.Multiline = true;
            this.txtMType.Name = "txtMType";
            this.txtMType.Size = new System.Drawing.Size(305, 43);
            this.txtMType.TabIndex = 15;
            // 
            // txtPricePerDay
            // 
            this.txtPricePerDay.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtPricePerDay.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPricePerDay.Location = new System.Drawing.Point(549, 320);
            this.txtPricePerDay.Multiline = true;
            this.txtPricePerDay.Name = "txtPricePerDay";
            this.txtPricePerDay.Size = new System.Drawing.Size(305, 43);
            this.txtPricePerDay.TabIndex = 14;
            this.txtPricePerDay.TextChanged += new System.EventHandler(this.txtPricePerDay_TextChanged);
            this.txtPricePerDay.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox3_KeyPress);
            // 
            // txtNoOfCopies
            // 
            this.txtNoOfCopies.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtNoOfCopies.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoOfCopies.Location = new System.Drawing.Point(549, 204);
            this.txtNoOfCopies.Multiline = true;
            this.txtNoOfCopies.Name = "txtNoOfCopies";
            this.txtNoOfCopies.Size = new System.Drawing.Size(305, 43);
            this.txtNoOfCopies.TabIndex = 13;
            this.txtNoOfCopies.TextChanged += new System.EventHandler(this.txtNoOfCopies_TextChanged);
            this.txtNoOfCopies.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
            // 
            // txtMName
            // 
            this.txtMName.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtMName.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMName.Location = new System.Drawing.Point(549, 88);
            this.txtMName.Multiline = true;
            this.txtMName.Name = "txtMName";
            this.txtMName.Size = new System.Drawing.Size(305, 43);
            this.txtMName.TabIndex = 12;
            // 
            // lblMType
            // 
            this.lblMType.AutoSize = true;
            this.lblMType.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblMType.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMType.Location = new System.Drawing.Point(155, 436);
            this.lblMType.Name = "lblMType";
            this.lblMType.Size = new System.Drawing.Size(195, 36);
            this.lblMType.TabIndex = 11;
            this.lblMType.Text = "Movie Type";
            this.lblMType.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblNoOfCopies
            // 
            this.lblNoOfCopies.AutoSize = true;
            this.lblNoOfCopies.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblNoOfCopies.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoOfCopies.Location = new System.Drawing.Point(155, 204);
            this.lblNoOfCopies.Name = "lblNoOfCopies";
            this.lblNoOfCopies.Size = new System.Drawing.Size(303, 36);
            this.lblNoOfCopies.TabIndex = 10;
            this.lblNoOfCopies.Text = "Number Of Copies";
            // 
            // lablPricePerDay
            // 
            this.lablPricePerDay.AutoSize = true;
            this.lablPricePerDay.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lablPricePerDay.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lablPricePerDay.Location = new System.Drawing.Point(155, 320);
            this.lablPricePerDay.Name = "lablPricePerDay";
            this.lablPricePerDay.Size = new System.Drawing.Size(249, 36);
            this.lablPricePerDay.TabIndex = 9;
            this.lablPricePerDay.Text = "Price Per Day";
            // 
            // lblMName
            // 
            this.lblMName.AutoSize = true;
            this.lblMName.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblMName.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMName.Location = new System.Drawing.Point(155, 88);
            this.lblMName.Name = "lblMName";
            this.lblMName.Size = new System.Drawing.Size(231, 36);
            this.lblMName.TabIndex = 8;
            this.lblMName.Text = "Movie\'s Name";
            // 
            // Delete_Movie
            // 
            this.Delete_Movie.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Delete_Movie.BackgroundImage")));
            this.Delete_Movie.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Delete_Movie.Controls.Add(this.btnDelete);
            this.Delete_Movie.Controls.Add(this.lblMId);
            this.Delete_Movie.Controls.Add(this.txtMId);
            this.Delete_Movie.Location = new System.Drawing.Point(4, 37);
            this.Delete_Movie.Name = "Delete_Movie";
            this.Delete_Movie.Size = new System.Drawing.Size(1230, 700);
            this.Delete_Movie.TabIndex = 2;
            this.Delete_Movie.Text = "Delete_Movie";
            this.Delete_Movie.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDelete.Location = new System.Drawing.Point(455, 451);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(300, 70);
            this.btnDelete.TabIndex = 17;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblMId
            // 
            this.lblMId.AutoSize = true;
            this.lblMId.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblMId.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMId.Location = new System.Drawing.Point(126, 270);
            this.lblMId.Name = "lblMId";
            this.lblMId.Size = new System.Drawing.Size(195, 36);
            this.lblMId.TabIndex = 14;
            this.lblMId.Text = "Movie\'s Id";
            // 
            // txtMId
            // 
            this.txtMId.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtMId.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMId.Location = new System.Drawing.Point(475, 270);
            this.txtMId.Multiline = true;
            this.txtMId.Name = "txtMId";
            this.txtMId.Size = new System.Drawing.Size(479, 43);
            this.txtMId.TabIndex = 13;
            // 
            // Edit_Movie
            // 
            this.Edit_Movie.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Edit_Movie.BackgroundImage")));
            this.Edit_Movie.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Edit_Movie.Controls.Add(this.btnEditM);
            this.Edit_Movie.Controls.Add(this.txtEMId);
            this.Edit_Movie.Controls.Add(this.lblEMId);
            this.Edit_Movie.Controls.Add(this.txtEMType);
            this.Edit_Movie.Controls.Add(this.txtEMPricePerDay);
            this.Edit_Movie.Controls.Add(this.txtEMNoOfCopies);
            this.Edit_Movie.Controls.Add(this.txtEMName);
            this.Edit_Movie.Controls.Add(this.lblEMType);
            this.Edit_Movie.Controls.Add(this.lblEMNoOfCopies);
            this.Edit_Movie.Controls.Add(this.lblEMPricePerDay);
            this.Edit_Movie.Controls.Add(this.lblEMName);
            this.Edit_Movie.Location = new System.Drawing.Point(4, 37);
            this.Edit_Movie.Name = "Edit_Movie";
            this.Edit_Movie.Size = new System.Drawing.Size(1230, 700);
            this.Edit_Movie.TabIndex = 3;
            this.Edit_Movie.Text = "Edit_Movie";
            this.Edit_Movie.UseVisualStyleBackColor = true;
            this.Edit_Movie.Click += new System.EventHandler(this.Edit_Movie_Click);
            // 
            // btnEditM
            // 
            this.btnEditM.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnEditM.Location = new System.Drawing.Point(456, 602);
            this.btnEditM.Name = "btnEditM";
            this.btnEditM.Size = new System.Drawing.Size(300, 70);
            this.btnEditM.TabIndex = 26;
            this.btnEditM.Text = "Edit";
            this.btnEditM.UseVisualStyleBackColor = false;
            this.btnEditM.Click += new System.EventHandler(this.btnEditM_Click);
            // 
            // txtEMId
            // 
            this.txtEMId.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtEMId.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEMId.Location = new System.Drawing.Point(544, 30);
            this.txtEMId.Multiline = true;
            this.txtEMId.Name = "txtEMId";
            this.txtEMId.Size = new System.Drawing.Size(305, 43);
            this.txtEMId.TabIndex = 25;
            // 
            // lblEMId
            // 
            this.lblEMId.AutoSize = true;
            this.lblEMId.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblEMId.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEMId.Location = new System.Drawing.Point(150, 30);
            this.lblEMId.Name = "lblEMId";
            this.lblEMId.Size = new System.Drawing.Size(195, 36);
            this.lblEMId.TabIndex = 24;
            this.lblEMId.Text = "Movie\'s Id";
            // 
            // txtEMType
            // 
            this.txtEMType.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtEMType.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEMType.Location = new System.Drawing.Point(544, 480);
            this.txtEMType.Multiline = true;
            this.txtEMType.Name = "txtEMType";
            this.txtEMType.Size = new System.Drawing.Size(305, 43);
            this.txtEMType.TabIndex = 23;
            // 
            // txtEMPricePerDay
            // 
            this.txtEMPricePerDay.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtEMPricePerDay.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEMPricePerDay.Location = new System.Drawing.Point(544, 364);
            this.txtEMPricePerDay.Multiline = true;
            this.txtEMPricePerDay.Name = "txtEMPricePerDay";
            this.txtEMPricePerDay.Size = new System.Drawing.Size(305, 43);
            this.txtEMPricePerDay.TabIndex = 22;
            // 
            // txtEMNoOfCopies
            // 
            this.txtEMNoOfCopies.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtEMNoOfCopies.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEMNoOfCopies.Location = new System.Drawing.Point(544, 248);
            this.txtEMNoOfCopies.Multiline = true;
            this.txtEMNoOfCopies.Name = "txtEMNoOfCopies";
            this.txtEMNoOfCopies.Size = new System.Drawing.Size(305, 43);
            this.txtEMNoOfCopies.TabIndex = 21;
            // 
            // txtEMName
            // 
            this.txtEMName.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtEMName.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEMName.Location = new System.Drawing.Point(544, 132);
            this.txtEMName.Multiline = true;
            this.txtEMName.Name = "txtEMName";
            this.txtEMName.Size = new System.Drawing.Size(305, 43);
            this.txtEMName.TabIndex = 20;
            // 
            // lblEMType
            // 
            this.lblEMType.AutoSize = true;
            this.lblEMType.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblEMType.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEMType.Location = new System.Drawing.Point(150, 480);
            this.lblEMType.Name = "lblEMType";
            this.lblEMType.Size = new System.Drawing.Size(195, 36);
            this.lblEMType.TabIndex = 19;
            this.lblEMType.Text = "Movie Type";
            // 
            // lblEMNoOfCopies
            // 
            this.lblEMNoOfCopies.AutoSize = true;
            this.lblEMNoOfCopies.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblEMNoOfCopies.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEMNoOfCopies.Location = new System.Drawing.Point(150, 248);
            this.lblEMNoOfCopies.Name = "lblEMNoOfCopies";
            this.lblEMNoOfCopies.Size = new System.Drawing.Size(303, 36);
            this.lblEMNoOfCopies.TabIndex = 18;
            this.lblEMNoOfCopies.Text = "Number Of Copies";
            // 
            // lblEMPricePerDay
            // 
            this.lblEMPricePerDay.AutoSize = true;
            this.lblEMPricePerDay.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblEMPricePerDay.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEMPricePerDay.Location = new System.Drawing.Point(150, 364);
            this.lblEMPricePerDay.Name = "lblEMPricePerDay";
            this.lblEMPricePerDay.Size = new System.Drawing.Size(249, 36);
            this.lblEMPricePerDay.TabIndex = 17;
            this.lblEMPricePerDay.Text = "Price Per Day";
            // 
            // lblEMName
            // 
            this.lblEMName.AutoSize = true;
            this.lblEMName.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblEMName.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEMName.Location = new System.Drawing.Point(150, 132);
            this.lblEMName.Name = "lblEMName";
            this.lblEMName.Size = new System.Drawing.Size(231, 36);
            this.lblEMName.TabIndex = 16;
            this.lblEMName.Text = "Movie\'s Name";
            this.lblEMName.Click += new System.EventHandler(this.label4_Click_1);
            // 
            // Rent_Movie
            // 
            this.Rent_Movie.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Rent_Movie.BackgroundImage")));
            this.Rent_Movie.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Rent_Movie.Controls.Add(this.btnRent);
            this.Rent_Movie.Controls.Add(this.txtRNoOfDays);
            this.Rent_Movie.Controls.Add(this.txtRMId);
            this.Rent_Movie.Controls.Add(this.txtRCId);
            this.Rent_Movie.Controls.Add(this.lblRNoOfDays);
            this.Rent_Movie.Controls.Add(this.lblRMID);
            this.Rent_Movie.Controls.Add(this.lblRCID);
            this.Rent_Movie.Location = new System.Drawing.Point(4, 37);
            this.Rent_Movie.Name = "Rent_Movie";
            this.Rent_Movie.Size = new System.Drawing.Size(1230, 700);
            this.Rent_Movie.TabIndex = 4;
            this.Rent_Movie.Text = "Rent_Movie";
            this.Rent_Movie.UseVisualStyleBackColor = true;
            // 
            // btnRent
            // 
            this.btnRent.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnRent.Location = new System.Drawing.Point(459, 563);
            this.btnRent.Name = "btnRent";
            this.btnRent.Size = new System.Drawing.Size(300, 70);
            this.btnRent.TabIndex = 20;
            this.btnRent.Text = "Rent";
            this.btnRent.UseVisualStyleBackColor = false;
            this.btnRent.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtRNoOfDays
            // 
            this.txtRNoOfDays.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtRNoOfDays.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.txtRNoOfDays.Location = new System.Drawing.Point(502, 401);
            this.txtRNoOfDays.Multiline = true;
            this.txtRNoOfDays.Name = "txtRNoOfDays";
            this.txtRNoOfDays.Size = new System.Drawing.Size(305, 43);
            this.txtRNoOfDays.TabIndex = 19;
            this.txtRNoOfDays.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // txtRMId
            // 
            this.txtRMId.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtRMId.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.txtRMId.Location = new System.Drawing.Point(502, 245);
            this.txtRMId.Multiline = true;
            this.txtRMId.Name = "txtRMId";
            this.txtRMId.Size = new System.Drawing.Size(305, 43);
            this.txtRMId.TabIndex = 18;
            // 
            // txtRCId
            // 
            this.txtRCId.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtRCId.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRCId.Location = new System.Drawing.Point(502, 82);
            this.txtRCId.Multiline = true;
            this.txtRCId.Name = "txtRCId";
            this.txtRCId.Size = new System.Drawing.Size(305, 43);
            this.txtRCId.TabIndex = 17;
            // 
            // lblRNoOfDays
            // 
            this.lblRNoOfDays.AutoSize = true;
            this.lblRNoOfDays.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblRNoOfDays.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRNoOfDays.Location = new System.Drawing.Point(163, 408);
            this.lblRNoOfDays.Name = "lblRNoOfDays";
            this.lblRNoOfDays.Size = new System.Drawing.Size(249, 36);
            this.lblRNoOfDays.TabIndex = 16;
            this.lblRNoOfDays.Text = "Numer Of Days";
            // 
            // lblRMID
            // 
            this.lblRMID.AutoSize = true;
            this.lblRMID.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblRMID.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRMID.Location = new System.Drawing.Point(217, 245);
            this.lblRMID.Name = "lblRMID";
            this.lblRMID.Size = new System.Drawing.Size(159, 36);
            this.lblRMID.TabIndex = 15;
            this.lblRMID.Text = "Movie ID";
            this.lblRMID.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblRCID
            // 
            this.lblRCID.AutoSize = true;
            this.lblRCID.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblRCID.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRCID.Location = new System.Drawing.Point(145, 82);
            this.lblRCID.Name = "lblRCID";
            this.lblRCID.Size = new System.Drawing.Size(249, 36);
            this.lblRCID.TabIndex = 14;
            this.lblRCID.Text = "Customer\'s ID";
            // 
            // Back_Movie
            // 
            this.Back_Movie.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Back_Movie.BackgroundImage")));
            this.Back_Movie.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Back_Movie.Controls.Add(this.btnBack);
            this.Back_Movie.Controls.Add(this.lblRentID);
            this.Back_Movie.Controls.Add(this.txtRentID);
            this.Back_Movie.Location = new System.Drawing.Point(4, 37);
            this.Back_Movie.Name = "Back_Movie";
            this.Back_Movie.Size = new System.Drawing.Size(1230, 700);
            this.Back_Movie.TabIndex = 7;
            this.Back_Movie.Text = "Back_Movie";
            this.Back_Movie.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnBack.Location = new System.Drawing.Point(486, 433);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(300, 70);
            this.btnBack.TabIndex = 20;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblRentID
            // 
            this.lblRentID.AutoSize = true;
            this.lblRentID.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblRentID.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentID.Location = new System.Drawing.Point(157, 252);
            this.lblRentID.Name = "lblRentID";
            this.lblRentID.Size = new System.Drawing.Size(177, 36);
            this.lblRentID.TabIndex = 19;
            this.lblRentID.Text = "Rent\'s Id";
            // 
            // txtRentID
            // 
            this.txtRentID.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtRentID.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRentID.Location = new System.Drawing.Point(506, 252);
            this.txtRentID.Multiline = true;
            this.txtRentID.Name = "txtRentID";
            this.txtRentID.Size = new System.Drawing.Size(479, 43);
            this.txtRentID.TabIndex = 18;
            // 
            // Customers
            // 
            this.Customers.Controls.Add(this.tabControl3);
            this.Customers.Location = new System.Drawing.Point(55, 4);
            this.Customers.Name = "Customers";
            this.Customers.Padding = new System.Windows.Forms.Padding(3);
            this.Customers.Size = new System.Drawing.Size(1249, 737);
            this.Customers.TabIndex = 1;
            this.Customers.Text = "Customers";
            this.Customers.UseVisualStyleBackColor = true;
            this.Customers.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // tabControl3
            // 
            this.tabControl3.Controls.Add(this.Add_Customer);
            this.tabControl3.Controls.Add(this.Edit_Customer);
            this.tabControl3.Controls.Add(this.Delete_Customer);
            this.tabControl3.Controls.Add(this.Show_Customers);
            this.tabControl3.Font = new System.Drawing.Font("Unispace", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl3.Location = new System.Drawing.Point(6, 6);
            this.tabControl3.Name = "tabControl3";
            this.tabControl3.SelectedIndex = 0;
            this.tabControl3.Size = new System.Drawing.Size(1243, 735);
            this.tabControl3.TabIndex = 0;
            // 
            // Add_Customer
            // 
            this.Add_Customer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Add_Customer.BackgroundImage")));
            this.Add_Customer.Controls.Add(this.btnSCus);
            this.Add_Customer.Controls.Add(this.txtPhone);
            this.Add_Customer.Controls.Add(this.txtLName);
            this.Add_Customer.Controls.Add(this.txtFName);
            this.Add_Customer.Controls.Add(this.lblPhone);
            this.Add_Customer.Controls.Add(this.lblLName);
            this.Add_Customer.Controls.Add(this.lblFName);
            this.Add_Customer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.Add_Customer.Location = new System.Drawing.Point(4, 37);
            this.Add_Customer.Name = "Add_Customer";
            this.Add_Customer.Padding = new System.Windows.Forms.Padding(3);
            this.Add_Customer.Size = new System.Drawing.Size(1235, 694);
            this.Add_Customer.TabIndex = 0;
            this.Add_Customer.Text = "Add_Customer";
            this.Add_Customer.UseVisualStyleBackColor = true;
            this.Add_Customer.Click += new System.EventHandler(this.tabPage2_Click_1);
            // 
            // btnSCus
            // 
            this.btnSCus.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnSCus.Location = new System.Drawing.Point(501, 559);
            this.btnSCus.Name = "btnSCus";
            this.btnSCus.Size = new System.Drawing.Size(300, 70);
            this.btnSCus.TabIndex = 13;
            this.btnSCus.Text = "Save";
            this.btnSCus.UseVisualStyleBackColor = false;
            this.btnSCus.Click += new System.EventHandler(this.btnSCus_Click_1);
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtPhone.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.txtPhone.Location = new System.Drawing.Point(496, 411);
            this.txtPhone.Multiline = true;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(305, 43);
            this.txtPhone.TabIndex = 12;
            this.txtPhone.TextChanged += new System.EventHandler(this.txtPhone_TextChanged);
            this.txtPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhone_KeyPress);
            // 
            // txtLName
            // 
            this.txtLName.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtLName.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.txtLName.Location = new System.Drawing.Point(496, 255);
            this.txtLName.Multiline = true;
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(305, 43);
            this.txtLName.TabIndex = 11;
            // 
            // txtFName
            // 
            this.txtFName.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtFName.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFName.Location = new System.Drawing.Point(496, 92);
            this.txtFName.Multiline = true;
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(305, 43);
            this.txtFName.TabIndex = 10;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblPhone.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.Location = new System.Drawing.Point(103, 418);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(231, 36);
            this.lblPhone.TabIndex = 9;
            this.lblPhone.Text = "Phone Number";
            // 
            // lblLName
            // 
            this.lblLName.AutoSize = true;
            this.lblLName.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblLName.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLName.Location = new System.Drawing.Point(157, 255);
            this.lblLName.Name = "lblLName";
            this.lblLName.Size = new System.Drawing.Size(177, 36);
            this.lblLName.TabIndex = 8;
            this.lblLName.Text = "Last Name";
            // 
            // lblFName
            // 
            this.lblFName.AutoSize = true;
            this.lblFName.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblFName.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFName.Location = new System.Drawing.Point(139, 92);
            this.lblFName.Name = "lblFName";
            this.lblFName.Size = new System.Drawing.Size(195, 36);
            this.lblFName.TabIndex = 7;
            this.lblFName.Text = "First Name";
            // 
            // Edit_Customer
            // 
            this.Edit_Customer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Edit_Customer.BackgroundImage")));
            this.Edit_Customer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Edit_Customer.Controls.Add(this.txtEditCId);
            this.Edit_Customer.Controls.Add(this.label4);
            this.Edit_Customer.Controls.Add(this.btnECus);
            this.Edit_Customer.Controls.Add(this.txtEditCPhone);
            this.Edit_Customer.Controls.Add(this.txtEditCLName);
            this.Edit_Customer.Controls.Add(this.txtEditCFName);
            this.Edit_Customer.Controls.Add(this.label1);
            this.Edit_Customer.Controls.Add(this.label2);
            this.Edit_Customer.Controls.Add(this.label3);
            this.Edit_Customer.Location = new System.Drawing.Point(4, 37);
            this.Edit_Customer.Name = "Edit_Customer";
            this.Edit_Customer.Padding = new System.Windows.Forms.Padding(3);
            this.Edit_Customer.Size = new System.Drawing.Size(1235, 694);
            this.Edit_Customer.TabIndex = 1;
            this.Edit_Customer.Text = "Edit_Customer";
            this.Edit_Customer.UseVisualStyleBackColor = true;
            // 
            // txtEditCId
            // 
            this.txtEditCId.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtEditCId.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditCId.Location = new System.Drawing.Point(514, 20);
            this.txtEditCId.Multiline = true;
            this.txtEditCId.Name = "txtEditCId";
            this.txtEditCId.Size = new System.Drawing.Size(305, 43);
            this.txtEditCId.TabIndex = 22;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label4.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(139, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(213, 36);
            this.label4.TabIndex = 21;
            this.label4.Text = "Customer Id";
            this.label4.Click += new System.EventHandler(this.label4_Click_2);
            // 
            // btnECus
            // 
            this.btnECus.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnECus.Location = new System.Drawing.Point(519, 588);
            this.btnECus.Name = "btnECus";
            this.btnECus.Size = new System.Drawing.Size(300, 70);
            this.btnECus.TabIndex = 20;
            this.btnECus.Text = "Edit";
            this.btnECus.UseVisualStyleBackColor = false;
            this.btnECus.Click += new System.EventHandler(this.btnECus_Click);
            // 
            // txtEditCPhone
            // 
            this.txtEditCPhone.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtEditCPhone.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.txtEditCPhone.Location = new System.Drawing.Point(514, 473);
            this.txtEditCPhone.Multiline = true;
            this.txtEditCPhone.Name = "txtEditCPhone";
            this.txtEditCPhone.Size = new System.Drawing.Size(305, 43);
            this.txtEditCPhone.TabIndex = 19;
            this.txtEditCPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEditCPhone_KeyPress);
            // 
            // txtEditCLName
            // 
            this.txtEditCLName.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtEditCLName.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.txtEditCLName.Location = new System.Drawing.Point(514, 317);
            this.txtEditCLName.Multiline = true;
            this.txtEditCLName.Name = "txtEditCLName";
            this.txtEditCLName.Size = new System.Drawing.Size(305, 43);
            this.txtEditCLName.TabIndex = 18;
            // 
            // txtEditCFName
            // 
            this.txtEditCFName.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtEditCFName.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEditCFName.Location = new System.Drawing.Point(514, 154);
            this.txtEditCFName.Multiline = true;
            this.txtEditCFName.Name = "txtEditCFName";
            this.txtEditCFName.Size = new System.Drawing.Size(305, 43);
            this.txtEditCFName.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label1.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(121, 480);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(231, 36);
            this.label1.TabIndex = 16;
            this.label1.Text = "Phone Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label2.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(175, 317);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(177, 36);
            this.label2.TabIndex = 15;
            this.label2.Text = "Last Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label3.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(157, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(195, 36);
            this.label3.TabIndex = 14;
            this.label3.Text = "First Name";
            // 
            // Delete_Customer
            // 
            this.Delete_Customer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("Delete_Customer.BackgroundImage")));
            this.Delete_Customer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Delete_Customer.Controls.Add(this.btnDelCus);
            this.Delete_Customer.Controls.Add(this.label5);
            this.Delete_Customer.Controls.Add(this.txtDelCus);
            this.Delete_Customer.Location = new System.Drawing.Point(4, 37);
            this.Delete_Customer.Name = "Delete_Customer";
            this.Delete_Customer.Size = new System.Drawing.Size(1235, 694);
            this.Delete_Customer.TabIndex = 2;
            this.Delete_Customer.Text = "Delete_Customer";
            this.Delete_Customer.UseVisualStyleBackColor = true;
            // 
            // btnDelCus
            // 
            this.btnDelCus.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDelCus.Location = new System.Drawing.Point(483, 455);
            this.btnDelCus.Name = "btnDelCus";
            this.btnDelCus.Size = new System.Drawing.Size(300, 70);
            this.btnDelCus.TabIndex = 20;
            this.btnDelCus.Text = "Delete";
            this.btnDelCus.UseVisualStyleBackColor = false;
            this.btnDelCus.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label5.Font = new System.Drawing.Font("Unispace", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(154, 274);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(267, 36);
            this.label5.TabIndex = 19;
            this.label5.Text = "Customers\'s Id";
            // 
            // txtDelCus
            // 
            this.txtDelCus.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtDelCus.Font = new System.Drawing.Font("Times New Roman", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDelCus.Location = new System.Drawing.Point(503, 274);
            this.txtDelCus.Multiline = true;
            this.txtDelCus.Name = "txtDelCus";
            this.txtDelCus.Size = new System.Drawing.Size(479, 43);
            this.txtDelCus.TabIndex = 18;
            // 
            // Show_Customers
            // 
            this.Show_Customers.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Show_Customers.Controls.Add(this.dvgCustomers);
            this.Show_Customers.Location = new System.Drawing.Point(4, 37);
            this.Show_Customers.Name = "Show_Customers";
            this.Show_Customers.Size = new System.Drawing.Size(1235, 694);
            this.Show_Customers.TabIndex = 3;
            this.Show_Customers.Text = "Show_Customers";
            this.Show_Customers.UseVisualStyleBackColor = true;
            // 
            // dvgCustomers
            // 
            this.dvgCustomers.AllowUserToAddRows = false;
            this.dvgCustomers.AllowUserToDeleteRows = false;
            this.dvgCustomers.AllowUserToOrderColumns = true;
            this.dvgCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgCustomers.Location = new System.Drawing.Point(3, 0);
            this.dvgCustomers.Name = "dvgCustomers";
            this.dvgCustomers.ReadOnly = true;
            this.dvgCustomers.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvgCustomers.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dvgCustomers.RowTemplate.Height = 24;
            this.dvgCustomers.Size = new System.Drawing.Size(1224, 694);
            this.dvgCustomers.TabIndex = 2;
            this.dvgCustomers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // History
            // 
            this.History.Controls.Add(this.dvgHistory);
            this.History.Location = new System.Drawing.Point(55, 4);
            this.History.Name = "History";
            this.History.Padding = new System.Windows.Forms.Padding(3);
            this.History.Size = new System.Drawing.Size(1249, 737);
            this.History.TabIndex = 2;
            this.History.Text = "History";
            this.History.UseVisualStyleBackColor = true;
            // 
            // dvgHistory
            // 
            this.dvgHistory.AllowUserToAddRows = false;
            this.dvgHistory.AllowUserToDeleteRows = false;
            this.dvgHistory.AllowUserToOrderColumns = true;
            this.dvgHistory.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.dvgHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgHistory.Location = new System.Drawing.Point(18, 6);
            this.dvgHistory.Name = "dvgHistory";
            this.dvgHistory.ReadOnly = true;
            this.dvgHistory.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dvgHistory.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dvgHistory.RowTemplate.Height = 24;
            this.dvgHistory.Size = new System.Drawing.Size(1216, 725);
            this.dvgHistory.TabIndex = 0;
            this.dvgHistory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1332, 769);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.Movies.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.Movies_Details.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dvgMovies)).EndInit();
            this.Add_Movie.ResumeLayout(false);
            this.Add_Movie.PerformLayout();
            this.Delete_Movie.ResumeLayout(false);
            this.Delete_Movie.PerformLayout();
            this.Edit_Movie.ResumeLayout(false);
            this.Edit_Movie.PerformLayout();
            this.Rent_Movie.ResumeLayout(false);
            this.Rent_Movie.PerformLayout();
            this.Back_Movie.ResumeLayout(false);
            this.Back_Movie.PerformLayout();
            this.Customers.ResumeLayout(false);
            this.tabControl3.ResumeLayout(false);
            this.Add_Customer.ResumeLayout(false);
            this.Add_Customer.PerformLayout();
            this.Edit_Customer.ResumeLayout(false);
            this.Edit_Customer.PerformLayout();
            this.Delete_Customer.ResumeLayout(false);
            this.Delete_Customer.PerformLayout();
            this.Show_Customers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dvgCustomers)).EndInit();
            this.History.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dvgHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage Movies;
        private System.Windows.Forms.TabPage Customers;
        private System.Windows.Forms.TabPage History;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage Delete_Movie;
        private System.Windows.Forms.TabPage Edit_Movie;
        private System.Windows.Forms.TabPage Rent_Movie;
        private System.Windows.Forms.TabControl tabControl3;
        private System.Windows.Forms.TabPage Add_Customer;
        private System.Windows.Forms.TabPage Edit_Customer;
        private System.Windows.Forms.TabPage Delete_Customer;
        private System.Windows.Forms.TabPage Show_Customers;
        private System.Windows.Forms.DataGridView dvgHistory;
        private System.Windows.Forms.TabPage Movies_Details;
        private System.Windows.Forms.TabPage Add_Movie;
        private System.Windows.Forms.DataGridView dvgMovies;
        private System.Windows.Forms.DataGridView dvgCustomers;
        private System.Windows.Forms.Button btnSCus;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtLName;
        private System.Windows.Forms.TextBox txtFName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblLName;
        private System.Windows.Forms.Label lblFName;
        private System.Windows.Forms.Label lblMType;
        private System.Windows.Forms.Label lblNoOfCopies;
        private System.Windows.Forms.Label lablPricePerDay;
        private System.Windows.Forms.Label lblMName;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtMType;
        private System.Windows.Forms.TextBox txtPricePerDay;
        private System.Windows.Forms.TextBox txtNoOfCopies;
        private System.Windows.Forms.TextBox txtMName;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblMId;
        private System.Windows.Forms.TextBox txtMId;
        private System.Windows.Forms.Label lblEMId;
        private System.Windows.Forms.TextBox txtEMType;
        private System.Windows.Forms.TextBox txtEMPricePerDay;
        private System.Windows.Forms.TextBox txtEMNoOfCopies;
        private System.Windows.Forms.TextBox txtEMName;
        private System.Windows.Forms.Label lblEMType;
        private System.Windows.Forms.Label lblEMNoOfCopies;
        private System.Windows.Forms.Label lblEMPricePerDay;
        private System.Windows.Forms.Label lblEMName;
        private System.Windows.Forms.Button btnEditM;
        private System.Windows.Forms.TextBox txtEMId;
        private System.Windows.Forms.Button btnRent;
        private System.Windows.Forms.TextBox txtRNoOfDays;
        private System.Windows.Forms.TextBox txtRMId;
        private System.Windows.Forms.TextBox txtRCId;
        private System.Windows.Forms.Label lblRNoOfDays;
        private System.Windows.Forms.Label lblRMID;
        private System.Windows.Forms.Label lblRCID;
        private System.Windows.Forms.TabPage Back_Movie;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblRentID;
        private System.Windows.Forms.TextBox txtRentID;
        private System.Windows.Forms.TextBox txtEditCId;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnECus;
        private System.Windows.Forms.TextBox txtEditCPhone;
        private System.Windows.Forms.TextBox txtEditCLName;
        private System.Windows.Forms.TextBox txtEditCFName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnDelCus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDelCus;
    }
}

