using Eto.Drawing;
using Eto.Forms;
using System;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Chronometer
{
    public partial class MainForm : Form
    {
        private NumericStepper hourBox = new NumericStepper
        {
            MinValue = 0,
            MaxValue = 23,
            FormatString = "00"
        };
        private NumericStepper minuteBox = new NumericStepper
        {
            MinValue = 0,
            MaxValue = 59,
            FormatString = "00"
        };
        private TextBox nameBox = new TextBox { PlaceholderText = "My Event" };
        private Timer timerForm = new Timer();

        private AboutDialog about = new AboutDialog
        {
            Title = "About",
            ProgramName = "Chronometer",
            ProgramDescription = "Adjustable start timer for stream",
            Version = "1.0.0",
            Website = new Uri("https://github.com/greywolfcode/Chronometer"),
            WebsiteLabel = "Source Code",
            Developers = new string[] { "greywolfcode" },
            Copyright = "Copyright (c) 2026 greywolfcode",
            License = Chronometer.Licenses.LICENSE
        };


        public MainForm()
        {
            Title = "Chronometer";
            MinimumSize = new Size(640, 480);

            var showButton = new Button { Text = "Show" };
            showButton.Click += (sender, e) => showBox();

            var hideButton = new Button { Text = "Hide" };
            hideButton.Click += (sender, e) => timerForm.Visible = false;


            Content = new StackLayout
            {
                Padding = 10,
                Items =
                {
                    "Event Name: ",
                    nameBox,
                    "Event Time: ",
                    new StackLayout
                    {
                        Orientation = Orientation.Horizontal,
                        Items =
                        {
                            hourBox,
                            ":",
                            minuteBox
                        }
                    },
                    new StackLayout
                    {
                        Orientation = Orientation.Horizontal,
                        Items = 
                        {
                            showButton,
                            hideButton
                        }
                    }
                }
            };


            var quitCommand = new Command { MenuText = "Quit", Shortcut = Application.Instance.CommonModifier | Keys.Q };
            quitCommand.Executed += (sender, e) => Application.Instance.Quit();

            var aboutCommand = new Command { MenuText = "About..." };
            aboutCommand.Executed += (sender, e) => about.ShowDialog(this);

            // create menu
            Menu = new MenuBar
            {
                Items =
                {
				},
                ApplicationItems =
                {
                },
                QuitItem = quitCommand,
                AboutItem = aboutCommand
            };
        }
        private void showBox()
        {
            timerForm.eventName = nameBox.Text;
            timerForm.eventTime = new TimeOnly((int)hourBox.Value, (int)minuteBox.Value);

            timerForm.Visible = true;
        }
    }
}
