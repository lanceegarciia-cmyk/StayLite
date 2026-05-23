using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StayLite
{
    public partial class StayLiteForm : Form
    {
        private readonly Color _indigo = Color.FromArgb(79, 70, 229);
        private readonly Color _purple = Color.FromArgb(147, 51, 234);
        private readonly Color _pink = Color.FromArgb(219, 39, 119);
        private readonly Color _slateText = Color.FromArgb(30, 41, 59);
        private readonly Color _mutedText = Color.FromArgb(100, 116, 139);
        private readonly Color _pageBackground = Color.FromArgb(248, 250, 252);
        private readonly Color _cardBorder = Color.FromArgb(226, 232, 240);

        private readonly DatabaseHelper _databaseHelper = new DatabaseHelper();
        private readonly LocalUserStore _userStore = new LocalUserStore();
        private readonly DataTable _bookingTable = new DataTable();
        private DataTable _roomTable;
        private Panel _occupancyCard;
        private Label _occupancyValue;
        private Panel _earningsCard;
        private Label _earningsValue;
        private Label _nightsValueLabel;
        private TextBox _bookingSearchTextBox;
        private ComboBox _bookingStatusFilter;
        private Button _refreshBookingsButton;
        private Button _clearBookingButton;
        private Button _completeBookingButton;
        private TextBox _roomSearchTextBox;
        private ComboBox _roomStatusFilter;
        private bool _isClearingRoomForm;

        public StayLiteForm()
        {
            InitializeComponent();
            ApplyFigmaDesign();
            InitializeTables();
            ShowLogin();
        }

        private void InitializeTables()
        {
            _bookingTable.Columns.Add("Guest", typeof(string));
            _bookingTable.Columns.Add("Room", typeof(string));
            _bookingTable.Columns.Add("Check-in", typeof(string));
            _bookingTable.Columns.Add("Check-out", typeof(string));
            _bookingTable.Columns.Add("Nights", typeof(int));
            _bookingTable.Columns.Add("Total", typeof(decimal));
            _bookingTable.Columns.Add("Status", typeof(string));
            dgvBookings.DataSource = _bookingTable;

            _roomTable = SampleRoomData.CreateRoomsTable();
            dgvRooms.DataSource = _roomTable;
            PopulateRoomSelector(_roomTable);
            UpdateDashboard();

            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            cmbRoomStatus.SelectedIndex = 0;
            UpdateNightsLabel();
        }

        private void ShowLogin()
        {
            panelNav.Visible = false;
            panelHeader.Visible = true;
            panelMain.Visible = false;
            panelLogin.Visible = true;
            panelLoginForm.Visible = true;
            panelSignupForm.Visible = false;
            ResetHeaderText();
            panelLogin.BringToFront();
            CenterAuthCard();
            AcceptButton = btnLogin;
            txtUsername.Focus();
        }

        private void ShowSignup()
        {
            panelLoginForm.Visible = false;
            panelSignupForm.Visible = true;
            CenterAuthCard();
            AcceptButton = btnSignup;
            txtSignupUsername.Focus();
        }

        private void ShowApplication()
        {
            panelHeader.Visible = true;
            panelLogin.Visible = false;
            panelNav.Visible = true;
            panelMain.Visible = true;
            ResetHeaderText();
            AcceptButton = btnSaveBooking;
            ShowPanel(panelDashboard);
        }

        private void ResetHeaderText()
        {
            lblHeaderTitle.Text = "StayLite";
            lblHeaderSubtitle.Text = "Effortless management. Exceptional stays.";
            CenterHeaderText();
        }

        private void ShowPanel(Panel activePanel)
        {
            panelDashboard.Visible = activePanel == panelDashboard;
            panelBookings.Visible = activePanel == panelBookings;
            panelRooms.Visible = activePanel == panelRooms;

            activePanel.BringToFront();
            StyleNavButton(btnDashboard, activePanel == panelDashboard);
            StyleNavButton(btnBookings, activePanel == panelBookings);
            StyleNavButton(btnRooms, activePanel == panelRooms);

            if (activePanel == panelRooms)
            {
                LoadRooms();
            }

            if (activePanel == panelBookings)
            {
                LoadBookings();
            }
        }

        private void StyleNavButton(Button button, bool active)
        {
            button.ForeColor = active ? _indigo : Color.FromArgb(71, 85, 105);
            button.Font = new Font("Segoe UI Semibold", 10F, active ? FontStyle.Bold : FontStyle.Regular);
            button.BackColor = active ? Color.FromArgb(238, 242, 255) : Color.White;
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                       panelHeader.ClientRectangle,
                       _indigo,
                       _pink,
                       135F))
            {
                brush.InterpolationColors = new ColorBlend
                {
                    Positions = new[] { 0F, 0.55F, 1F },
                    Colors = new[] { _indigo, _purple, _pink }
                };

                e.Graphics.FillRectangle(brush, panelHeader.ClientRectangle);
            }
        }

        private void panelLogin_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                       panelLogin.ClientRectangle,
                       _indigo,
                       _pink,
                       135F))
            {
                brush.InterpolationColors = new ColorBlend
                {
                    Positions = new[] { 0F, 0.55F, 1F },
                    Colors = new[] { _indigo, _purple, _pink }
                };

                e.Graphics.FillRectangle(brush, panelLogin.ClientRectangle);
            }
        }

        private void ApplyFigmaDesign()
        {
            BackColor = _pageBackground;
            panelContent.BackColor = _pageBackground;
            panelMain.BackColor = _pageBackground;
            panelDashboard.BackColor = _pageBackground;
            panelBookings.BackColor = _pageBackground;
            panelRooms.BackColor = _pageBackground;
            panelNav.BackColor = Color.FromArgb(252, 253, 255);

            panelLogin.Paint += panelLogin_Paint;
            panelLogin.Resize += (sender, e) => CenterAuthCard();
            panelAuthCard.Resize += (sender, e) => ApplyRoundedCorners(panelAuthCard, 28);
            panelHeader.Resize += (sender, e) => CenterHeaderText();
            panelDashboard.Resize += (sender, e) => LayoutDashboardLikeFigma();
            panelBookingTable.Resize += (sender, e) => LayoutBookingToolbar();
            panelRooms.Resize += (sender, e) => LayoutRoomToolbar();

            lblHeaderTitle.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            lblHeaderSubtitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(224, 231, 255);
            panelHeader.Height = 96;

            lblLoginTitle.Text = "Welcome Back";
            lblLoginTitle.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            lblLoginTitle.ForeColor = _slateText;
            lblLoginSubtitle.Text = "Login to StayLite";
            lblLoginSubtitle.ForeColor = _mutedText;

            lblSignupTitle.Text = "Create Account";
            lblSignupTitle.Font = new Font("Segoe UI Semibold", 26F, FontStyle.Bold);
            lblSignupTitle.ForeColor = _slateText;
            lblSignupSubtitle.Text = "Start managing your hotel with StayLite.";
            lblSignupSubtitle.ForeColor = _mutedText;

            StylePrimaryButton(btnLogin);
            StylePrimaryButton(btnSignup);
            StylePrimaryButton(btnSaveBooking);
            StylePrimaryButton(btnAddRoom);
            StylePrimaryButton(btnUpdateRoom);
            StyleDangerButton(btnDeleteRoom);
            StyleSecondaryButton(btnShowSignup);
            StyleSecondaryButton(btnShowLogin);
            StyleSecondaryButton(btnRefreshRooms);
            StyleSecondaryButton(btnClearRoom);
            StyleSecondaryButton(btnLogout);

            StyleInput(txtUsername);
            StyleInput(txtPassword);
            StyleInput(txtSignupUsername);
            StyleInput(txtSignupPassword);
            StyleInput(txtSignupConfirm);
            StyleInput(txtGuestName);
            StyleInput(txtRoomNumber);
            StyleInput(txtRoomType);
            StyleInput(txtRoomPrice);
            StyleCombo(cmbRoom);
            StyleCombo(cmbRoomStatus);

            ApplyCardStyle(panelAuthCard);
            ApplyCardStyle(panelBookingForm);
            ApplyCardStyle(panelBookingTable);
            ApplyCardStyle(panelRoomForm);
            ApplyCardStyle(panelRoomsTable);
            ApplyCardStyle(panelStatBookingsToday);
            ApplyCardStyle(panelStatAvailableRooms);
            ApplyCardStyle(panelStatCurrentBookings);

            StyleGrid(dgvBookings);
            StyleGrid(dgvRooms);
            StyleHeadings();
            LayoutDashboardLikeFigma();
            AddBookingToolbar();
            AddRoomToolbar();
            CenterAuthCard();
            CenterHeaderText();

            dtpCheckIn.ValueChanged += (sender, e) => BookingDatesChanged();
            dtpCheckOut.ValueChanged += (sender, e) => BookingDatesChanged();
        }

        private void StyleHeadings()
        {
            lblDashboardTitle.Text = "Dashboard";
            lblDashboardTitle.ForeColor = _indigo;
            lblDashboardTitle.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            lblDashboardSubtitle.Text = "Welcome back! Here's what's happening today.";
            lblDashboardSubtitle.ForeColor = _mutedText;

            lblBookingsTitle.Text = "Bookings";
            lblBookingsTitle.ForeColor = _indigo;
            lblBookingsTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblBookingsTitle.Location = new Point(12, 4);

            lblRoomsTitle.ForeColor = _indigo;
            lblRoomsTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblRoomsTitle.Location = new Point(12, 4);
            lblConnectionStatus.Location = new Point(18, 62);
        }

        private void LayoutDashboardLikeFigma()
        {
            int startX = 12;
            int startY = 104;
            int gap = 16;
            int height = 118;
            int availableWidth = Math.Max(0, panelDashboard.ClientSize.Width - (startX * 2));
            int columnCount = availableWidth < 980 ? 3 : 5;
            int width = Math.Max(180, (availableWidth - (gap * (columnCount - 1))) / columnCount);

            panelStatBookingsToday.Location = new Point(startX, startY);
            panelStatBookingsToday.Size = new Size(width, height);
            panelStatAvailableRooms.Location = new Point(startX + width + gap, startY);
            panelStatAvailableRooms.Size = new Size(width, height);
            panelStatCurrentBookings.Location = new Point(startX + (width + gap) * 2, startY);
            panelStatCurrentBookings.Size = new Size(width, height);

            lblBookingsTodayCaption.Text = "Today's Bookings";
            lblAvailableRoomsCaption.Text = "Available Rooms";
            lblCurrentBookingsCaption.Text = "Active Bookings";
            StyleStatLabels(lblBookingsTodayValue, lblBookingsTodayCaption);
            StyleStatLabels(lblAvailableRoomsValue, lblAvailableRoomsCaption);
            StyleStatLabels(lblCurrentBookingsValue, lblCurrentBookingsCaption);

            if (_occupancyCard == null)
            {
                _occupancyCard = new Panel();
                _occupancyValue = new Label();
                Label caption = new Label();

                caption.Text = "Occupancy Rate";
                caption.AutoSize = true;
                caption.Location = new Point(24, 22);
                caption.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                caption.ForeColor = _mutedText;

                _occupancyValue.AutoSize = true;
                _occupancyValue.Location = new Point(24, 52);
                _occupancyValue.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
                _occupancyValue.ForeColor = _slateText;

                _occupancyCard.Controls.Add(caption);
                _occupancyCard.Controls.Add(_occupancyValue);
                panelDashboard.Controls.Add(_occupancyCard);
            }

            if (_earningsCard == null)
            {
                _earningsCard = new Panel();
                _earningsValue = new Label();
                Label caption = new Label();

                caption.Text = "Total Earnings";
                caption.AutoSize = true;
                caption.Location = new Point(24, 22);
                caption.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                caption.ForeColor = _mutedText;

                _earningsValue.AutoSize = true;
                _earningsValue.Location = new Point(24, 52);
                _earningsValue.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
                _earningsValue.ForeColor = _slateText;

                _earningsCard.Controls.Add(caption);
                _earningsCard.Controls.Add(_earningsValue);
                panelDashboard.Controls.Add(_earningsCard);
            }

            int fourthX = startX + (width + gap) * 3;
            int fifthX = startX + (width + gap) * 4;
            int secondRowY = startY + height + gap;

            _occupancyCard.Location = columnCount >= 5 ? new Point(fourthX, startY) : new Point(startX, secondRowY);
            _occupancyCard.Size = new Size(width, height);
            ApplyCardStyle(_occupancyCard);

            _earningsCard.Location = columnCount >= 5 ? new Point(fifthX, startY) : new Point(startX + width + gap, secondRowY);
            _earningsCard.Size = new Size(width, height);
            ApplyCardStyle(_earningsCard);
        }

        private void AddBookingToolbar()
        {
            if (_refreshBookingsButton != null)
            {
                return;
            }

            _bookingSearchTextBox = new TextBox();
            _bookingSearchTextBox.Name = "txtBookingSearch";
            _bookingSearchTextBox.Size = new Size(220, 23);
            _bookingSearchTextBox.TextChanged += (sender, e) => ApplyBookingFilter();
            StyleInput(_bookingSearchTextBox);

            _bookingStatusFilter = new ComboBox();
            _bookingStatusFilter.Name = "cmbBookingStatusFilter";
            _bookingStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            _bookingStatusFilter.Items.AddRange(new object[] { "All", "Confirmed", "Confirmed locally", "Completed" });
            _bookingStatusFilter.SelectedIndex = 0;
            _bookingStatusFilter.Size = new Size(136, 23);
            _bookingStatusFilter.SelectedIndexChanged += (sender, e) => ApplyBookingFilter();
            StyleCombo(_bookingStatusFilter);

            _refreshBookingsButton = new Button();
            _refreshBookingsButton.Name = "btnRefreshBookings";
            _refreshBookingsButton.Text = "Refresh";
            _refreshBookingsButton.Size = new Size(92, 32);
            _refreshBookingsButton.Click += (sender, e) => LoadBookings();
            StyleSecondaryButton(_refreshBookingsButton);

            _clearBookingButton = new Button();
            _clearBookingButton.Name = "btnClearBooking";
            _clearBookingButton.Text = "Clear Fields";
            _clearBookingButton.Size = new Size(112, 32);
            _clearBookingButton.Click += (sender, e) => ClearBookingForm();
            StyleSecondaryButton(_clearBookingButton);

            _completeBookingButton = new Button();
            _completeBookingButton.Name = "btnCompleteBooking";
            _completeBookingButton.Text = "Complete";
            _completeBookingButton.Size = new Size(105, 32);
            _completeBookingButton.Click += (sender, e) => CompleteSelectedBooking();
            StylePrimaryButton(_completeBookingButton);

            _nightsValueLabel = new Label();
            _nightsValueLabel.Name = "lblNightsValue";
            _nightsValueLabel.Location = new Point(24, 254);
            _nightsValueLabel.Size = new Size(372, 20);
            _nightsValueLabel.ForeColor = _mutedText;
            _nightsValueLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);

            panelBookingTable.Controls.Add(_bookingSearchTextBox);
            panelBookingTable.Controls.Add(_bookingStatusFilter);
            panelBookingTable.Controls.Add(_refreshBookingsButton);
            panelBookingTable.Controls.Add(_clearBookingButton);
            panelBookingTable.Controls.Add(_completeBookingButton);
            panelBookingForm.Controls.Add(_nightsValueLabel);
            LayoutBookingToolbar();
        }

        private void AddRoomToolbar()
        {
            if (_roomSearchTextBox != null)
            {
                return;
            }

            _roomSearchTextBox = new TextBox();
            _roomSearchTextBox.Name = "txtRoomSearch";
            _roomSearchTextBox.Size = new Size(220, 23);
            _roomSearchTextBox.TextChanged += (sender, e) => ApplyRoomFilter();
            StyleInput(_roomSearchTextBox);

            _roomStatusFilter = new ComboBox();
            _roomStatusFilter.Name = "cmbRoomStatusFilter";
            _roomStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            _roomStatusFilter.Items.AddRange(new object[] { "All", "Available", "Occupied", "Maintenance", "Cleaning" });
            _roomStatusFilter.SelectedIndex = 0;
            _roomStatusFilter.Size = new Size(150, 23);
            _roomStatusFilter.SelectedIndexChanged += (sender, e) => ApplyRoomFilter();
            StyleCombo(_roomStatusFilter);

            panelRooms.Controls.Add(_roomSearchTextBox);
            panelRooms.Controls.Add(_roomStatusFilter);
            LayoutRoomToolbar();
        }

        private void CenterHeaderText()
        {
            if (lblHeaderTitle == null || lblHeaderSubtitle == null)
            {
                return;
            }

            lblHeaderTitle.Location = new Point(
                Math.Max(0, (panelHeader.ClientSize.Width - lblHeaderTitle.Width) / 2),
                8);
            lblHeaderSubtitle.Location = new Point(
                Math.Max(0, (panelHeader.ClientSize.Width - lblHeaderSubtitle.Width) / 2),
                64);
        }

        private void LayoutBookingToolbar()
        {
            if (_completeBookingButton == null)
            {
                return;
            }

            int gap = 8;
            int left = 18;
            int y = 54;
            int availableWidth = Math.Max(0, panelBookingTable.ClientSize.Width - 36);
            int fixedWidth = _bookingStatusFilter.Width + _completeBookingButton.Width +
                             _refreshBookingsButton.Width + _clearBookingButton.Width + (gap * 4);
            int searchWidth = Math.Max(120, availableWidth - fixedWidth);

            _bookingSearchTextBox.Location = new Point(left, y + 4);
            _bookingSearchTextBox.Size = new Size(searchWidth, _bookingSearchTextBox.Height);
            _bookingStatusFilter.Location = new Point(_bookingSearchTextBox.Right + gap, y + 4);
            _completeBookingButton.Location = new Point(_bookingStatusFilter.Right + gap, y);
            _refreshBookingsButton.Location = new Point(_completeBookingButton.Right + gap, y);
            _clearBookingButton.Location = new Point(_refreshBookingsButton.Right + gap, y);
        }

        private void LayoutRoomToolbar()
        {
            if (_roomStatusFilter == null)
            {
                return;
            }

            int gap = 10;
            int right = panelRooms.ClientSize.Width - 16;
            int y = 62;
            _roomStatusFilter.Location = new Point(right - _roomStatusFilter.Width, y);

            int searchLeft = Math.Max(lblRoomsTitle.Right + 24, _roomStatusFilter.Left - gap - 220);
            int searchWidth = Math.Max(160, _roomStatusFilter.Left - gap - searchLeft);
            _roomSearchTextBox.Location = new Point(searchLeft, y);
            _roomSearchTextBox.Size = new Size(searchWidth, _roomSearchTextBox.Height);
        }

        private void StyleStatLabels(Label valueLabel, Label captionLabel)
        {
            captionLabel.Location = new Point(24, 22);
            captionLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            captionLabel.ForeColor = _mutedText;

            valueLabel.Location = new Point(24, 50);
            valueLabel.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold);
            valueLabel.ForeColor = _slateText;
        }

        private void StylePrimaryButton(Button button)
        {
            button.BackColor = _indigo;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Region = CreateRoundedRegion(button.ClientRectangle, 12);
            button.Resize += (sender, e) => button.Region = CreateRoundedRegion(button.ClientRectangle, 12);
        }

        private void StyleSecondaryButton(Button button)
        {
            button.BackColor = Color.White;
            button.ForeColor = _indigo;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = _cardBorder;
            button.FlatAppearance.BorderSize = 1;
            button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Region = CreateRoundedRegion(button.ClientRectangle, 12);
            button.Resize += (sender, e) => button.Region = CreateRoundedRegion(button.ClientRectangle, 12);
        }

        private void StyleDangerButton(Button button)
        {
            button.BackColor = Color.FromArgb(239, 68, 68);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Region = CreateRoundedRegion(button.ClientRectangle, 12);
            button.Resize += (sender, e) => button.Region = CreateRoundedRegion(button.ClientRectangle, 12);
        }

        private void StyleInput(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
            textBox.ForeColor = _slateText;
            textBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        private void StyleCombo(ComboBox comboBox)
        {
            comboBox.BackColor = Color.White;
            comboBox.ForeColor = _slateText;
            comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = _slateText;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = _slateText;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 255);
            grid.DefaultCellStyle.SelectionForeColor = _slateText;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 34;
            grid.DataBindingComplete -= Grid_DataBindingComplete;
            grid.DataBindingComplete += Grid_DataBindingComplete;
        }

        private void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        private void ApplyCardStyle(Panel panel)
        {
            panel.BackColor = Color.White;
            panel.Paint -= CardPanel_Paint;
            panel.Paint += CardPanel_Paint;
            ApplyRoundedCorners(panel, 18);
            panel.Resize += (sender, e) => ApplyRoundedCorners(panel, 18);
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = CreateRoundedPath(new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), 18))
            using (Pen border = new Pen(_cardBorder, 1))
            {
                e.Graphics.DrawPath(border, path);
            }
        }

        private void ApplyRoundedCorners(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            control.Region = CreateRoundedRegion(control.ClientRectangle, radius);
        }

        private Region CreateRoundedRegion(Rectangle rectangle, int radius)
        {
            return new Region(CreateRoundedPath(rectangle, radius));
        }

        private GraphicsPath CreateRoundedPath(Rectangle rectangle, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rectangle.Left, rectangle.Top, diameter, diameter, 180, 90);
            path.AddArc(rectangle.Right - diameter, rectangle.Top, diameter, diameter, 270, 90);
            path.AddArc(rectangle.Right - diameter, rectangle.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rectangle.Left, rectangle.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        private void CenterAuthCard()
        {
            int x = Math.Max(16, (panelLogin.ClientSize.Width - panelAuthCard.Width) / 2);
            int y = Math.Max(16, (panelLogin.ClientSize.Height - panelAuthCard.Height) / 2);
            panelAuthCard.Location = new Point(x, y);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter both username and password.", "Login required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_userStore.HasUsers)
            {
                _userStore.CreateUser(username, txtPassword.Text);
                MessageBox.Show("First user created. You are now signed in.", "StayLite",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowApplication();
                return;
            }

            if (!_userStore.ValidateUser(username, txtPassword.Text))
            {
                MessageBox.Show("The username or password is incorrect.", "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowApplication();
        }

        private void btnShowSignup_Click(object sender, EventArgs e)
        {
            ShowSignup();
        }

        private void btnShowLogin_Click(object sender, EventArgs e)
        {
            ShowLogin();
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            string username = txtSignupUsername.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter a username.", "Sign up",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtSignupPassword.Text.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters.", "Sign up",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtSignupPassword.Text != txtSignupConfirm.Text)
            {
                MessageBox.Show("The passwords do not match.", "Sign up",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_userStore.CreateUser(username, txtSignupPassword.Text))
            {
                MessageBox.Show("That username already exists.", "Sign up",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Account created. Please log in.", "StayLite",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtUsername.Text = username;
            txtPassword.Clear();
            txtSignupUsername.Clear();
            txtSignupPassword.Clear();
            txtSignupConfirm.Clear();
            ShowLogin();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPanel(panelDashboard);
        }

        private void btnBookings_Click(object sender, EventArgs e)
        {
            ShowPanel(panelBookings);
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            ShowPanel(panelRooms);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            txtPassword.Clear();
            ShowLogin();
        }

        private void btnSaveBooking_Click(object sender, EventArgs e)
        {
            if (!TryBuildBooking(out Booking booking, out string roomDisplay))
            {
                return;
            }

            bool savedToDatabase = true;
            string status = "Confirmed";

            if (HasLocalBookingOverlap(booking.RoomNumber, booking.CheckIn, booking.CheckOut))
            {
                MessageBox.Show("That room already has a booking during those dates.", "Booking overlap",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_databaseHelper.HasOverlappingBooking(booking.RoomNumber, booking.CheckIn, booking.CheckOut))
                {
                    MessageBox.Show("That room already has a booking during those dates.", "Booking overlap",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _databaseHelper.SaveBooking(booking);
                _databaseHelper.UpdateRoomStatus(booking.RoomNumber, "Occupied");
            }
            catch (Exception ex)
            {
                savedToDatabase = false;
                status = "Confirmed locally";
                lblBookingStatus.Text = "Saved locally. Database message: " + ex.Message;
                lblBookingStatus.ForeColor = Color.FromArgb(182, 73, 69);
            }

            _bookingTable.Rows.Add(
                booking.GuestName,
                roomDisplay,
                booking.CheckIn.ToShortDateString(),
                booking.CheckOut.ToShortDateString(),
                booking.Nights,
                booking.TotalPrice,
                status);

            MarkRoomOccupied(booking.RoomNumber);
            ClearBookingForm();

            if (savedToDatabase)
            {
                LoadRooms();
            }
            else
            {
                UpdateDashboard();
            }

            if (status == "Confirmed")
            {
                lblBookingStatus.Text = "Booking confirmed.";
                lblBookingStatus.ForeColor = Color.FromArgb(76, 110, 245);
            }

            MessageBox.Show("Booking saved.", "StayLite",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool TryBuildBooking(out Booking booking, out string roomDisplay)
        {
            booking = null;
            roomDisplay = string.Empty;

            if (string.IsNullOrWhiteSpace(txtGuestName.Text))
            {
                MessageBox.Show("Please enter the guest name.", "Missing guest name",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGuestName.Focus();
                return false;
            }

            if (cmbRoom.SelectedItem == null)
            {
                MessageBox.Show("Please select a room.", "Missing room",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRoom.Focus();
                return false;
            }

            RoomOption selectedRoom = (RoomOption)cmbRoom.SelectedItem;

            if (dtpCheckOut.Value.Date <= dtpCheckIn.Value.Date)
            {
                MessageBox.Show("Check-out must be after check-in.", "Invalid dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpCheckOut.Focus();
                return false;
            }

            roomDisplay = selectedRoom.ToString();
            booking = new Booking
            {
                GuestName = txtGuestName.Text.Trim(),
                RoomNumber = selectedRoom.RoomNumber,
                CheckIn = dtpCheckIn.Value.Date,
                CheckOut = dtpCheckOut.Value.Date,
                TotalPrice = selectedRoom.Price * (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days,
                Status = "Confirmed"
            };

            return true;
        }

        private void ClearBookingForm()
        {
            txtGuestName.Clear();
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            if (cmbRoom.Items.Count > 0)
            {
                cmbRoom.SelectedIndex = 0;
            }

            UpdateNightsLabel();
            lblBookingStatus.Text = "Bookings appear in the table after confirmation.";
            lblBookingStatus.ForeColor = _mutedText;
        }

        private void LoadBookings()
        {
            try
            {
                DataTable databaseBookings = _databaseHelper.GetBookings();
                _bookingTable.Rows.Clear();

                foreach (DataRow row in databaseBookings.Rows)
                {
                    DateTime checkIn = Convert.ToDateTime(row["check_in"]);
                    DateTime checkOut = Convert.ToDateTime(row["check_out"]);
                    int roomNumber = Convert.ToInt32(row["room_number"]);
                    int nights = row.Table.Columns.Contains("nights") && row["nights"] != DBNull.Value
                        ? Convert.ToInt32(row["nights"])
                        : (checkOut.Date - checkIn.Date).Days;
                    decimal totalPrice = row.Table.Columns.Contains("total_price") && row["total_price"] != DBNull.Value
                        ? Convert.ToDecimal(row["total_price"])
                        : 0m;
                    string bookingStatus = row.Table.Columns.Contains("status") && row["status"] != DBNull.Value
                        ? Convert.ToString(row["status"])
                        : "Confirmed";

                    _bookingTable.Rows.Add(
                        Convert.ToString(row["guest_name"]),
                        roomNumber.ToString(),
                        checkIn.ToShortDateString(),
                        checkOut.ToShortDateString(),
                        nights,
                        totalPrice,
                        bookingStatus);
                }

                lblBookingStatus.Text = "Bookings loaded from database.";
                lblBookingStatus.ForeColor = _indigo;
            }
            catch (Exception ex)
            {
                lblBookingStatus.Text = "Showing local bookings. " + ex.Message;
                lblBookingStatus.ForeColor = Color.FromArgb(182, 73, 69);
            }

            ApplyBookingFilter();
            UpdateDashboard();
        }

        private void ApplyBookingFilter()
        {
            if (_bookingTable == null)
            {
                return;
            }

            string searchText = _bookingSearchTextBox == null ? string.Empty : _bookingSearchTextBox.Text.Trim();
            string status = _bookingStatusFilter == null ? "All" : Convert.ToString(_bookingStatusFilter.SelectedItem);
            string safeSearchText = searchText.Replace("'", "''");

            string filter = string.Empty;

            if (!string.IsNullOrWhiteSpace(safeSearchText))
            {
                filter = string.Format(
                    "Convert([Guest], 'System.String') LIKE '%{0}%' OR Convert([Room], 'System.String') LIKE '%{0}%'",
                    safeSearchText);
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                string statusFilter = string.Format("[Status] = '{0}'", status.Replace("'", "''"));
                filter = string.IsNullOrWhiteSpace(filter) ? statusFilter : "(" + filter + ") AND " + statusFilter;
            }

            DataView view = _bookingTable.DefaultView;
            view.RowFilter = filter;
            dgvBookings.DataSource = view;
        }

        private bool HasLocalBookingOverlap(int roomNumber, DateTime checkIn, DateTime checkOut)
        {
            foreach (DataRow row in _bookingTable.Rows)
            {
                string rowStatus = Convert.ToString(row["Status"]);
                if (rowStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!TryParseRoomNumber(Convert.ToString(row["Room"]), out int existingRoomNumber) ||
                    existingRoomNumber != roomNumber)
                {
                    continue;
                }

                if (!DateTime.TryParse(Convert.ToString(row["Check-in"]), out DateTime existingCheckIn) ||
                    !DateTime.TryParse(Convert.ToString(row["Check-out"]), out DateTime existingCheckOut))
                {
                    continue;
                }

                if (existingCheckIn.Date < checkOut.Date && existingCheckOut.Date > checkIn.Date)
                {
                    return true;
                }
            }

            return false;
        }

        private bool TryParseRoomNumber(string roomText, out int roomNumber)
        {
            roomNumber = 0;

            if (string.IsNullOrWhiteSpace(roomText))
            {
                return false;
            }

            string roomNumberText = roomText.Split('-')[0].Trim();
            return int.TryParse(roomNumberText, out roomNumber);
        }

        private void UpdateNightsLabel()
        {
            if (_nightsValueLabel == null)
            {
                return;
            }

            int nights = (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days;
            _nightsValueLabel.Text = nights > 0
                ? "Nights stayed: " + nights
                : "Nights stayed: choose valid dates";
        }

        private void BookingDatesChanged()
        {
            UpdateNightsLabel();

            if (_roomTable != null)
            {
                PopulateRoomSelector(_roomTable);
            }
        }

        private void LoadRooms()
        {
            try
            {
                _roomTable = _databaseHelper.GetRooms();
                lblConnectionStatus.Text = "Rooms loaded from database.";
                lblConnectionStatus.ForeColor = Color.FromArgb(76, 110, 245);
            }
            catch (Exception ex)
            {
                if (_roomTable == null || _roomTable.Rows.Count == 0)
                {
                    _roomTable = SampleRoomData.CreateRoomsTable();
                }

                lblConnectionStatus.Text = "Showing sample rooms. " + ex.Message;
                lblConnectionStatus.ForeColor = Color.FromArgb(182, 73, 69);
            }

            dgvRooms.DataSource = _roomTable;
            ApplyRoomFilter();
            PopulateRoomSelector(_roomTable);
            UpdateDashboard();
        }

        private void ApplyRoomFilter()
        {
            if (_roomTable == null)
            {
                return;
            }

            string searchText = _roomSearchTextBox == null ? string.Empty : _roomSearchTextBox.Text.Trim();
            string status = _roomStatusFilter == null ? "All" : Convert.ToString(_roomStatusFilter.SelectedItem);
            string safeSearchText = searchText.Replace("'", "''");

            string filter = string.Empty;

            if (!string.IsNullOrWhiteSpace(safeSearchText))
            {
                filter = string.Format(
                    "Convert([room_number], 'System.String') LIKE '%{0}%' OR [type] LIKE '%{0}%'",
                    safeSearchText);
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "All")
            {
                string statusFilter = string.Format("[status] = '{0}'", status.Replace("'", "''"));
                filter = string.IsNullOrWhiteSpace(filter) ? statusFilter : "(" + filter + ") AND " + statusFilter;
            }

            DataView view = _roomTable.DefaultView;
            view.RowFilter = filter;
            dgvRooms.DataSource = view;
        }

        private void PopulateRoomSelector(DataTable rooms)
        {
            cmbRoom.Items.Clear();

            foreach (DataRow row in rooms.Rows)
            {
                int roomNumber = Convert.ToInt32(row["room_number"]);
                string type = Convert.ToString(row["type"]);
                string status = Convert.ToString(row["status"]);
                decimal price = Convert.ToDecimal(row["price"]);
                bool hasLocalOverlap = dtpCheckOut.Value.Date > dtpCheckIn.Value.Date &&
                                       HasLocalBookingOverlap(roomNumber, dtpCheckIn.Value.Date, dtpCheckOut.Value.Date);

                if (status.Equals("Available", StringComparison.OrdinalIgnoreCase) && !hasLocalOverlap)
                {
                    cmbRoom.Items.Add(new RoomOption(roomNumber, type, price));
                }
            }

            if (cmbRoom.Items.Count > 0)
            {
                cmbRoom.SelectedIndex = 0;
            }
        }

        private void MarkRoomOccupied(int roomNumber)
        {
            foreach (DataRow row in _roomTable.Rows)
            {
                if (Convert.ToInt32(row["room_number"]) == roomNumber)
                {
                    row["status"] = "Occupied";
                    break;
                }
            }

            PopulateRoomSelector(_roomTable);
        }

        private void MarkRoomAvailable(int roomNumber)
        {
            if (_roomTable == null)
            {
                return;
            }

            foreach (DataRow row in _roomTable.Rows)
            {
                if (Convert.ToInt32(row["room_number"]) == roomNumber)
                {
                    row["status"] = "Available";
                    break;
                }
            }

            PopulateRoomSelector(_roomTable);
        }

        private void CompleteSelectedBooking()
        {
            if (dgvBookings.CurrentRow == null || dgvBookings.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Select a booking to complete.", "Complete booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView rowView = dgvBookings.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
            {
                return;
            }

            DataRow row = rowView.Row;
            string currentStatus = Convert.ToString(row["Status"]);
            if (currentStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This booking is already completed.", "Complete booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryParseRoomNumber(Convert.ToString(row["Room"]), out int roomNumber) ||
                !DateTime.TryParse(Convert.ToString(row["Check-in"]), out DateTime checkIn) ||
                !DateTime.TryParse(Convert.ToString(row["Check-out"]), out DateTime checkOut))
            {
                MessageBox.Show("The selected booking could not be read.", "Complete booking",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Complete this booking and make room " + roomNumber + " available?",
                "Complete booking",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (!currentStatus.Equals("Confirmed locally", StringComparison.OrdinalIgnoreCase))
                {
                    _databaseHelper.CompleteBooking(
                        roomNumber,
                        Convert.ToString(row["Guest"]),
                        checkIn,
                        checkOut);
                    _databaseHelper.UpdateRoomStatus(roomNumber, "Available");
                }

                row["Status"] = "Completed";
                MarkRoomAvailable(roomNumber);
                ApplyBookingFilter();
                UpdateDashboard();
                MessageBox.Show("Booking completed. The room is now available.", "StayLite",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblBookingStatus.Text = ex.Message;
                lblBookingStatus.ForeColor = Color.FromArgb(182, 73, 69);
            }
        }

        private void dgvRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (_isClearingRoomForm)
            {
                return;
            }

            if (dgvRooms.CurrentRow == null || dgvRooms.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            DataRowView row = dgvRooms.CurrentRow.DataBoundItem as DataRowView;
            if (row == null)
            {
                return;
            }

            txtRoomNumber.Text = Convert.ToString(row["room_number"]);
            txtRoomType.Text = Convert.ToString(row["type"]);
            cmbRoomStatus.Text = Convert.ToString(row["status"]);
            txtRoomPrice.Text = Convert.ToString(row["price"]);
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            if (!TryBuildRoom(out Room room))
            {
                return;
            }

            try
            {
                _databaseHelper.AddRoom(room);
                lblRoomStatus.Text = "Room added.";
                lblRoomStatus.ForeColor = Color.FromArgb(76, 110, 245);
                ClearRoomForm();
                LoadRooms();
                MessageBox.Show("Room added successfully.", "StayLite",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblRoomStatus.Text = ex.Message;
                lblRoomStatus.ForeColor = Color.FromArgb(182, 73, 69);
            }
        }

        private void btnUpdateRoom_Click(object sender, EventArgs e)
        {
            if (!TryBuildRoom(out Room room))
            {
                return;
            }

            try
            {
                bool updated = _databaseHelper.UpdateRoom(room);

                if (!updated)
                {
                    lblRoomStatus.Text = "Room number was not found.";
                    lblRoomStatus.ForeColor = Color.FromArgb(182, 73, 69);
                    return;
                }

                lblRoomStatus.Text = "Room updated.";
                lblRoomStatus.ForeColor = Color.FromArgb(76, 110, 245);
                ClearRoomForm();
                LoadRooms();
                MessageBox.Show("Room updated successfully.", "StayLite",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblRoomStatus.Text = ex.Message;
                lblRoomStatus.ForeColor = Color.FromArgb(182, 73, 69);
            }
        }

        private void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRoomNumber.Text, out int roomNumber))
            {
                MessageBox.Show("Select or enter a valid room number.", "Delete room",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete room " + roomNumber + "?",
                "Delete room",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool deleted = _databaseHelper.DeleteRoom(roomNumber);

                if (!deleted)
                {
                    lblRoomStatus.Text = "Room number was not found.";
                    lblRoomStatus.ForeColor = Color.FromArgb(182, 73, 69);
                    return;
                }

                lblRoomStatus.Text = "Room deleted.";
                lblRoomStatus.ForeColor = Color.FromArgb(76, 110, 245);
                ClearRoomForm();
                LoadRooms();
                MessageBox.Show("Room deleted successfully.", "StayLite",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblRoomStatus.Text = ex.Message;
                lblRoomStatus.ForeColor = Color.FromArgb(182, 73, 69);
            }
        }

        private void btnRefreshRooms_Click(object sender, EventArgs e)
        {
            LoadRooms();
        }

        private void btnClearRoom_Click(object sender, EventArgs e)
        {
            ClearRoomForm();
        }

        private bool TryBuildRoom(out Room room)
        {
            room = null;

            if (!int.TryParse(txtRoomNumber.Text, out int roomNumber) || roomNumber <= 0)
            {
                MessageBox.Show("Please enter a valid room number.", "Room details",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoomNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRoomType.Text))
            {
                MessageBox.Show("Please enter the room type.", "Room details",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoomType.Focus();
                return false;
            }

            if (cmbRoomStatus.SelectedItem == null)
            {
                MessageBox.Show("Please choose a room status.", "Room details",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRoomStatus.Focus();
                return false;
            }

            if (!decimal.TryParse(txtRoomPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid room price.", "Room details",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRoomPrice.Focus();
                return false;
            }

            room = new Room
            {
                RoomNumber = roomNumber,
                Type = txtRoomType.Text.Trim(),
                Status = cmbRoomStatus.Text,
                Price = price
            };

            return true;
        }

        private void ClearRoomForm()
        {
            _isClearingRoomForm = true;

            try
            {
                txtRoomNumber.Clear();
                txtRoomType.Clear();
                txtRoomPrice.Clear();

                if (cmbRoomStatus.Items.Count > 0)
                {
                    cmbRoomStatus.SelectedIndex = 0;
                }

                dgvRooms.ClearSelection();
                dgvRooms.CurrentCell = null;
            }
            finally
            {
                _isClearingRoomForm = false;
            }
        }

        private void UpdateDashboard()
        {
            int bookingsToday = 0;
            int activeBookings = 0;
            decimal totalEarnings = 0m;

            foreach (DataRow row in _bookingTable.Rows)
            {
                if (DateTime.TryParse(Convert.ToString(row["Check-in"]), out DateTime checkIn) &&
                    checkIn.Date == DateTime.Today)
                {
                    bookingsToday++;
                }

                string bookingStatus = Convert.ToString(row["Status"]);
                if (!bookingStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                {
                    activeBookings++;
                }

                if (bookingStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase) &&
                    row["Total"] != DBNull.Value)
                {
                    totalEarnings += Convert.ToDecimal(row["Total"]);
                }
            }

            int availableRooms = 0;
            int occupiedRooms = 0;
            if (_roomTable != null)
            {
                foreach (DataRow row in _roomTable.Rows)
                {
                    string status = Convert.ToString(row["status"]);

                    if (status.Equals("Available", StringComparison.OrdinalIgnoreCase))
                    {
                        availableRooms++;
                    }

                    if (status.Equals("Occupied", StringComparison.OrdinalIgnoreCase))
                    {
                        occupiedRooms++;
                    }
                }
            }

            lblBookingsTodayValue.Text = bookingsToday.ToString();
            lblAvailableRoomsValue.Text = availableRooms.ToString();
            lblCurrentBookingsValue.Text = activeBookings.ToString();

            if (_occupancyValue != null)
            {
                int totalRooms = _roomTable == null ? 0 : _roomTable.Rows.Count;
                int occupancyRate = totalRooms == 0 ? 0 : (int)Math.Round((occupiedRooms * 100.0) / totalRooms);
                _occupancyValue.Text = occupancyRate + "%";
            }

            if (_earningsValue != null)
            {
                _earningsValue.Text = "PHP " + totalEarnings.ToString("N0");
            }
        }

        private void lblHeaderSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}
