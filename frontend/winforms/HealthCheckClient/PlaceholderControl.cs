using System.Drawing;
using System.Windows.Forms;

namespace HealthCheckClient
{
    public class PlaceholderControl : UserControl
    {
        public PlaceholderControl(string title, string description)
        {
            Dock = DockStyle.Fill;

            var group = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "업무 화면",
                Font = new Font("Malgun Gothic", 9F, FontStyle.Bold)
            };

            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(8, 0, 0, 0),
                Font = new Font("Malgun Gothic", 11F, FontStyle.Bold),
                Text = title,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblDescription = new Label
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(8, 6, 0, 0),
                Font = new Font("Malgun Gothic", 9F),
                Text = description,
                TextAlign = ContentAlignment.MiddleLeft
            };

            group.Controls.Add(lblDescription);
            group.Controls.Add(lblTitle);
            Controls.Add(group);
        }
    }
}
