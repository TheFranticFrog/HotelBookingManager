namespace HotelBookingManager;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    //declare BookingManager object
    private readonly BookingManager manager = new();

    //Event sender method
    private void btnBook_Click(object sender, EventArgs e) => BookRoom();
    private void btnCancel_Click(object sender, EventArgs e) => CancelBooking();
    private void btnView_Click(object sender, EventArgs e) => RefreshList();
    private void btnExit_Click(object sender, EventArgs e) => Close();


    //void to book a hotel room
    private void BookRoom()
    {
        try
        {
            var room = txtRoom.Text.Trim();
            var guest = txtGuest.Text.Trim();
            var c_in = dtIn.Value;
            var c_out = dtOut.Value;

            //validate that guest and room number are not empty
            if (string.IsNullOrWhiteSpace(room) || string.IsNullOrWhiteSpace(guest))
                throw new ArgumentException("We refuse to book an empty room.");
            //validate that checkout is after checkin
            if (c_out <= c_in)
                throw new ArgumentException("Check in must be before check out.");

            //create booking and add said booking
            var b = new Booking(room, guest, c_in, c_out);
            manager.Add(b);

            //call helpers
            RefreshList();
            ClearInputs();
            SetStatus($"Room {room} booked for {guest}.", success: true);

        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            SetStatus(ex.Message, success: false);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            SetStatus(ex.Message, success: false);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unknown Error.\nWhat have you done???\n", ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("?????????", success: false);
        }
    }











    //void to cancel booking
    private void CancelBooking()
    {
        //getinfo
        var room = txtRoom.Text.Trim();
        var guest = txtGuest.Text.Trim();

        //reject empty
        if (string.IsNullOrWhiteSpace(room) || string.IsNullOrWhiteSpace(guest))
        {
            MessageBox.Show("Enter both room and guest to cancel.", "Cancel booking", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        //attempt to cancel a reservation
        var ok = manager.Cancel(room, guest);
        if (ok)
        {
            RefreshList();
            ClearInputs();
            SetStatus($"Cancelled booking for {guest} in room {room}.", success: true);
        }
        else
        {
            MessageBox.Show("No matching booking found.", "Cancel Booking", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SetStatus("No matching booking found.", success: false);
        }
    }



    //method to refresh bookings list view
    private void RefreshList()
    {
        lvBookings.BeginUpdate();
        lvBookings.Items.Clear();

        foreach (var b in manager.All())
        {
            var item = new ListViewItem(new[]
                {
                    b.RoomNumber,
                    b.CheckIn.ToString("yyyy-MM-dd HH:mm"),
                    b.CheckOut.ToString("yyyy-MM-dd HH:mm"),
                    b.GuestName
                });
            lvBookings.Items.Add(item);
        }
        lvBookings.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
        lvBookings.EndUpdate();
        SetStatus($"Loaded {lvBookings.Items.Count} booking(s).", success: true);
    }

    //void to load selected
    private void LoadSelectionIntoInputs()
    {
        if (lvBookings.SelectedItems.Count == 0) return;
        var sel = lvBookings.SelectedItems[0];
        txtRoom.Text = sel.SubItems[0].Text;
        dtIn.Value = DateTime.Parse(sel.SubItems[1].Text);
        dtOut.Value = DateTime.Parse(sel.SubItems[2].Text);
        txtGuest.Text = sel.SubItems[3].Text;
        SetStatus("Loaded selection into inputs.", success: true);
    }

    //void to update the status label
    private void SetStatus(string message, bool success)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = success ? Color.FromArgb(24, 128, 26) : Color.FromArgb(176, 32, 32);
    }
    
    //void to clear all inputs
    private void ClearInputs()
    {
        txtGuest.Clear();
        txtRoom.Clear();
        txtGuest.Focus();
    }
    
    







    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblWelcomeLabel = new Label();
        lblGuestName = new Label();
        lblRoomNumber = new Label();
        lblCheckIn = new Label();
        lblCheckOut = new Label();
        txtGuest = new TextBox();
        txtRoom = new TextBox();
        dtIn = new DateTimePicker();
        dtOut = new DateTimePicker();
        btnBook = new Button();
        btnCancel = new Button();
        btnView = new Button();
        btnExit = new Button();
        lblStatus = new Label();
        lvBookings = new ListView();
        Room = new ColumnHeader();
        Check_In = new ColumnHeader();
        Check_Out = new ColumnHeader();
        Guest = new ColumnHeader();
        SuspendLayout();
        // 
        // lblWelcomeLabel
        // 
        lblWelcomeLabel.AutoSize = true;
        lblWelcomeLabel.Location = new Point(331, 29);
        lblWelcomeLabel.Name = "lblWelcomeLabel";
        lblWelcomeLabel.Size = new Size(158, 15);
        lblWelcomeLabel.TabIndex = 0;
        lblWelcomeLabel.Text = "Welcome to Notafront Hotel";
        lblWelcomeLabel.Click += label1_Click;
        // 
        // lblGuestName
        // 
        lblGuestName.AutoSize = true;
        lblGuestName.Location = new Point(40, 75);
        lblGuestName.Name = "lblGuestName";
        lblGuestName.Size = new Size(75, 15);
        lblGuestName.TabIndex = 1;
        lblGuestName.Text = "Guest Name:";
        lblGuestName.TextAlign = ContentAlignment.TopRight;
        lblGuestName.Click += label1_Click_1;
        // 
        // lblRoomNumber
        // 
        lblRoomNumber.AutoSize = true;
        lblRoomNumber.Location = new Point(40, 145);
        lblRoomNumber.Name = "lblRoomNumber";
        lblRoomNumber.Size = new Size(89, 15);
        lblRoomNumber.TabIndex = 2;
        lblRoomNumber.Text = "Room Number:";
        lblRoomNumber.TextAlign = ContentAlignment.TopRight;
        // 
        // lblCheckIn
        // 
        lblCheckIn.AutoSize = true;
        lblCheckIn.Location = new Point(40, 214);
        lblCheckIn.Name = "lblCheckIn";
        lblCheckIn.Size = new Size(56, 15);
        lblCheckIn.TabIndex = 3;
        lblCheckIn.Text = "Check In:";
        lblCheckIn.Click += label1_Click_2;
        // 
        // lblCheckOut
        // 
        lblCheckOut.AutoSize = true;
        lblCheckOut.Location = new Point(40, 285);
        lblCheckOut.Name = "lblCheckOut";
        lblCheckOut.Size = new Size(66, 15);
        lblCheckOut.TabIndex = 4;
        lblCheckOut.Text = "Check Out:";
        lblCheckOut.TextAlign = ContentAlignment.TopRight;
        // 
        // txtGuest
        // 
        txtGuest.Location = new Point(154, 72);
        txtGuest.Name = "txtGuest";
        txtGuest.Size = new Size(216, 23);
        txtGuest.TabIndex = 5;
        txtGuest.Text = "Enter name";
        txtGuest.TextChanged += textBox1_TextChanged;
        // 
        // txtRoom
        // 
        txtRoom.Location = new Point(154, 145);
        txtRoom.Name = "txtRoom";
        txtRoom.Size = new Size(216, 23);
        txtRoom.TabIndex = 6;
        txtRoom.Text = "Room (ex. 101)";
        // 
        // dtIn
        // 
        dtIn.Location = new Point(154, 214);
        dtIn.Name = "dtIn";
        dtIn.Size = new Size(216, 23);
        dtIn.TabIndex = 7;
        // 
        // dtOut
        // 
        dtOut.Location = new Point(154, 285);
        dtOut.Name = "dtOut";
        dtOut.Size = new Size(216, 23);
        dtOut.TabIndex = 8;
        // 
        // btnBook
        // 
        btnBook.Location = new Point(154, 362);
        btnBook.Name = "btnBook";
        btnBook.Size = new Size(89, 23);
        btnBook.TabIndex = 9;
        btnBook.Text = "Book Room";
        btnBook.TextAlign = ContentAlignment.TopRight;
        btnBook.UseVisualStyleBackColor = true;
        btnBook.Click += btnBook_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(271, 362);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(99, 23);
        btnCancel.TabIndex = 10;
        btnCancel.Text = "Cancel Booking";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        // 
        // btnView
        // 
        btnView.Location = new Point(545, 362);
        btnView.Name = "btnView";
        btnView.Size = new Size(107, 23);
        btnView.TabIndex = 11;
        btnView.Text = "View all bookings";
        btnView.UseVisualStyleBackColor = true;
        btnView.Click += btnView_Click;
        // 
        // btnExit
        // 
        btnExit.Location = new Point(727, 405);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(34, 23);
        btnExit.TabIndex = 12;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += btnExit_Click;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.BackColor = Color.FromArgb(128, 255, 128);
        lblStatus.Location = new Point(40, 413);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(39, 15);
        lblStatus.TabIndex = 13;
        lblStatus.Text = "Ready";
        lblStatus.Click += label1_Click_3;
        // 
        // lvBookings
        // 
        lvBookings.Columns.AddRange(new ColumnHeader[] { Room, Check_In, Check_Out, Guest });
        lvBookings.Location = new Point(463, 72);
        lvBookings.Name = "lvBookings";
        lvBookings.Size = new Size(278, 260);
        lvBookings.TabIndex = 14;
        lvBookings.UseCompatibleStateImageBehavior = false;
        // 
        // Room
        // 
        Room.Text = "Room";
        Room.Width = 140;
        // 
        // Check_In
        // 
        Check_In.Text = "Check In";
        Check_In.Width = 140;
        // 
        // Check_Out
        // 
        Check_Out.Text = "Check Out";
        Check_Out.Width = 140;
        // 
        // Guest
        // 
        Guest.Text = "Guest";
        Guest.Width = 250;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(0, 192, 0);
        ClientSize = new Size(800, 450);
        Controls.Add(lvBookings);
        Controls.Add(lblStatus);
        Controls.Add(btnExit);
        Controls.Add(btnView);
        Controls.Add(btnCancel);
        Controls.Add(btnBook);
        Controls.Add(dtOut);
        Controls.Add(dtIn);
        Controls.Add(txtRoom);
        Controls.Add(txtGuest);
        Controls.Add(lblCheckOut);
        Controls.Add(lblCheckIn);
        Controls.Add(lblRoomNumber);
        Controls.Add(lblGuestName);
        Controls.Add(lblWelcomeLabel);
        Name = "Form1";
        Text = "Hotel Booking Manager";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblWelcomeLabel;
    private Label lblGuestName;
    private Label lblRoomNumber;
    private Label lblCheckIn;
    private Label lblCheckOut;
    private TextBox txtGuest;
    private TextBox txtRoom;
    private DateTimePicker dtIn;
    private DateTimePicker dtOut;
    private Button btnBook;
    private Button btnCancel;
    private Button btnView;
    private Button btnExit;
    private Label lblStatus;
    private ListView lvBookings;
    private ColumnHeader Room;
    private ColumnHeader Check_In;
    private ColumnHeader Check_Out;
    private ColumnHeader Guest;
}
