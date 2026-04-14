using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace task6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetPlaceholder(textBoxTitle, "Введите название книги");
            SetPlaceholder(textBoxAuthor, "Введите автора");
            SetPlaceholder(textBoxYear, "Введите год издания");

            SetPlaceholder(textBoxAccount, "Введите номер аккаунта");
            SetPlaceholder(textBoxAmount, "Введите сумму");
        }
        void SetPlaceholder(System.Windows.Forms.TextBox tb, string text)
        {
            tb.Text = text;
            tb.ForeColor = Color.Gray;

            tb.Enter += (s, e) =>
            {
                if (tb.Text == text)
                {
                    tb.Text = "";
                    tb.ForeColor = Color.Black;
                }
            };

            tb.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = text;
                    tb.ForeColor = Color.Gray;
                }
            };
        }

        private void buttonBook_Click(object sender, EventArgs e)
        {
            Book book = new Book();

            book.title = textBoxTitle.Text;
            book.author = textBoxAuthor.Text;

            if (!int.TryParse(textBoxYear.Text, out int year))
            {
                MessageBox.Show("Введите год!");
                return;
            }

            book.year = year;

            labelBook.Text =
                book.DisplayInfo() + "\n" +
                $"Отдельно: {book.title}, {book.author}, {book.year}";
        }
        BankAccount account = new BankAccount();

        private void buttonDeposit_Click(object sender, EventArgs e)
        {
            account.accountNumber = textBoxAccount.Text;

            if (!double.TryParse(textBoxAmount.Text, out double amount))
            {
                MessageBox.Show("Введите сумму!");
                return;
            }

            labelBank.Text = account.Deposit(amount);
        }

        private void buttonWithdraw_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBoxAmount.Text, out double amount))
            {
                MessageBox.Show("Введите сумму!");
                return;
            }

            labelBank.Text = account.Withdraw(amount);
        }

        private void buttonPoint_Click(object sender, EventArgs e)
        {
            Point p1 = new Point();
            p1.X = 2;
            p1.Y = 3;

            Point p2;
            p2.X = 5;
            p2.Y = 7;

            p1.Move(5, -3);

            labelPoint.Text =
                p1.PrintCoordinates() + "\n" +
                p2.PrintCoordinates();
        }
    }
}
