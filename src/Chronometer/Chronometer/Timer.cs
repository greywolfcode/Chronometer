using System;
using Eto.Forms;
using Eto.Drawing;

namespace Chronometer
{
	public partial class Timer : Form
	{
		public TimeOnly eventTime { 
			get;
			set
			{
				field = value;
                displayTime = TimeOnly.FromDateTime(DateTime.Now) - value;

            }
		}
        public string eventName 
		{ 
			get; 
			set
			{
				nameLabel.Text = value;
				field = value;
			}
		}
		private TimeSpan displayTime;
		private Label nameLabel = new Label
        {
            Text = "Event name",
            TextAlignment = Eto.Forms.TextAlignment.Center,
            VerticalAlignment = Eto.Forms.VerticalAlignment.Center,
            Wrap = Eto.Forms.WrapMode.Word
        };

        public Timer()
		{
			Title = "Timer";

            MinimumSize = new Size(200, 200);

            Content = new StackLayout
			{
				Padding = 10,
				Items =
				{
                    nameLabel,
					"will start in",
					displayTime.ToString()
				}
			};

			//make window draggable with no border
            WindowStyle = WindowStyle.None;
            MovableByWindowBackground = true;
			BackgroundColor = SystemColors.WindowBackground;
        }
	}
}
