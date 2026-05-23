namespace StayLite
{
    partial class StayLiteForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelLogin;
        private System.Windows.Forms.Panel panelAuthCard;
        private System.Windows.Forms.Panel panelLoginForm;
        private System.Windows.Forms.Panel panelSignupForm;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelDashboard;
        private System.Windows.Forms.Panel panelBookings;
        private System.Windows.Forms.Panel panelRooms;
        private System.Windows.Forms.Panel panelStatBookingsToday;
        private System.Windows.Forms.Panel panelStatAvailableRooms;
        private System.Windows.Forms.Panel panelStatCurrentBookings;
        private System.Windows.Forms.Panel panelBookingForm;
        private System.Windows.Forms.Panel panelBookingTable;
        private System.Windows.Forms.Panel panelRoomForm;
        private System.Windows.Forms.Panel panelRoomsTable;

        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnShowSignup;
        private System.Windows.Forms.Button btnSignup;
        private System.Windows.Forms.Button btnShowLogin;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnBookings;
        private System.Windows.Forms.Button btnRooms;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnSaveBooking;
        private System.Windows.Forms.Button btnAddRoom;
        private System.Windows.Forms.Button btnUpdateRoom;
        private System.Windows.Forms.Button btnDeleteRoom;
        private System.Windows.Forms.Button btnRefreshRooms;
        private System.Windows.Forms.Button btnClearRoom;

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtSignupUsername;
        private System.Windows.Forms.TextBox txtSignupPassword;
        private System.Windows.Forms.TextBox txtSignupConfirm;
        private System.Windows.Forms.TextBox txtGuestName;
        private System.Windows.Forms.TextBox txtRoomNumber;
        private System.Windows.Forms.TextBox txtRoomType;
        private System.Windows.Forms.TextBox txtRoomPrice;

        private System.Windows.Forms.ComboBox cmbRoom;
        private System.Windows.Forms.ComboBox cmbRoomStatus;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.DataGridView dgvRooms;

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblLoginSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblSignupTitle;
        private System.Windows.Forms.Label lblSignupSubtitle;
        private System.Windows.Forms.Label lblSignupUsername;
        private System.Windows.Forms.Label lblSignupPassword;
        private System.Windows.Forms.Label lblSignupConfirm;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Label lblDashboardSubtitle;
        private System.Windows.Forms.Label lblBookingsTodayCaption;
        private System.Windows.Forms.Label lblBookingsTodayValue;
        private System.Windows.Forms.Label lblAvailableRoomsCaption;
        private System.Windows.Forms.Label lblAvailableRoomsValue;
        private System.Windows.Forms.Label lblCurrentBookingsCaption;
        private System.Windows.Forms.Label lblCurrentBookingsValue;
        private System.Windows.Forms.Label lblBookingsTitle;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.Label lblBookingStatus;
        private System.Windows.Forms.Label lblCurrentBookingsTitle;
        private System.Windows.Forms.Label lblRoomsTitle;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.Label lblRoomNumber;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.Label lblRoomStatusField;
        private System.Windows.Forms.Label lblRoomPrice;
        private System.Windows.Forms.Label lblRoomStatus;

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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.panelNav = new System.Windows.Forms.Panel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnBookings = new System.Windows.Forms.Button();
            this.btnRooms = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelLogin = new System.Windows.Forms.Panel();
            this.panelAuthCard = new System.Windows.Forms.Panel();
            this.panelLoginForm = new System.Windows.Forms.Panel();
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.lblLoginSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnShowSignup = new System.Windows.Forms.Button();
            this.panelSignupForm = new System.Windows.Forms.Panel();
            this.lblSignupTitle = new System.Windows.Forms.Label();
            this.lblSignupSubtitle = new System.Windows.Forms.Label();
            this.lblSignupUsername = new System.Windows.Forms.Label();
            this.txtSignupUsername = new System.Windows.Forms.TextBox();
            this.lblSignupPassword = new System.Windows.Forms.Label();
            this.txtSignupPassword = new System.Windows.Forms.TextBox();
            this.lblSignupConfirm = new System.Windows.Forms.Label();
            this.txtSignupConfirm = new System.Windows.Forms.TextBox();
            this.btnSignup = new System.Windows.Forms.Button();
            this.btnShowLogin = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelDashboard = new System.Windows.Forms.Panel();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.lblDashboardSubtitle = new System.Windows.Forms.Label();
            this.panelStatBookingsToday = new System.Windows.Forms.Panel();
            this.lblBookingsTodayValue = new System.Windows.Forms.Label();
            this.lblBookingsTodayCaption = new System.Windows.Forms.Label();
            this.panelStatAvailableRooms = new System.Windows.Forms.Panel();
            this.lblAvailableRoomsValue = new System.Windows.Forms.Label();
            this.lblAvailableRoomsCaption = new System.Windows.Forms.Label();
            this.panelStatCurrentBookings = new System.Windows.Forms.Panel();
            this.lblCurrentBookingsValue = new System.Windows.Forms.Label();
            this.lblCurrentBookingsCaption = new System.Windows.Forms.Label();
            this.panelBookings = new System.Windows.Forms.Panel();
            this.lblBookingsTitle = new System.Windows.Forms.Label();
            this.panelBookingForm = new System.Windows.Forms.Panel();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.txtGuestName = new System.Windows.Forms.TextBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.cmbRoom = new System.Windows.Forms.ComboBox();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.btnSaveBooking = new System.Windows.Forms.Button();
            this.lblBookingStatus = new System.Windows.Forms.Label();
            this.panelBookingTable = new System.Windows.Forms.Panel();
            this.lblCurrentBookingsTitle = new System.Windows.Forms.Label();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.panelRooms = new System.Windows.Forms.Panel();
            this.lblRoomsTitle = new System.Windows.Forms.Label();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.panelRoomForm = new System.Windows.Forms.Panel();
            this.lblRoomNumber = new System.Windows.Forms.Label();
            this.txtRoomNumber = new System.Windows.Forms.TextBox();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.txtRoomType = new System.Windows.Forms.TextBox();
            this.lblRoomStatusField = new System.Windows.Forms.Label();
            this.cmbRoomStatus = new System.Windows.Forms.ComboBox();
            this.lblRoomPrice = new System.Windows.Forms.Label();
            this.txtRoomPrice = new System.Windows.Forms.TextBox();
            this.btnAddRoom = new System.Windows.Forms.Button();
            this.btnUpdateRoom = new System.Windows.Forms.Button();
            this.btnDeleteRoom = new System.Windows.Forms.Button();
            this.btnRefreshRooms = new System.Windows.Forms.Button();
            this.btnClearRoom = new System.Windows.Forms.Button();
            this.lblRoomStatus = new System.Windows.Forms.Label();
            this.panelRoomsTable = new System.Windows.Forms.Panel();
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelNav.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelLogin.SuspendLayout();
            this.panelAuthCard.SuspendLayout();
            this.panelLoginForm.SuspendLayout();
            this.panelSignupForm.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelDashboard.SuspendLayout();
            this.panelStatBookingsToday.SuspendLayout();
            this.panelStatAvailableRooms.SuspendLayout();
            this.panelStatCurrentBookings.SuspendLayout();
            this.panelBookings.SuspendLayout();
            this.panelBookingForm.SuspendLayout();
            this.panelBookingTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.panelRooms.SuspendLayout();
            this.panelRoomForm.SuspendLayout();
            this.panelRoomsTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Controls.Add(this.lblHeaderSubtitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1184, 96);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 21F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(529, 8);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(145, 47);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "StayLite";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(236)))), ((int)(((byte)(255)))));
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(459, 64);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(297, 21);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "Effortless management. Exceptional stays.";
            this.lblHeaderSubtitle.Click += new System.EventHandler(this.lblHeaderSubtitle_Click);
            // 
            // panelNav
            // 
            this.panelNav.BackColor = System.Drawing.Color.White;
            this.panelNav.Controls.Add(this.btnDashboard);
            this.panelNav.Controls.Add(this.btnBookings);
            this.panelNav.Controls.Add(this.btnRooms);
            this.panelNav.Controls.Add(this.btnLogout);
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelNav.Location = new System.Drawing.Point(0, 96);
            this.panelNav.Name = "panelNav";
            this.panelNav.Size = new System.Drawing.Size(1184, 56);
            this.panelNav.TabIndex = 1;
            this.panelNav.Visible = false;
            // 
            // btnDashboard
            // 
            this.btnDashboard.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnDashboard.BackColor = System.Drawing.Color.White;
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.btnDashboard.Location = new System.Drawing.Point(337, 10);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(120, 36);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnBookings
            // 
            this.btnBookings.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBookings.BackColor = System.Drawing.Color.White;
            this.btnBookings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookings.FlatAppearance.BorderSize = 0;
            this.btnBookings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBookings.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnBookings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.btnBookings.Location = new System.Drawing.Point(463, 10);
            this.btnBookings.Name = "btnBookings";
            this.btnBookings.Size = new System.Drawing.Size(120, 36);
            this.btnBookings.TabIndex = 1;
            this.btnBookings.Text = "Bookings";
            this.btnBookings.UseVisualStyleBackColor = false;
            this.btnBookings.Click += new System.EventHandler(this.btnBookings_Click);
            // 
            // btnRooms
            // 
            this.btnRooms.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRooms.BackColor = System.Drawing.Color.White;
            this.btnRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRooms.FlatAppearance.BorderSize = 0;
            this.btnRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRooms.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.btnRooms.Location = new System.Drawing.Point(589, 10);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.Size = new System.Drawing.Size(120, 36);
            this.btnRooms.TabIndex = 2;
            this.btnRooms.Text = "Rooms";
            this.btnRooms.UseVisualStyleBackColor = false;
            this.btnRooms.Click += new System.EventHandler(this.btnRooms_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.btnLogout.Location = new System.Drawing.Point(715, 10);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(120, 36);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelContent.Controls.Add(this.panelLogin);
            this.panelContent.Controls.Add(this.panelMain);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 152);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1184, 543);
            this.panelContent.TabIndex = 2;
            // 
            // panelLogin
            // 
            this.panelLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelLogin.Controls.Add(this.panelAuthCard);
            this.panelLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLogin.Location = new System.Drawing.Point(0, 0);
            this.panelLogin.Name = "panelLogin";
            this.panelLogin.Size = new System.Drawing.Size(1184, 543);
            this.panelLogin.TabIndex = 0;
            // 
            // panelAuthCard
            // 
            this.panelAuthCard.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panelAuthCard.BackColor = System.Drawing.Color.White;
            this.panelAuthCard.Controls.Add(this.panelLoginForm);
            this.panelAuthCard.Controls.Add(this.panelSignupForm);
            this.panelAuthCard.Location = new System.Drawing.Point(392, 34);
            this.panelAuthCard.Name = "panelAuthCard";
            this.panelAuthCard.Size = new System.Drawing.Size(400, 430);
            this.panelAuthCard.TabIndex = 0;
            // 
            // panelLoginForm
            // 
            this.panelLoginForm.Controls.Add(this.lblLoginTitle);
            this.panelLoginForm.Controls.Add(this.lblLoginSubtitle);
            this.panelLoginForm.Controls.Add(this.lblUsername);
            this.panelLoginForm.Controls.Add(this.txtUsername);
            this.panelLoginForm.Controls.Add(this.lblPassword);
            this.panelLoginForm.Controls.Add(this.txtPassword);
            this.panelLoginForm.Controls.Add(this.btnLogin);
            this.panelLoginForm.Controls.Add(this.btnShowSignup);
            this.panelLoginForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLoginForm.Location = new System.Drawing.Point(0, 0);
            this.panelLoginForm.Name = "panelLoginForm";
            this.panelLoginForm.Size = new System.Drawing.Size(400, 430);
            this.panelLoginForm.TabIndex = 0;
            // 
            // lblLoginTitle
            // 
            this.lblLoginTitle.AutoSize = true;
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblLoginTitle.Location = new System.Drawing.Point(32, 28);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Size = new System.Drawing.Size(116, 50);
            this.lblLoginTitle.TabIndex = 0;
            this.lblLoginTitle.Text = "Login";
            // 
            // lblLoginSubtitle
            // 
            this.lblLoginSubtitle.AutoSize = true;
            this.lblLoginSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(101)))), ((int)(((byte)(112)))));
            this.lblLoginSubtitle.Location = new System.Drawing.Point(36, 78);
            this.lblLoginSubtitle.Name = "lblLoginSubtitle";
            this.lblLoginSubtitle.Size = new System.Drawing.Size(276, 20);
            this.lblLoginSubtitle.TabIndex = 1;
            this.lblLoginSubtitle.Text = "Access room and booking management.";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsername.Location = new System.Drawing.Point(36, 126);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(78, 20);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Location = new System.Drawing.Point(36, 148);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(328, 27);
            this.txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblPassword.Location = new System.Drawing.Point(36, 190);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(73, 20);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Location = new System.Drawing.Point(36, 212);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(328, 27);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(110)))), ((int)(((byte)(245)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(36, 270);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(328, 42);
            this.btnLogin.TabIndex = 6;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnShowSignup
            // 
            this.btnShowSignup.BackColor = System.Drawing.Color.White;
            this.btnShowSignup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowSignup.FlatAppearance.BorderSize = 0;
            this.btnShowSignup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowSignup.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowSignup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.btnShowSignup.Location = new System.Drawing.Point(36, 326);
            this.btnShowSignup.Name = "btnShowSignup";
            this.btnShowSignup.Size = new System.Drawing.Size(328, 34);
            this.btnShowSignup.TabIndex = 7;
            this.btnShowSignup.Text = "Create a new user";
            this.btnShowSignup.UseVisualStyleBackColor = false;
            this.btnShowSignup.Click += new System.EventHandler(this.btnShowSignup_Click);
            // 
            // panelSignupForm
            // 
            this.panelSignupForm.Controls.Add(this.lblSignupTitle);
            this.panelSignupForm.Controls.Add(this.lblSignupSubtitle);
            this.panelSignupForm.Controls.Add(this.lblSignupUsername);
            this.panelSignupForm.Controls.Add(this.txtSignupUsername);
            this.panelSignupForm.Controls.Add(this.lblSignupPassword);
            this.panelSignupForm.Controls.Add(this.txtSignupPassword);
            this.panelSignupForm.Controls.Add(this.lblSignupConfirm);
            this.panelSignupForm.Controls.Add(this.txtSignupConfirm);
            this.panelSignupForm.Controls.Add(this.btnSignup);
            this.panelSignupForm.Controls.Add(this.btnShowLogin);
            this.panelSignupForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSignupForm.Location = new System.Drawing.Point(0, 0);
            this.panelSignupForm.Name = "panelSignupForm";
            this.panelSignupForm.Size = new System.Drawing.Size(400, 430);
            this.panelSignupForm.TabIndex = 1;
            this.panelSignupForm.Visible = false;
            // 
            // lblSignupTitle
            // 
            this.lblSignupTitle.AutoSize = true;
            this.lblSignupTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblSignupTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblSignupTitle.Location = new System.Drawing.Point(32, 24);
            this.lblSignupTitle.Name = "lblSignupTitle";
            this.lblSignupTitle.Size = new System.Drawing.Size(150, 50);
            this.lblSignupTitle.TabIndex = 0;
            this.lblSignupTitle.Text = "Sign up";
            // 
            // lblSignupSubtitle
            // 
            this.lblSignupSubtitle.AutoSize = true;
            this.lblSignupSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(101)))), ((int)(((byte)(112)))));
            this.lblSignupSubtitle.Location = new System.Drawing.Point(36, 72);
            this.lblSignupSubtitle.Name = "lblSignupSubtitle";
            this.lblSignupSubtitle.Size = new System.Drawing.Size(274, 20);
            this.lblSignupSubtitle.TabIndex = 1;
            this.lblSignupSubtitle.Text = "Create a staff account for this computer.";
            // 
            // lblSignupUsername
            // 
            this.lblSignupUsername.AutoSize = true;
            this.lblSignupUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblSignupUsername.Location = new System.Drawing.Point(36, 108);
            this.lblSignupUsername.Name = "lblSignupUsername";
            this.lblSignupUsername.Size = new System.Drawing.Size(78, 20);
            this.lblSignupUsername.TabIndex = 2;
            this.lblSignupUsername.Text = "Username";
            // 
            // txtSignupUsername
            // 
            this.txtSignupUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSignupUsername.Location = new System.Drawing.Point(36, 130);
            this.txtSignupUsername.Name = "txtSignupUsername";
            this.txtSignupUsername.Size = new System.Drawing.Size(328, 27);
            this.txtSignupUsername.TabIndex = 3;
            // 
            // lblSignupPassword
            // 
            this.lblSignupPassword.AutoSize = true;
            this.lblSignupPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblSignupPassword.Location = new System.Drawing.Point(36, 168);
            this.lblSignupPassword.Name = "lblSignupPassword";
            this.lblSignupPassword.Size = new System.Drawing.Size(73, 20);
            this.lblSignupPassword.TabIndex = 4;
            this.lblSignupPassword.Text = "Password";
            // 
            // txtSignupPassword
            // 
            this.txtSignupPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSignupPassword.Location = new System.Drawing.Point(36, 190);
            this.txtSignupPassword.Name = "txtSignupPassword";
            this.txtSignupPassword.Size = new System.Drawing.Size(328, 27);
            this.txtSignupPassword.TabIndex = 5;
            this.txtSignupPassword.UseSystemPasswordChar = true;
            // 
            // lblSignupConfirm
            // 
            this.lblSignupConfirm.AutoSize = true;
            this.lblSignupConfirm.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblSignupConfirm.Location = new System.Drawing.Point(36, 228);
            this.lblSignupConfirm.Name = "lblSignupConfirm";
            this.lblSignupConfirm.Size = new System.Drawing.Size(132, 20);
            this.lblSignupConfirm.TabIndex = 6;
            this.lblSignupConfirm.Text = "Confirm password";
            // 
            // txtSignupConfirm
            // 
            this.txtSignupConfirm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSignupConfirm.Location = new System.Drawing.Point(36, 250);
            this.txtSignupConfirm.Name = "txtSignupConfirm";
            this.txtSignupConfirm.Size = new System.Drawing.Size(328, 27);
            this.txtSignupConfirm.TabIndex = 7;
            this.txtSignupConfirm.UseSystemPasswordChar = true;
            // 
            // btnSignup
            // 
            this.btnSignup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(110)))), ((int)(((byte)(245)))));
            this.btnSignup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignup.FlatAppearance.BorderSize = 0;
            this.btnSignup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignup.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnSignup.ForeColor = System.Drawing.Color.White;
            this.btnSignup.Location = new System.Drawing.Point(36, 304);
            this.btnSignup.Name = "btnSignup";
            this.btnSignup.Size = new System.Drawing.Size(328, 42);
            this.btnSignup.TabIndex = 8;
            this.btnSignup.Text = "Create Account";
            this.btnSignup.UseVisualStyleBackColor = false;
            this.btnSignup.Click += new System.EventHandler(this.btnSignup_Click);
            // 
            // btnShowLogin
            // 
            this.btnShowLogin.BackColor = System.Drawing.Color.White;
            this.btnShowLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowLogin.FlatAppearance.BorderSize = 0;
            this.btnShowLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.btnShowLogin.Location = new System.Drawing.Point(36, 360);
            this.btnShowLogin.Name = "btnShowLogin";
            this.btnShowLogin.Size = new System.Drawing.Size(328, 34);
            this.btnShowLogin.TabIndex = 9;
            this.btnShowLogin.Text = "Back to login";
            this.btnShowLogin.UseVisualStyleBackColor = false;
            this.btnShowLogin.Click += new System.EventHandler(this.btnShowLogin_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelMain.Controls.Add(this.panelDashboard);
            this.panelMain.Controls.Add(this.panelBookings);
            this.panelMain.Controls.Add(this.panelRooms);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(32, 22, 32, 24);
            this.panelMain.Size = new System.Drawing.Size(1184, 543);
            this.panelMain.TabIndex = 1;
            this.panelMain.Visible = false;
            // 
            // panelDashboard
            // 
            this.panelDashboard.Controls.Add(this.lblDashboardTitle);
            this.panelDashboard.Controls.Add(this.lblDashboardSubtitle);
            this.panelDashboard.Controls.Add(this.panelStatBookingsToday);
            this.panelDashboard.Controls.Add(this.panelStatAvailableRooms);
            this.panelDashboard.Controls.Add(this.panelStatCurrentBookings);
            this.panelDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDashboard.Location = new System.Drawing.Point(32, 22);
            this.panelDashboard.Name = "panelDashboard";
            this.panelDashboard.Size = new System.Drawing.Size(1120, 497);
            this.panelDashboard.TabIndex = 0;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(112, 12);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(205, 50);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Dashboard";
            // 
            // lblDashboardSubtitle
            // 
            this.lblDashboardSubtitle.AutoSize = true;
            this.lblDashboardSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(101)))), ((int)(((byte)(112)))));
            this.lblDashboardSubtitle.Location = new System.Drawing.Point(116, 58);
            this.lblDashboardSubtitle.Name = "lblDashboardSubtitle";
            this.lblDashboardSubtitle.Size = new System.Drawing.Size(410, 20);
            this.lblDashboardSubtitle.TabIndex = 1;
            this.lblDashboardSubtitle.Text = "A quick view of today\'s activity and current room availability.";
            // 
            // panelStatBookingsToday
            // 
            this.panelStatBookingsToday.BackColor = System.Drawing.Color.White;
            this.panelStatBookingsToday.Controls.Add(this.lblBookingsTodayValue);
            this.panelStatBookingsToday.Controls.Add(this.lblBookingsTodayCaption);
            this.panelStatBookingsToday.Location = new System.Drawing.Point(116, 104);
            this.panelStatBookingsToday.Name = "panelStatBookingsToday";
            this.panelStatBookingsToday.Size = new System.Drawing.Size(900, 92);
            this.panelStatBookingsToday.TabIndex = 2;
            // 
            // lblBookingsTodayValue
            // 
            this.lblBookingsTodayValue.AutoSize = true;
            this.lblBookingsTodayValue.Font = new System.Drawing.Font("Segoe UI Semibold", 28F, System.Drawing.FontStyle.Bold);
            this.lblBookingsTodayValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblBookingsTodayValue.Location = new System.Drawing.Point(24, 18);
            this.lblBookingsTodayValue.Name = "lblBookingsTodayValue";
            this.lblBookingsTodayValue.Size = new System.Drawing.Size(53, 62);
            this.lblBookingsTodayValue.TabIndex = 0;
            this.lblBookingsTodayValue.Text = "0";
            // 
            // lblBookingsTodayCaption
            // 
            this.lblBookingsTodayCaption.AutoSize = true;
            this.lblBookingsTodayCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblBookingsTodayCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblBookingsTodayCaption.Location = new System.Drawing.Point(92, 36);
            this.lblBookingsTodayCaption.Name = "lblBookingsTodayCaption";
            this.lblBookingsTodayCaption.Size = new System.Drawing.Size(191, 25);
            this.lblBookingsTodayCaption.TabIndex = 1;
            this.lblBookingsTodayCaption.Text = "Total Bookings Today";
            // 
            // panelStatAvailableRooms
            // 
            this.panelStatAvailableRooms.BackColor = System.Drawing.Color.White;
            this.panelStatAvailableRooms.Controls.Add(this.lblAvailableRoomsValue);
            this.panelStatAvailableRooms.Controls.Add(this.lblAvailableRoomsCaption);
            this.panelStatAvailableRooms.Location = new System.Drawing.Point(116, 216);
            this.panelStatAvailableRooms.Name = "panelStatAvailableRooms";
            this.panelStatAvailableRooms.Size = new System.Drawing.Size(900, 92);
            this.panelStatAvailableRooms.TabIndex = 3;
            // 
            // lblAvailableRoomsValue
            // 
            this.lblAvailableRoomsValue.AutoSize = true;
            this.lblAvailableRoomsValue.Font = new System.Drawing.Font("Segoe UI Semibold", 28F, System.Drawing.FontStyle.Bold);
            this.lblAvailableRoomsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblAvailableRoomsValue.Location = new System.Drawing.Point(24, 18);
            this.lblAvailableRoomsValue.Name = "lblAvailableRoomsValue";
            this.lblAvailableRoomsValue.Size = new System.Drawing.Size(53, 62);
            this.lblAvailableRoomsValue.TabIndex = 0;
            this.lblAvailableRoomsValue.Text = "0";
            // 
            // lblAvailableRoomsCaption
            // 
            this.lblAvailableRoomsCaption.AutoSize = true;
            this.lblAvailableRoomsCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblAvailableRoomsCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblAvailableRoomsCaption.Location = new System.Drawing.Point(92, 36);
            this.lblAvailableRoomsCaption.Name = "lblAvailableRoomsCaption";
            this.lblAvailableRoomsCaption.Size = new System.Drawing.Size(154, 25);
            this.lblAvailableRoomsCaption.TabIndex = 1;
            this.lblAvailableRoomsCaption.Text = "Available Rooms";
            // 
            // panelStatCurrentBookings
            // 
            this.panelStatCurrentBookings.BackColor = System.Drawing.Color.White;
            this.panelStatCurrentBookings.Controls.Add(this.lblCurrentBookingsValue);
            this.panelStatCurrentBookings.Controls.Add(this.lblCurrentBookingsCaption);
            this.panelStatCurrentBookings.Location = new System.Drawing.Point(116, 328);
            this.panelStatCurrentBookings.Name = "panelStatCurrentBookings";
            this.panelStatCurrentBookings.Size = new System.Drawing.Size(900, 92);
            this.panelStatCurrentBookings.TabIndex = 4;
            // 
            // lblCurrentBookingsValue
            // 
            this.lblCurrentBookingsValue.AutoSize = true;
            this.lblCurrentBookingsValue.Font = new System.Drawing.Font("Segoe UI Semibold", 28F, System.Drawing.FontStyle.Bold);
            this.lblCurrentBookingsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblCurrentBookingsValue.Location = new System.Drawing.Point(24, 18);
            this.lblCurrentBookingsValue.Name = "lblCurrentBookingsValue";
            this.lblCurrentBookingsValue.Size = new System.Drawing.Size(53, 62);
            this.lblCurrentBookingsValue.TabIndex = 0;
            this.lblCurrentBookingsValue.Text = "0";
            // 
            // lblCurrentBookingsCaption
            // 
            this.lblCurrentBookingsCaption.AutoSize = true;
            this.lblCurrentBookingsCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblCurrentBookingsCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblCurrentBookingsCaption.Location = new System.Drawing.Point(92, 36);
            this.lblCurrentBookingsCaption.Name = "lblCurrentBookingsCaption";
            this.lblCurrentBookingsCaption.Size = new System.Drawing.Size(160, 25);
            this.lblCurrentBookingsCaption.TabIndex = 1;
            this.lblCurrentBookingsCaption.Text = "Current Bookings";
            // 
            // panelBookings
            // 
            this.panelBookings.Controls.Add(this.lblBookingsTitle);
            this.panelBookings.Controls.Add(this.panelBookingForm);
            this.panelBookings.Controls.Add(this.panelBookingTable);
            this.panelBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBookings.Location = new System.Drawing.Point(32, 22);
            this.panelBookings.Name = "panelBookings";
            this.panelBookings.Size = new System.Drawing.Size(1120, 497);
            this.panelBookings.TabIndex = 1;
            this.panelBookings.Visible = false;
            // 
            // lblBookingsTitle
            // 
            this.lblBookingsTitle.AutoSize = true;
            this.lblBookingsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblBookingsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblBookingsTitle.Location = new System.Drawing.Point(12, 4);
            this.lblBookingsTitle.Name = "lblBookingsTitle";
            this.lblBookingsTitle.Size = new System.Drawing.Size(161, 45);
            this.lblBookingsTitle.TabIndex = 0;
            this.lblBookingsTitle.Text = "Book a Room";
            // 
            // panelBookingForm
            // 
            this.panelBookingForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelBookingForm.BackColor = System.Drawing.Color.White;
            this.panelBookingForm.Controls.Add(this.lblGuestName);
            this.panelBookingForm.Controls.Add(this.txtGuestName);
            this.panelBookingForm.Controls.Add(this.lblRoom);
            this.panelBookingForm.Controls.Add(this.cmbRoom);
            this.panelBookingForm.Controls.Add(this.lblCheckIn);
            this.panelBookingForm.Controls.Add(this.dtpCheckIn);
            this.panelBookingForm.Controls.Add(this.lblCheckOut);
            this.panelBookingForm.Controls.Add(this.dtpCheckOut);
            this.panelBookingForm.Controls.Add(this.btnSaveBooking);
            this.panelBookingForm.Controls.Add(this.lblBookingStatus);
            this.panelBookingForm.Location = new System.Drawing.Point(16, 80);
            this.panelBookingForm.Name = "panelBookingForm";
            this.panelBookingForm.Size = new System.Drawing.Size(420, 400);
            this.panelBookingForm.TabIndex = 1;
            // 
            // lblGuestName
            // 
            this.lblGuestName.AutoSize = true;
            this.lblGuestName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblGuestName.Location = new System.Drawing.Point(24, 24);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(92, 20);
            this.lblGuestName.TabIndex = 0;
            this.lblGuestName.Text = "Guest Name";
            // 
            // txtGuestName
            // 
            this.txtGuestName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGuestName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGuestName.Location = new System.Drawing.Point(24, 46);
            this.txtGuestName.Name = "txtGuestName";
            this.txtGuestName.Size = new System.Drawing.Size(372, 27);
            this.txtGuestName.TabIndex = 1;
            // 
            // lblRoom
            // 
            this.lblRoom.AutoSize = true;
            this.lblRoom.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblRoom.Location = new System.Drawing.Point(24, 84);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(49, 20);
            this.lblRoom.TabIndex = 2;
            this.lblRoom.Text = "Room";
            // 
            // cmbRoom
            // 
            this.cmbRoom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoom.FormattingEnabled = true;
            this.cmbRoom.Location = new System.Drawing.Point(24, 106);
            this.cmbRoom.Name = "cmbRoom";
            this.cmbRoom.Size = new System.Drawing.Size(372, 28);
            this.cmbRoom.TabIndex = 3;
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblCheckIn.Location = new System.Drawing.Point(24, 144);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(68, 20);
            this.lblCheckIn.TabIndex = 4;
            this.lblCheckIn.Text = "Check-in";
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckIn.Location = new System.Drawing.Point(24, 166);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(372, 27);
            this.dtpCheckIn.TabIndex = 5;
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblCheckOut.Location = new System.Drawing.Point(24, 204);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(78, 20);
            this.lblCheckOut.TabIndex = 6;
            this.lblCheckOut.Text = "Check-out";
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckOut.Location = new System.Drawing.Point(24, 226);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(372, 27);
            this.dtpCheckOut.TabIndex = 7;
            // 
            // btnSaveBooking
            // 
            this.btnSaveBooking.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveBooking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(110)))), ((int)(((byte)(245)))));
            this.btnSaveBooking.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveBooking.FlatAppearance.BorderSize = 0;
            this.btnSaveBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveBooking.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveBooking.ForeColor = System.Drawing.Color.White;
            this.btnSaveBooking.Location = new System.Drawing.Point(24, 280);
            this.btnSaveBooking.Name = "btnSaveBooking";
            this.btnSaveBooking.Size = new System.Drawing.Size(372, 42);
            this.btnSaveBooking.TabIndex = 8;
            this.btnSaveBooking.Text = "Confirm Booking";
            this.btnSaveBooking.UseVisualStyleBackColor = false;
            this.btnSaveBooking.Click += new System.EventHandler(this.btnSaveBooking_Click);
            // 
            // lblBookingStatus
            // 
            this.lblBookingStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBookingStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(101)))), ((int)(((byte)(112)))));
            this.lblBookingStatus.Location = new System.Drawing.Point(24, 338);
            this.lblBookingStatus.Name = "lblBookingStatus";
            this.lblBookingStatus.Size = new System.Drawing.Size(372, 56);
            this.lblBookingStatus.TabIndex = 9;
            this.lblBookingStatus.Text = "Bookings appear in the table after confirmation.";
            // 
            // panelBookingTable
            // 
            this.panelBookingTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBookingTable.BackColor = System.Drawing.Color.White;
            this.panelBookingTable.Controls.Add(this.lblCurrentBookingsTitle);
            this.panelBookingTable.Controls.Add(this.dgvBookings);
            this.panelBookingTable.Location = new System.Drawing.Point(456, 80);
            this.panelBookingTable.Name = "panelBookingTable";
            this.panelBookingTable.Size = new System.Drawing.Size(648, 400);
            this.panelBookingTable.TabIndex = 2;
            // 
            // lblCurrentBookingsTitle
            // 
            this.lblCurrentBookingsTitle.AutoSize = true;
            this.lblCurrentBookingsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblCurrentBookingsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblCurrentBookingsTitle.Location = new System.Drawing.Point(18, 14);
            this.lblCurrentBookingsTitle.Name = "lblCurrentBookingsTitle";
            this.lblCurrentBookingsTitle.Size = new System.Drawing.Size(214, 35);
            this.lblCurrentBookingsTitle.TabIndex = 0;
            this.lblCurrentBookingsTitle.Text = "Current Bookings";
            // 
            // dgvBookings
            // 
            this.dgvBookings.AllowUserToAddRows = false;
            this.dgvBookings.AllowUserToDeleteRows = false;
            this.dgvBookings.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBookings.BackgroundColor = System.Drawing.Color.White;
            this.dgvBookings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Location = new System.Drawing.Point(18, 96);
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.RowHeadersVisible = false;
            this.dgvBookings.RowHeadersWidth = 51;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.Size = new System.Drawing.Size(612, 286);
            this.dgvBookings.TabIndex = 1;
            // 
            // panelRooms
            // 
            this.panelRooms.Controls.Add(this.lblRoomsTitle);
            this.panelRooms.Controls.Add(this.lblConnectionStatus);
            this.panelRooms.Controls.Add(this.panelRoomForm);
            this.panelRooms.Controls.Add(this.panelRoomsTable);
            this.panelRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRooms.Location = new System.Drawing.Point(32, 22);
            this.panelRooms.Name = "panelRooms";
            this.panelRooms.Size = new System.Drawing.Size(1120, 497);
            this.panelRooms.TabIndex = 2;
            this.panelRooms.Visible = false;
            // 
            // lblRoomsTitle
            // 
            this.lblRoomsTitle.AutoSize = true;
            this.lblRoomsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.lblRoomsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.lblRoomsTitle.Location = new System.Drawing.Point(12, 4);
            this.lblRoomsTitle.Name = "lblRoomsTitle";
            this.lblRoomsTitle.Size = new System.Drawing.Size(342, 45);
            this.lblRoomsTitle.TabIndex = 0;
            this.lblRoomsTitle.Text = "Room Management";
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.AutoSize = true;
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(101)))), ((int)(((byte)(112)))));
            this.lblConnectionStatus.Location = new System.Drawing.Point(18, 62);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(228, 20);
            this.lblConnectionStatus.TabIndex = 1;
            this.lblConnectionStatus.Text = "Rooms will load when requested.";
            // 
            // panelRoomForm
            // 
            this.panelRoomForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelRoomForm.BackColor = System.Drawing.Color.White;
            this.panelRoomForm.Controls.Add(this.lblRoomNumber);
            this.panelRoomForm.Controls.Add(this.txtRoomNumber);
            this.panelRoomForm.Controls.Add(this.lblRoomType);
            this.panelRoomForm.Controls.Add(this.txtRoomType);
            this.panelRoomForm.Controls.Add(this.lblRoomStatusField);
            this.panelRoomForm.Controls.Add(this.cmbRoomStatus);
            this.panelRoomForm.Controls.Add(this.lblRoomPrice);
            this.panelRoomForm.Controls.Add(this.txtRoomPrice);
            this.panelRoomForm.Controls.Add(this.btnAddRoom);
            this.panelRoomForm.Controls.Add(this.btnUpdateRoom);
            this.panelRoomForm.Controls.Add(this.btnDeleteRoom);
            this.panelRoomForm.Controls.Add(this.btnRefreshRooms);
            this.panelRoomForm.Controls.Add(this.btnClearRoom);
            this.panelRoomForm.Controls.Add(this.lblRoomStatus);
            this.panelRoomForm.Location = new System.Drawing.Point(16, 96);
            this.panelRoomForm.Name = "panelRoomForm";
            this.panelRoomForm.Size = new System.Drawing.Size(320, 384);
            this.panelRoomForm.TabIndex = 2;
            // 
            // lblRoomNumber
            // 
            this.lblRoomNumber.AutoSize = true;
            this.lblRoomNumber.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblRoomNumber.Location = new System.Drawing.Point(20, 18);
            this.lblRoomNumber.Name = "lblRoomNumber";
            this.lblRoomNumber.Size = new System.Drawing.Size(107, 20);
            this.lblRoomNumber.TabIndex = 0;
            this.lblRoomNumber.Text = "Room number";
            // 
            // txtRoomNumber
            // 
            this.txtRoomNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRoomNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRoomNumber.Location = new System.Drawing.Point(20, 40);
            this.txtRoomNumber.Name = "txtRoomNumber";
            this.txtRoomNumber.Size = new System.Drawing.Size(280, 27);
            this.txtRoomNumber.TabIndex = 1;
            // 
            // lblRoomType
            // 
            this.lblRoomType.AutoSize = true;
            this.lblRoomType.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblRoomType.Location = new System.Drawing.Point(20, 76);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Size = new System.Drawing.Size(41, 20);
            this.lblRoomType.TabIndex = 2;
            this.lblRoomType.Text = "Type";
            // 
            // txtRoomType
            // 
            this.txtRoomType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRoomType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRoomType.Location = new System.Drawing.Point(20, 98);
            this.txtRoomType.Name = "txtRoomType";
            this.txtRoomType.Size = new System.Drawing.Size(280, 27);
            this.txtRoomType.TabIndex = 3;
            // 
            // lblRoomStatusField
            // 
            this.lblRoomStatusField.AutoSize = true;
            this.lblRoomStatusField.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblRoomStatusField.Location = new System.Drawing.Point(20, 134);
            this.lblRoomStatusField.Name = "lblRoomStatusField";
            this.lblRoomStatusField.Size = new System.Drawing.Size(50, 20);
            this.lblRoomStatusField.TabIndex = 4;
            this.lblRoomStatusField.Text = "Status";
            // 
            // cmbRoomStatus
            // 
            this.cmbRoomStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbRoomStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomStatus.FormattingEnabled = true;
            this.cmbRoomStatus.Items.AddRange(new object[] {
            "Available",
            "Occupied",
            "Maintenance",
            "Cleaning"});
            this.cmbRoomStatus.Location = new System.Drawing.Point(20, 156);
            this.cmbRoomStatus.Name = "cmbRoomStatus";
            this.cmbRoomStatus.Size = new System.Drawing.Size(280, 28);
            this.cmbRoomStatus.TabIndex = 5;
            // 
            // lblRoomPrice
            // 
            this.lblRoomPrice.AutoSize = true;
            this.lblRoomPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblRoomPrice.Location = new System.Drawing.Point(20, 192);
            this.lblRoomPrice.Name = "lblRoomPrice";
            this.lblRoomPrice.Size = new System.Drawing.Size(43, 20);
            this.lblRoomPrice.TabIndex = 6;
            this.lblRoomPrice.Text = "Price";
            // 
            // txtRoomPrice
            // 
            this.txtRoomPrice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRoomPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRoomPrice.Location = new System.Drawing.Point(20, 214);
            this.txtRoomPrice.Name = "txtRoomPrice";
            this.txtRoomPrice.Size = new System.Drawing.Size(280, 27);
            this.txtRoomPrice.TabIndex = 7;
            // 
            // btnAddRoom
            // 
            this.btnAddRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(110)))), ((int)(((byte)(245)))));
            this.btnAddRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddRoom.FlatAppearance.BorderSize = 0;
            this.btnAddRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRoom.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddRoom.ForeColor = System.Drawing.Color.White;
            this.btnAddRoom.Location = new System.Drawing.Point(20, 256);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(88, 34);
            this.btnAddRoom.TabIndex = 8;
            this.btnAddRoom.Text = "Add";
            this.btnAddRoom.UseVisualStyleBackColor = false;
            this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);
            // 
            // btnUpdateRoom
            // 
            this.btnUpdateRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(110)))), ((int)(((byte)(245)))));
            this.btnUpdateRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateRoom.FlatAppearance.BorderSize = 0;
            this.btnUpdateRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateRoom.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdateRoom.ForeColor = System.Drawing.Color.White;
            this.btnUpdateRoom.Location = new System.Drawing.Point(116, 256);
            this.btnUpdateRoom.Name = "btnUpdateRoom";
            this.btnUpdateRoom.Size = new System.Drawing.Size(88, 34);
            this.btnUpdateRoom.TabIndex = 9;
            this.btnUpdateRoom.Text = "Update";
            this.btnUpdateRoom.UseVisualStyleBackColor = false;
            this.btnUpdateRoom.Click += new System.EventHandler(this.btnUpdateRoom_Click);
            // 
            // btnDeleteRoom
            // 
            this.btnDeleteRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(73)))), ((int)(((byte)(69)))));
            this.btnDeleteRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteRoom.FlatAppearance.BorderSize = 0;
            this.btnDeleteRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteRoom.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteRoom.ForeColor = System.Drawing.Color.White;
            this.btnDeleteRoom.Location = new System.Drawing.Point(212, 256);
            this.btnDeleteRoom.Name = "btnDeleteRoom";
            this.btnDeleteRoom.Size = new System.Drawing.Size(88, 34);
            this.btnDeleteRoom.TabIndex = 10;
            this.btnDeleteRoom.Text = "Delete";
            this.btnDeleteRoom.UseVisualStyleBackColor = false;
            this.btnDeleteRoom.Click += new System.EventHandler(this.btnDeleteRoom_Click);
            // 
            // btnRefreshRooms
            // 
            this.btnRefreshRooms.BackColor = System.Drawing.Color.White;
            this.btnRefreshRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshRooms.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefreshRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.btnRefreshRooms.Location = new System.Drawing.Point(20, 302);
            this.btnRefreshRooms.Name = "btnRefreshRooms";
            this.btnRefreshRooms.Size = new System.Drawing.Size(136, 32);
            this.btnRefreshRooms.TabIndex = 11;
            this.btnRefreshRooms.Text = "Refresh";
            this.btnRefreshRooms.UseVisualStyleBackColor = false;
            this.btnRefreshRooms.Click += new System.EventHandler(this.btnRefreshRooms_Click);
            // 
            // btnClearRoom
            // 
            this.btnClearRoom.BackColor = System.Drawing.Color.White;
            this.btnClearRoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearRoom.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(79)))), ((int)(((byte)(199)))));
            this.btnClearRoom.Location = new System.Drawing.Point(164, 302);
            this.btnClearRoom.Name = "btnClearRoom";
            this.btnClearRoom.Size = new System.Drawing.Size(136, 32);
            this.btnClearRoom.TabIndex = 12;
            this.btnClearRoom.Text = "Clear";
            this.btnClearRoom.UseVisualStyleBackColor = false;
            this.btnClearRoom.Click += new System.EventHandler(this.btnClearRoom_Click);
            // 
            // lblRoomStatus
            // 
            this.lblRoomStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(101)))), ((int)(((byte)(112)))));
            this.lblRoomStatus.Location = new System.Drawing.Point(20, 346);
            this.lblRoomStatus.Name = "lblRoomStatus";
            this.lblRoomStatus.Size = new System.Drawing.Size(280, 36);
            this.lblRoomStatus.TabIndex = 13;
            this.lblRoomStatus.Text = "Select a room to edit it.";
            // 
            // panelRoomsTable
            // 
            this.panelRoomsTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelRoomsTable.BackColor = System.Drawing.Color.White;
            this.panelRoomsTable.Controls.Add(this.dgvRooms);
            this.panelRoomsTable.Location = new System.Drawing.Point(352, 96);
            this.panelRoomsTable.Name = "panelRoomsTable";
            this.panelRoomsTable.Size = new System.Drawing.Size(752, 384);
            this.panelRoomsTable.TabIndex = 3;
            // 
            // dgvRooms
            // 
            this.dgvRooms.AllowUserToAddRows = false;
            this.dgvRooms.AllowUserToDeleteRows = false;
            this.dgvRooms.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRooms.BackgroundColor = System.Drawing.Color.White;
            this.dgvRooms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRooms.Location = new System.Drawing.Point(18, 18);
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.RowHeadersVisible = false;
            this.dgvRooms.RowHeadersWidth = 51;
            this.dgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.Size = new System.Drawing.Size(716, 348);
            this.dgvRooms.TabIndex = 0;
            this.dgvRooms.SelectionChanged += new System.EventHandler(this.dgvRooms_SelectionChanged);
            // 
            // StayLiteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1184, 681);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelNav);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1060, 660);
            this.Name = "StayLiteForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "StayLite Hotel Management System";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelNav.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelLogin.ResumeLayout(false);
            this.panelAuthCard.ResumeLayout(false);
            this.panelLoginForm.ResumeLayout(false);
            this.panelLoginForm.PerformLayout();
            this.panelSignupForm.ResumeLayout(false);
            this.panelSignupForm.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelDashboard.ResumeLayout(false);
            this.panelDashboard.PerformLayout();
            this.panelStatBookingsToday.ResumeLayout(false);
            this.panelStatBookingsToday.PerformLayout();
            this.panelStatAvailableRooms.ResumeLayout(false);
            this.panelStatAvailableRooms.PerformLayout();
            this.panelStatCurrentBookings.ResumeLayout(false);
            this.panelStatCurrentBookings.PerformLayout();
            this.panelBookings.ResumeLayout(false);
            this.panelBookings.PerformLayout();
            this.panelBookingForm.ResumeLayout(false);
            this.panelBookingForm.PerformLayout();
            this.panelBookingTable.ResumeLayout(false);
            this.panelBookingTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.panelRooms.ResumeLayout(false);
            this.panelRooms.PerformLayout();
            this.panelRoomForm.ResumeLayout(false);
            this.panelRoomForm.PerformLayout();
            this.panelRoomsTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
