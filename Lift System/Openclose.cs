using System;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Lift_System
{
    class Openclose
    {
        private DatabaseConnection? databaseHelper;

        public Openclose(DatabaseConnection? dbHelper = null)
        {
            databaseHelper = dbHelper;
        }

        private void StoreData(string message)
        {
            if (databaseHelper != null)
            {
                databaseHelper.StoreData(message);
            }
            else
            {
                Console.WriteLine($"[LOG] {message}");
            }
        }

        public bool CloseDown(PictureBox DownLeftLift, PictureBox DownRightLift, Timer downclosetimer, Timer? moveuptimer = null)
        {
            // Doors closed when left door is at 78 or greater
            if (DownLeftLift.Left >= 78)
            {
                downclosetimer.Stop();
                // Removed door closing log - only log floor arrivals
                // Only start movement if timer is explicitly provided (user clicked button)
                if (moveuptimer != null)
                {
                    moveuptimer.Start();
                }
                return true; // Doors closed
            }
            else if (DownLeftLift.Left >= 9 && DownLeftLift.Left < 78)
            {
                DownLeftLift.Left += 1;
                DownRightLift.Left -= 1;
            }
            return false; // Doors still closing
        }

        public bool CloseUp(PictureBox UpLeftLift, PictureBox UpRightLift, Timer upclosetimer, Timer? movedowntimer = null)
        {
            // Doors closed when left door is at 78 or greater
            if (UpLeftLift.Left >= 78)
            {
                upclosetimer.Stop();
                // Removed door closing log - only log floor arrivals
                // Only start movement if timer is explicitly provided (user clicked button)
                if (movedowntimer != null)
                {
                    movedowntimer.Start();
                }
                return true; // Doors closed
            }
            else if (UpLeftLift.Left >= 9 && UpLeftLift.Left < 78)
            {
                UpLeftLift.Left += 1;
                UpRightLift.Left -= 1;
            }
            return false; // Doors still closing
        }

        public void OpenUp(PictureBox UpLeftLift, PictureBox UpRightLift, Timer upopentimer, Timer delaytimer, Action enablebutton)
        {
            if (UpLeftLift.Left == 9)
            {
                upopentimer.Stop();
                enablebutton();
                // Removed door opening log - only log floor arrivals
                delaytimer.Start();
            }
            else if (UpLeftLift.Left <= 103)
            {
                UpLeftLift.Left -= 1;
                UpRightLift.Left += 1;
            }
        }

        public void OpenDown(PictureBox DownLeftLift, PictureBox DownRightLift, Timer downopentimer, Timer delaytimer, Action enablebutton)
        {
            if (DownLeftLift.Left == 9)
            {
                downopentimer.Stop();
                enablebutton();
                // Removed door opening log - only log floor arrivals
                delaytimer.Start();
            }
            else if (DownLeftLift.Left <= 103)
            {
                DownLeftLift.Left -= 1;
                DownRightLift.Left += 1;
            }
        }
    }
}
