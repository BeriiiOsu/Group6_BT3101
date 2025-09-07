using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Utils
{
    public static class Functions
    {
        public static void Shake(Form uiForm)
        {
            if (uiForm == null) return;

            Cursor.Current = Cursors.WaitCursor;

            var originalLocation = uiForm.Location;
            var random = new Random(1337);
            const int amplitude = 10;
            const int shakeCount = 10;
            const int delay = 20;

            for (int i = 0; i < shakeCount; i++)
            {
                int offsetX = random.Next(-amplitude, amplitude);
                int offsetY = random.Next(-amplitude, amplitude);
                uiForm.Location = new Point(originalLocation.X + offsetX, originalLocation.Y + offsetY);
                Thread.Sleep(delay);
            }

            uiForm.Location = originalLocation;
            Cursor.Current = Cursors.Default;
        }
    }
}
