using System;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Lift_System
{
    class Delaytime
    {
        private readonly DummyDataAdapter conn = new DummyDataAdapter();

        private class DummyDataAdapter
        {
            public static void StoreData(string message)
            {
                Console.WriteLine($"[LOG] {message}");
            }
        }

        public void Autoup(PictureBox UpLeftLift, PictureBox UpRightLift, Timer delay, Timer autoup)
        {
            if (UpLeftLift.Left >= 78)
            {
                DummyDataAdapter.StoreData("Floor 1 Lift Closing");
                autoup.Stop();
                delay.Stop();
            }
            else
            {
                UpLeftLift.Left += 1;
                UpRightLift.Left -= 1;
            }
        }
    }
}
