using Eto.Drawing;
using Eto.Forms;
using System;

namespace Chronometer
{
    public partial class MainForm : Form
    {
        private NumericStepper hourBox = new NumericStepper
        {
            MinValue = 0,
            MaxValue = 11,
            FormatString = "00"
        };
        private NumericStepper minuteBox = new NumericStepper
        {
            MinValue = 0,
            MaxValue = 59,
            FormatString = "00"
        };
        private TextArea eventRunnerBox = new TextArea { };
        private TextArea nameBox = new TextArea { };
        private Timer timerForm = new Timer();

        private AboutDialog about = new AboutDialog
        {
            Title = "About",
            ProgramName = "Chronometer",
            ProgramDescription = "Adjustable start timer for stream",
            Version = "0.1.0",
            Website = new Uri("https://github.com/greywolfcode/Chronometer"),
            WebsiteLabel = "Source Code",
            Developers = new string[] { "greywolfcode" },
            Copyright = "Copyright (c) 2026 greywolfcode",
            License = Chronometer.Licenses.LICENSE
        };
        private Dialog thirdPartyLicenseDialog = new Dialog
        { 
            Title = "3rd party Licenses",
            Width = 480,
            Height = 360,
            Content = new StackLayout
            {
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Stretch,
                Items =
                {
                    new TextArea
                    {
                        Text = "Eto.Forms 2.13.0:\n\n" + Chronometer.Licenses.EtoForms,
                        Height = 360
                    }
                }
            }

        };
        private ColorPicker backgroundPicker = new ColorPicker
        {
            Value = Colors.White
        };
        private ColorPicker textPicker = new ColorPicker
        {
            Value = Colors.Black,
        };
        private string timeState = "pm";
        private SaveHandler saveHandler = new SaveHandler();


        public MainForm()
        {
            Title = "Chronometer";

            if (this.Platform.IsWpf)
            {
                Icon = Icon.FromResource("Chronometer.icon.ico", this.GetType().Assembly);
            }
            
            
            MinimumSize = new Size(640, 480);

            var showButton = new Button { Text = "Show" };
            showButton.Click += (sender, e) => showBox();

            var hideButton = new Button { Text = "Hide" };
            hideButton.Click += (sender, e) => timerForm.Visible = false;

            var timeStateButton = new Button { Text = "PM" };
            timeStateButton.Click += (sender, e) =>
            {
                if (timeState == "pm")
                {
                    timeState = "am";
                    timeStateButton.Text = "AM";
                }
                else
                {
                    timeState = "pm";
                    timeStateButton.Text = "PM";
                }
            };

            timerForm.BackgroundColor = backgroundPicker.Value;
            timerForm.textColour = textPicker.Value;
            backgroundPicker.ValueChanged += (sender, e) =>
            {
                timerForm.BackgroundColor = backgroundPicker.Value;
            };
            textPicker.ValueChanged += (sender, e) =>
            {
                timerForm.textColour = textPicker.Value;
            };

            Content = new StackLayout
            {
                Padding = 10,
                Spacing = 5,
                Items =
                {
                    "Event Host: ",
                    eventRunnerBox,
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
                            minuteBox,
                            timeStateButton
                        }
                    },
                    new StackLayout
                    {
                        Orientation = Orientation.Horizontal,
                        Items =
                        {
                            "Background Colour: ",
                            backgroundPicker,
                        }
                    },
                    new StackLayout
                    {
                        Orientation = Orientation.Horizontal,
                        Items =
                        {
                            "Text Colour: ",
                            textPicker,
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

            var aboutCommand = new Command { MenuText = "About" };
            aboutCommand.Executed += (sender, e) => about.ShowDialog(this);

            var licenseThirdPartyCommand = new Command { MenuText = "Third Party Licenses" };
            licenseThirdPartyCommand.Executed += (sender, e) => thirdPartyLicenseDialog.ShowModal();

            // create menu
            Menu = new MenuBar
            {
                HelpItems =
                {
                    licenseThirdPartyCommand
                },
                QuitItem = quitCommand,
                AboutItem = aboutCommand
            };
        }
        private void showBox()
        {
            timerForm.eventRunner = eventRunnerBox.Text;
            timerForm.eventName = nameBox.Text;
            timerForm.eventTime = convertTime();

            timerForm.Visible = true;
            timerForm.BringToFront();
            timerForm.Focus();
        }
        private TimeOnly convertTime()
        {
            var hourTime = (int)hourBox.Value;
            var minuteTime = (int)minuteBox.Value;

            if (timeState == "pm")
            {
                hourTime += 12;
            }
            
            return new TimeOnly(hourTime, minuteTime);
        }
    }
}
