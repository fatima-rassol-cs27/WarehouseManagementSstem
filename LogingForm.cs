using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WarehouseManagementSystem
{
    public class LogingForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnLogin;
        private Label lblTitle, lblSubtitle, lblUser, lblPass;
        private Panel cardPanel;

        public LogingForm()
        {
            Text = "تسجيل الدخول - نظام إدارة المخازن";
            Size = new Size(680, 520);
            MinimumSize = new Size(440, 420);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 246, 242);
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Arial", 10.5f);

            BuildResponsiveUI();
            CenterAndScaleCard();
            Resize += (s, e) => CenterAndScaleCard();
        }

        private void BuildResponsiveUI()
        {
            Color titleColor = Color.FromArgb(30, 41, 59);
            Color mutedColor = Color.FromArgb(100, 116, 139);
            Color loginBrown = Color.FromArgb(135, 108, 86);

            cardPanel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTitle = new Label
            {
                Text = "تسجيل الدخول",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = titleColor,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblSubtitle = new Label
            {
                Text = "نظام إدارة المخازن",
                Font = new Font("Arial", 11, FontStyle.Regular),
                ForeColor = mutedColor,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblUser = new Label
            {
                Text = "اسم المستخدم",
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = titleColor,
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Font = new Font("Arial", 11.5f),
                BackColor = Color.FromArgb(250, 250, 250),
                ForeColor = titleColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblPass = new Label
            {
                Text = "كلمة المرور",
                Font = new Font("Arial", 11, FontStyle.Bold),
                ForeColor = titleColor,
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Font = new Font("Arial", 11.5f),
                BackColor = Color.FromArgb(250, 250, 250),
                ForeColor = titleColor,
                UseSystemPasswordChar = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnLogin = new Button
            {
                Text = "دخول",
                BackColor = loginBrown,
                ForeColor = Color.White,
                Font = new Font("Arial", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            AcceptButton = btnLogin;
            btnLogin.Click += (s, e) => AttemptLogin();

            cardPanel.Controls.AddRange(new Control[]
            {
                lblTitle, lblSubtitle,
                lblUser, txtUsername,
                lblPass, txtPassword,
                btnLogin
            });

            Controls.Add(cardPanel);
        }

        private void CenterAndScaleCard()
        {
            if (cardPanel == null) return;

            int cardWidth = Math.Min(Math.Max(360, ClientSize.Width - 80), 540);
            int cardHeight = Math.Min(Math.Max(340, ClientSize.Height - 80), 420);

            int cardX = (ClientSize.Width - cardWidth) / 2;
            int cardY = (ClientSize.Height - cardHeight) / 2;

            cardPanel.Location = new Point(Math.Max(15, cardX), Math.Max(15, cardY));
            cardPanel.Size = new Size(cardWidth, cardHeight);

            float scale = Math.Max(0.95f, Math.Min(1.35f, cardWidth / 440f));
            int pad = 28;
            int innerW = cardWidth - (pad * 2);

            lblTitle.Font = new Font("Arial", 20f * scale, FontStyle.Bold);
            lblTitle.SetBounds(pad, 22, innerW, (int)(36 * scale));

            lblSubtitle.Font = new Font("Arial", 11f * scale, FontStyle.Regular);
            lblSubtitle.SetBounds(pad, lblTitle.Bottom + 2, innerW, (int)(24 * scale));

            int y = lblSubtitle.Bottom + 24;
            int inputH = (int)(36 * scale);
            int btnH = (int)(44 * scale);

            lblUser.Font = new Font("Arial", 11f * scale, FontStyle.Bold);
            lblUser.Location = new Point(pad, y);
            y += lblUser.Height + 6;

            txtUsername.Font = new Font("Arial", 11.5f * scale);
            txtUsername.SetBounds(pad, y, innerW, inputH);
            y += inputH + 16;

            lblPass.Font = new Font("Arial", 11f * scale, FontStyle.Bold);
            lblPass.Location = new Point(pad, y);
            y += lblPass.Height + 6;

            txtPassword.Font = new Font("Arial", 11.5f * scale);
            txtPassword.SetBounds(pad, y, innerW, inputH);
            y += inputH + 26;

            btnLogin.Font = new Font("Arial", 12f * scale, FontStyle.Bold);
            btnLogin.SetBounds(pad, y, innerW, btnH);
        }

        private void AttemptLogin()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = DatabaseHelper.GetDataTable(
                    "SELECT Id, FullName, Role, Status FROM Users WHERE Username = @Username AND Password = @Password",
                    new SqlParameter("@Username", username),
                    new SqlParameter("@Password", password)
                );

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string status = dt.Rows[0]["Status"]?.ToString() ?? "نشط";
                if (status == "متوقف")
                {
                    MessageBox.Show("هذا الحساب متوقف حالياً، يرجى مراجعة مدير النظام.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.Hide();
                using MainMenu menu = new MainMenu();
                menu.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تسجيل الدخول:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}