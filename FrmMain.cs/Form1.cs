using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Drawing;

namespace FrmMain
{
    public partial class Form1 : Form
    {
        private readonly List<string> _articles = new()
        {
            "Article00","Article01","Article02","Article03",
            "Article05","Article06","Article07","Article08","Article09",
            "Article10","Article11","Article12","Article13","Article14","Article15",
            "Article16","Article17","Article18","Article19","Article20",
            "Article21","Article22","Article23","Article24","Article25"
        };

        public Form1()
        {
            InitializeComponent();

            // giao diện cơ bản
            this.Text = "FrmMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(1000, 600);

            BuildButtonsUI(); // ✅ tạo UI 25 button
        }

        private void BuildButtonsUI()
        {
            // Xóa control cũ (nếu có)
            this.Controls.Clear();

            // TableLayoutPanel để xếp lưới đẹp 5x5
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 5,
                Padding = new Padding(30),
            };

            for (int c = 0; c < 5; c++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));

            for (int r = 0; r < 5; r++)
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));

            // Tạo 25 button
            for (int i = 0; i < 25; i++)
            {
                var btn = new Button
                {
                    Text = _articles[i],
                    Tag = _articles[i],
                    Dock = DockStyle.Fill,
                    Margin = new Padding(18),
                    Font = new Font("Segoe UI", 10F, FontStyle.Regular)
                };
                btn.Click += ArticleButton_Click;

                table.Controls.Add(btn, i % 5, i / 5);
            }

            this.Controls.Add(table);
        }

        private void ArticleButton_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            string projName = btn.Tag?.ToString();
            if (!string.IsNullOrWhiteSpace(projName))
                OpenArticleForm(projName);
        }

        private void OpenArticleForm(string projName)
        {
            try
            {
                // Load assembly theo tên project (Article00..)
                var asm = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == projName)
                    ?? Assembly.Load(projName);

                // Mặc định: ArticleXX.Form1
                Type formType = asm.GetType($"{projName}.Form1")
                               ?? asm.GetTypes().FirstOrDefault(t => typeof(Form).IsAssignableFrom(t) && !t.IsAbstract);

                if (formType == null)
                {
                    MessageBox.Show($"Không tìm thấy Form trong {projName}.", "Lỗi");
                    return;
                }

                Form frm = (Form)Activator.CreateInstance(formType);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show(); // mở cửa sổ riêng
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Mở {projName} lỗi:\n{ex.Message}", "Lỗi");
            }
        }
    }
}
