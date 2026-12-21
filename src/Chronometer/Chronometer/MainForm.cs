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



            // create a few commands that can be used for the menu and toolbar
            var clickMe = new Command { MenuText = "Click Me!", ToolBarText = "Click Me!" };
            clickMe.Executed += (sender, e) => MessageBox.Show(this, "I was clicked!");

            var quitCommand = new Command { MenuText = "Quit", Shortcut = Application.Instance.CommonModifier | Keys.Q };
            quitCommand.Executed += (sender, e) => Application.Instance.Quit();

            var aboutCommand = new Command { MenuText = "About..." };
            aboutCommand.Executed += (sender, e) => new AboutDialog().ShowDialog(this);

            // create menu
            Menu = new MenuBar
            {
                Items =
                {
					// File submenu
					new SubMenuItem { Text = "&File", Items = { clickMe } },
					// new SubMenuItem { Text = "&Edit", Items = { /* commands/items */ } },
					// new SubMenuItem { Text = "&View", Items = { /* commands/items */ } },
				},
                ApplicationItems =
                {
					// application (OS X) or file menu (others)
					new ButtonMenuItem { Text = "&Preferences..." },
                },
                QuitItem = quitCommand,
                AboutItem = aboutCommand
            };
        }
        private void showBox()
        {
            timerForm.eventName = nameBox.Text;
            Console.WriteLine(hourBox.Value);
            Console.WriteLine(minuteBox.Value);

            timerForm.eventTime = new TimeOnly((int)hourBox.Value, (int)minuteBox.Value);
            timerForm.Visible = true;
        }
    }
}
