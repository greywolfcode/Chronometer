using System;
using Eto.Forms;
using Eto.Drawing;

namespace Chronometer
{
	public partial class Timer : Form
	{
		public Timer()
		{
			Title = "Timer";

            MinimumSize = new Size(200, 200);

            Content = new StackLayout
			{
				Padding = 10,
				Items =
				{
					"Hello World!",
				}
			};

			//make window draggable with no border
            WindowStyle = WindowStyle.None;
            MovableByWindowBackground = true;
			BackgroundColor = SystemColors.WindowBackground;
        }
	}
}
