using System;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Lift_System
{
    class MoveUpDown
    {
        private DatabaseConnection? databaseHelper;

        public MoveUpDown(DatabaseConnection? dbHelper = null)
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

        public void MovingUp(PictureBox insidelift, Timer moveuptimer, Timer upopentimer,
                             Action uparrowdisplay, Action flooronedisplay, Action downbtnimage)
        {
            if (insidelift.Top == 37)
            {
                moveuptimer.Stop();
                StoreData("Arrived at Floor 1");
                flooronedisplay();
                downbtnimage();
                upopentimer.Start();
            }
            else if (insidelift.Top <= 381)
            {
                uparrowdisplay();
                insidelift.Top -= 1;
            }
        }

        public void MovingDown(PictureBox insidelift, Timer movedowntimer, Timer downopentimer,
                               Action downarrowdisplay, Action floorzerodisplay, Action upbtnimage)
        {
            if (insidelift.Top == 381)
            {
                movedowntimer.Stop();
                StoreData("Arrived at Floor 0 (Ground Floor)");
                floorzerodisplay();
                upbtnimage();
                downopentimer.Start();
            }
            else if (insidelift.Top >= 37)
            {
                downarrowdisplay();
                insidelift.Top += 1;
            }
        }
    }
}
