using Eto.Drawing;
using Eto.Forms;
using System;
using static System.Net.Mime.MediaTypeNames;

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
                timeLabel.Text = getCountdownString();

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
        public string eventRunner
        {
            get;
            set
            {
                eventRunnerLabel.Text = value;
                field = value;
            }
        }
        public Color textColour
        {
            get;
            set
            {
                eventRunnerLabel.TextColor = value;
                nameLabel.TextColor = value;
                willStartLabel.TextColor = value;
                timeLabel.TextColor = value;
                field = value;
            }
        }
        private Label nameLabel = new Label
        {
            Text = "Event name",
            TextAlignment = Eto.Forms.TextAlignment.Center,
            VerticalAlignment = Eto.Forms.VerticalAlignment.Center,
            Wrap = Eto.Forms.WrapMode.Word,
            Font = SystemFonts.Default(32)
        };
        private Label eventRunnerLabel = new Label
        {
            Text = "Event Runner",
            TextAlignment = Eto.Forms.TextAlignment.Center,
            VerticalAlignment = Eto.Forms.VerticalAlignment.Center,
            Wrap = Eto.Forms.WrapMode.Word,
            Font = SystemFonts.Default(24)
        };
        private Label timeLabel = new Label
        {
            Text = "Event time",
            TextAlignment = Eto.Forms.TextAlignment.Center,
            VerticalAlignment = Eto.Forms.VerticalAlignment.Center,
            Wrap = Eto.Forms.WrapMode.Word,
            Font = SystemFonts.Default(32)
        };
        private Label willStartLabel = new Label
        {
            Text = "will start in:",
            TextAlignment = Eto.Forms.TextAlignment.Center,
            VerticalAlignment = Eto.Forms.VerticalAlignment.Center,
            Wrap = Eto.Forms.WrapMode.Word,
            Font = SystemFonts.Default(24)
        };
        private UITimer timer = new UITimer
        {
            Interval = 0.5
        };


        public Timer()
		{
			Title = "Timer";
            MinimumSize = new Size(480, 480);

            Content = new TableLayout
            {
                Padding = 20,
                Rows =
                {
                    new TableRow
                    {
                        ScaleHeight = true
                    },
                    new TableRow(
                        new TableCell 
                        {
                            ScaleWidth = true
                        },
                        new TableCell
                        (
                            new StackLayout
                            {
                                HorizontalContentAlignment = HorizontalAlignment.Center,
                                Items =
                                {
                                    eventRunnerLabel,
                                    nameLabel,
                                    willStartLabel,
                                    timeLabel
                                }
                            }
                        ),    
                        new TableCell
                        {
                            ScaleWidth = true
                        }
                    ),
                    new TableRow
                    {
                        ScaleHeight = true
                    }
                }
            };

            //setup timer starting and stopping when timer is shown
            timer.Elapsed += (sender, e) =>
            {
                timeLabel.Text = getCountdownString();
            };
            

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
        private string getCountdownString()
        {
            var currentTime = TimeOnly.FromDateTime(DateTime.Now);
            if (eventTime < currentTime) //event time is earlier than current time
            {
                var zeroTime = new TimeSpan(0, 0, 0);
                return zeroTime.ToString();
            }

            var deltaTime = eventTime - currentTime;
            TimeSpan roundedTime = TimeSpan.FromSeconds(Math.Round(deltaTime.TotalSeconds));
            return roundedTime.ToString();
        }
	}
}
