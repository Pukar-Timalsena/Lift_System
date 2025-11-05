using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Lift_System
{
    public partial class Form1 : Form
    {
        private MoveUpDown moveUpDown = null!;
        private Openclose openClose = null!;
        private Delaytime delayTime = null!;
        private DatabaseConnection databaseHelper = null!;
        
        // Timers for lift movement
        private Timer moveUpTimer = null!;
        private Timer moveDownTimer = null!;
        
        // Timers for door operations
        private Timer upOpenTimer = null!;
        private Timer downOpenTimer = null!;
        private Timer upCloseTimer = null!;
        private Timer downCloseTimer = null!;
        private Timer delayTimer = null!;
        private Timer autoUpTimer = null!;
        
        private bool isMoving = false;
        private int currentFloor = 0; // 0 = ground floor, 1 = first floor

        public Form1()
        {
            InitializeComponent();
            InitializeDatabase();
            InitializeTimers();
            InitializeClasses();
            SetupInitialState();
        }

        private void InitializeDatabase()
        {
            try
            {
                databaseHelper = new DatabaseConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization failed: {ex.Message}\n\nLogging will use console only.", 
                    "Database Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void InitializeTimers()
        {
            // Movement timers
            moveUpTimer = new Timer();
            moveUpTimer.Interval = 10;
            moveUpTimer.Tick += MoveUpTimer_Tick;

            moveDownTimer = new Timer();
            moveDownTimer.Interval = 10;
            moveDownTimer.Tick += MoveDownTimer_Tick;

            // Door operation timers
            upOpenTimer = new Timer();
            upOpenTimer.Interval = 10;
            upOpenTimer.Tick += UpOpenTimer_Tick;

            downOpenTimer = new Timer();
            downOpenTimer.Interval = 10;
            downOpenTimer.Tick += DownOpenTimer_Tick;

            upCloseTimer = new Timer();
            upCloseTimer.Interval = 10;
            upCloseTimer.Tick += UpCloseTimer_Tick;

            downCloseTimer = new Timer();
            downCloseTimer.Interval = 10;
            downCloseTimer.Tick += DownCloseTimer_Tick;

            delayTimer = new Timer();
            delayTimer.Interval = 2000; // 2 second delay
            delayTimer.Tick += DelayTimer_Tick;

            autoUpTimer = new Timer();
            autoUpTimer.Interval = 10;
            autoUpTimer.Tick += AutoUpTimer_Tick;
        }

        private void InitializeClasses()
        {
            moveUpDown = new MoveUpDown(databaseHelper);
            openClose = new Openclose(databaseHelper);
            delayTime = new Delaytime();
        }

        private void SetupInitialState()
        {
            // Set initial lift position (ground floor)
            InsideLift.Top = 381;
            
            // Set initial door positions (closed)
            // Floor 1 (upper) doors: pictureBox1 (left) at 80, UpRightLift (right) at 184
            // Floor 0 (lower) doors: DownleftLift at 71, DownRightLift at 184 (closed position)
            // Ensure doors start closed
            // Floor 1: Left door at 78 (closed), Right door at 184 (closed)
            // Floor 0: Left door at 78 (closed), Right door at 184 (closed)
            UpLeftLift.Left = 78;       // Upper floor left door closed position
            UpRightLift.Left = 184;     // Upper floor right door closed position
            DownleftLift.Left = 78;     // Lower floor left door closed position
            DownRightLift.Left = 184;   // Lower floor right door closed position
        }

        private Bitmap? LoadDisplayOne()
        {
            try
            {
                // Try to load from ResourceManager first
                var resource = Properties.Resources.ResourceManager.GetObject("DisplayOne");
                if (resource is Bitmap bitmap)
                    return bitmap;

                // Try loading from Resources folder relative to application
                string[] possiblePaths = {
                    Path.Combine(Application.StartupPath, "Resources", "DisplayOne.png"),
                    Path.Combine(Application.StartupPath, "..", "..", "..", "Resources", "DisplayOne.png"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "DisplayOne.png"),
                    Path.Combine(Directory.GetCurrentDirectory(), "Resources", "DisplayOne.png")
                };

                foreach (string path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        return new Bitmap(path);
                    }
                }

                // Fallback: return null and use DisplayZero1
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Up button click - move lift up (only if at floor 0)
        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (isMoving) return;
            
            // Can only move up from floor 0
            if (currentFloor == 0)
            {
                // At floor 0, close doors if open, then move up to floor 1
                if (!downCloseTimer.Enabled && !moveUpTimer.Enabled && !downOpenTimer.Enabled)
                {
                    isMoving = true;
                    // Check if doors are open
                    if (DownleftLift.Left <= 9)
                    {
                        // Doors are open, close them first (will trigger movement when closed)
                        downCloseTimer.Start();
                    }
                    else
                    {
                        // Doors are closed, start moving up immediately
                        moveUpTimer.Start();
                    }
                }
            }
        }

        // Down button click - move lift down (only if at floor 1)
        private void pictureBox11_Click(object sender, EventArgs e)
        {
            if (isMoving) return;
            
            // Can only move down from floor 1
            if (currentFloor == 1)
            {
                // At floor 1, close doors if open, then move down to floor 0
                if (!upCloseTimer.Enabled && !moveDownTimer.Enabled && !upOpenTimer.Enabled)
                {
                    isMoving = true;
                    // Check if doors are open
                    if (UpLeftLift.Left <= 9)
                    {
                        // Doors are open, close them first (will trigger movement when closed)
                        upCloseTimer.Start();
                    }
                    else
                    {
                        // Doors are closed, start moving down immediately
                        moveDownTimer.Start();
                    }
                }
            }
        }

        // Floor 1 button click
        private void FloorOnebtn_Click(object sender, EventArgs e)
        {
            if (isMoving) return;
            
            if (currentFloor == 0)
            {
                // Close doors if open, then move up
                if (!downCloseTimer.Enabled && !moveUpTimer.Enabled && !downOpenTimer.Enabled)
                {
                    isMoving = true;
                    // Check if doors are open (Left position < 71 means open)
                    if (DownleftLift.Left <= 9)
                    {
                        // Doors are open, close them first
                        downCloseTimer.Start();
                    }
                    else
                    {
                        // Doors are closed, start moving up
                        moveUpTimer.Start();
                    }
                }
            }
            else if (currentFloor == 1)
            {
                // Already at floor 1, open doors if closed
                if (!upOpenTimer.Enabled && !upCloseTimer.Enabled)
                {
                    if (UpLeftLift.Left > 9)
                    {
                        upOpenTimer.Start();
                    }
                }
            }
        }

        // Floor 0 button click
        private void FloorZerobtn_Click(object sender, EventArgs e)
        {
            if (isMoving) return;
            
            if (currentFloor == 1)
            {
                // Close doors if open, then move down
                if (!upCloseTimer.Enabled && !moveDownTimer.Enabled && !upOpenTimer.Enabled)
                {
                    isMoving = true;
                    // Check if doors are open
                    if (UpLeftLift.Left <= 9)
                    {
                        // Doors are open, close them first
                        upCloseTimer.Start();
                    }
                    else
                    {
                        // Doors are closed, start moving down
                        moveDownTimer.Start();
                    }
                }
            }
            else if (currentFloor == 0)
            {
                // Already at floor 0, open doors if closed
                if (!downOpenTimer.Enabled && !downCloseTimer.Enabled)
                {
                    if (DownleftLift.Left > 9)
                    {
                        downOpenTimer.Start();
                    }
                }
            }
        }

        // Timer event handlers
        private void MoveUpTimer_Tick(object? sender, EventArgs e)
        {
            moveUpDown.MovingUp(
                InsideLift,
                moveUpTimer,
                upOpenTimer,
                () => { upDisplay.Image = Properties.Resources.DisplayZero1; }, // Use available resource
                () => { 
                    // Update display to show floor 1
                    ControlDisplay.Image = Properties.Resources.DisplayOne;
                    currentFloor = 1;
                    isMoving = false;
                },
                () => { Downbtn.Image = Properties.Resources.DownbtnClick; }
            );
        }

        private void MoveDownTimer_Tick(object? sender, EventArgs e)
        {
            moveUpDown.MovingDown(
                InsideLift,
                moveDownTimer,
                downOpenTimer,
                () => { DownDisplay.Image = Properties.Resources.DisplayZero1; },
                () => { 
                    ControlDisplay.Image = Properties.Resources.DisplayZero1;
                    currentFloor = 0;
                    isMoving = false;
                },
                () => { Upbtn.Image = Properties.Resources.UpbtnClick; }
            );
        }

        private void UpOpenTimer_Tick(object? sender, EventArgs e)
        {
            openClose.OpenUp(
                UpLeftLift,     // Left door at floor 1 (Upper floor left lift)
                UpRightLift,    // Right door at floor 1 (Upper floor right lift)
                upOpenTimer,
                delayTimer,
                () => { isMoving = false; } // Doors opened, allow interactions
            );
        }

        private void DownOpenTimer_Tick(object? sender, EventArgs e)
        {
            openClose.OpenDown(
                DownleftLift,
                DownRightLift,
                downOpenTimer,
                delayTimer,
                () => { isMoving = false; } // Doors opened, allow interactions
            );
        }

        private void UpCloseTimer_Tick(object? sender, EventArgs e)
        {
            // Only start movement if we're actually trying to move (isMoving flag set)
            // This ensures movement only happens when button is clicked, not during auto-close
            Timer? movementTimer = isMoving ? moveDownTimer : null;
            bool doorsClosed = openClose.CloseUp(
                UpLeftLift,     // Left door at floor 1
                UpRightLift,    // Right door at floor 1
                upCloseTimer,
                movementTimer
            );
            
            if (doorsClosed)
            {
                if (!isMoving)
                {
                    // Doors closed but no movement requested - just close doors, don't move
                    isMoving = false;
                }
                // If isMoving is true, movement timer was passed and will start automatically
            }
        }

        private void DownCloseTimer_Tick(object? sender, EventArgs e)
        {
            // Only start movement if we're actually trying to move (isMoving flag set)
            // This ensures movement only happens when button is clicked, not during auto-close
            Timer? movementTimer = isMoving ? moveUpTimer : null;
            bool doorsClosed = openClose.CloseDown(
                DownleftLift,
                DownRightLift,
                downCloseTimer,
                movementTimer
            );
            
            if (doorsClosed)
            {
                if (!isMoving)
                {
                    // Doors closed but no movement requested - just close doors, don't move
                    isMoving = false;
                }
                // If isMoving is true, movement timer was passed and will start automatically
            }
        }

        private void DelayTimer_Tick(object? sender, EventArgs e)
        {
            delayTimer.Stop();
            // After delay, auto-close doors WITHOUT triggering movement
            // This prevents continuous movement - doors just close, no lift movement
            // We explicitly set isMoving = false to prevent any movement
            isMoving = false;
            
            if (currentFloor == 1 && !upCloseTimer.Enabled && !moveDownTimer.Enabled)
            {
                // Auto-close doors at floor 1, but don't trigger movement
                // Pass null as movement timer to prevent automatic movement
                upCloseTimer.Start();
            }
            else if (currentFloor == 0 && !downCloseTimer.Enabled && !moveUpTimer.Enabled)
            {
                // Auto-close doors at floor 0, but don't trigger movement
                // Pass null as movement timer to prevent automatic movement
                downCloseTimer.Start();
            }
        }

        private void AutoUpTimer_Tick(object? sender, EventArgs e)
        {
            delayTime.Autoup(
                UpLeftLift,     // Left door at floor 1
                UpRightLift,    // Right door at floor 1
                delayTimer,
                autoUpTimer
            );
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // Not used
        }

        // Button handlers for database logging
        private void button1_Click(object sender, EventArgs e)
        {
            // Manual log entry removed - only floor arrivals are logged automatically
            // Button can be disabled or removed from UI if desired
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Display logs from database
            if (databaseHelper != null)
            {
                databaseHelper.LoadLogs(logbox);
            }
            else
            {
                MessageBox.Show("Database not initialized. Logs are only available in console.", 
                    "Database Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Delete all log entries
            if (databaseHelper != null)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete all log entries? This action cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int rowsDeleted = databaseHelper.DeleteAllLogs();
                    logbox.Items.Clear(); // Clear the list box display
                    MessageBox.Show($"Successfully deleted {rowsDeleted} log entry/entries.", 
                        "Delete Complete", 
                        MessageBoxButtons.OK, 
                        MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Database not initialized. Cannot delete logs.", 
                    "Database Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Stop all timers when form closes
            moveUpTimer?.Stop();
            moveDownTimer?.Stop();
            upOpenTimer?.Stop();
            downOpenTimer?.Stop();
            upCloseTimer?.Stop();
            downCloseTimer?.Stop();
            delayTimer?.Stop();
            autoUpTimer?.Stop();
            
            // Close database connection
            databaseHelper?.Close();
            
            base.OnFormClosing(e);
        }
    }
}
