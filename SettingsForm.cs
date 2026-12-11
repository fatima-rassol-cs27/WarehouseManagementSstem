using System;
using System.Drawing;
using System.Windows.Forms;

namespace WarehouseManagementSystem
{
    public class SettingsForm : Form
    {
        private Label lblTitle, lblInfo, lblStatus;
        private Panel cardPanel;

        public SettingsForm()
        {
            Text = "الإعدادات - نظام إدارة المخازن";
            Size = new Size(820, 480);
            MinimumSize = new Size(560, 380);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 10);

            BuildUI();
            CheckConnectionStatus();
            LayoutAndScale();
            Resize += (s, e) => LayoutAndScale();
        }

        private void BuildUI()
        {
            Color titleColor = Color.FromArgb(30, 41, 59);

            cardPanel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };

            lblTitle = new Label
            {
                Text = "إعدادات قاعدة البيانات والاتصال",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = titleColor,
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };

            lblInfo = new Label
            {
                Text = "السيرفر: DESKTOP-5EPN2LA\nقاعدة البيانات: WarehouseDB\nنوع المصادقة: Windows Authentication",
                Font = new Font("Arial", 12),
                ForeColor = titleColor,
                TextAlign = ContentAlignment.TopLeft,
                RightToLeft = RightToLeft.Yes
            };

            lblStatus = new Label
            {
                Text = "حالة الاتصال: متصل",
                Font = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87),
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };

            cardPanel.Controls.AddRange(new Control[] { lblTitle, lblInfo, lblStatus });
            Controls.Add(cardPanel);
        }

        private void LayoutAndScale()
        {
            if (cardPanel == null) return;

            int marginX = Math.Max(25, ClientSize.Width / 12);
            int marginY = Math.Max(20, ClientSize.Height / 12);

            cardPanel.Location = new Point(marginX, marginY);
            cardPanel.Size = new Size(
                Math.Max(460, ClientSize.Width - (marginX * 2)),
                Math.Max(280, ClientSize.Height - (marginY * 2))
            );

            float scale = Math.Max(1.0f, Math.Min(1.45f, cardPanel.Width / 640f));
            int pad = (int)(28 * scale);
            int innerW = cardPanel.Width - (pad * 2);

            lblTitle.Font = new Font("Arial", 16f * scale, FontStyle.Bold);
            lblTitle.SetBounds(pad, (int)(22 * scale), innerW, (int)(38 * scale));

            lblInfo.Font = new Font("Arial", 12f * scale);
            lblInfo.SetBounds(pad, lblTitle.Bottom + (int)(18 * scale), innerW, (int)(95 * scale));

            lblStatus.Font = new Font("Arial", 13f * scale, FontStyle.Bold);
            lblStatus.SetBounds(pad, lblInfo.Bottom + (int)(20 * scale), innerW, (int)(38 * scale));
        }

        private void CheckConnectionStatus()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                lblStatus.Text = "حالة الاتصال: متصل";
                lblStatus.ForeColor = Color.FromArgb(34, 139, 87);
            }
            catch
            {
                lblStatus.Text = "حالة الاتصال: غير متصل";
                lblStatus.ForeColor = Color.FromArgb(185, 45, 55);
            }
        }
    }
}