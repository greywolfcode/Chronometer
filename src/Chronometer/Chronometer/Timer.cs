using Eto.Drawing;
using Eto.Forms;
using System;

namespace Chronometer
{
	public partial class Timer : Form
	{
        public override bool Visible 
        { 
            get => base.Visible;
            set
            {
                base.Visible = value;
                onVisibilityChanged(value);
            }
        }
		public TimeOnly eventTime { 
			get;
			set
			{
				field = value;
                displayTime = TimeOnly.FromDateTime(DateTime.Now) - value;
                timeLabel.Text = displayTime.ToString();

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
        private Label timeLabel = new Label
        {
            Text = "Event name",
            TextAlignment = Eto.Forms.TextAlignment.Center,
            VerticalAlignment = Eto.Forms.VerticalAlignment.Center,
            Wrap = Eto.Forms.WrapMode.Word
        };
        private UITimer timer = new UITimer
        {
            Interval = 0.1,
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

            //setup timer starting and stopping when timer is shown
            timer.Elapsed += (sender, e) =>
            {
                displayTime = TimeOnly.FromDateTime(DateTime.Now) - eventTime;
                timeLabel.Text = displayTime.ToString();
            };
            timer.Start();
            

            //make window draggable with no border
            WindowStyle = WindowStyle.None;
            MovableByWindowBackground = true;
			BackgroundColor = SystemColors.WindowBackground;


			this.Closed += (sender, e) =>
			{
				timer.Stop();
                timer.Dispose();
			};
        }
        private void onVisibilityChanged(bool Visible)
        {
            if (Visible)
            {
                timer.Start();
            }
            else
            {
                timer.Stop();
            }
        }
	}
}
