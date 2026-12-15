using System;
using System.Collections.Generic;
using System.Text;

namespace LAB12
{
    public partial class FormAdd : Form
    {
        public Contact NewContact { get; private set; } = null!;
        public FormAdd()
        {
            this.Text = "Добавление контакта";
            this.Size = new Size(600, 400);

            Label labelName = new Label();
            labelName.Text = "Имя:";
            labelName.Location = new Point(30, 30);
            labelName.AutoSize = true;
            this.Controls.Add(labelName);

            TextBox textBoxName = new TextBox();
            textBoxName.Name = "textBoxName";
            textBoxName.Location = new Point(140, 27);
            textBoxName.Width = 220;
            this.Controls.Add(textBoxName);

            Label labelCity = new Label();
            labelCity.Text = "Город:";
            labelCity.Location = new Point(30, 80);
            labelCity.AutoSize = true;
            this.Controls.Add(labelCity);

            TextBox textBoxCity = new TextBox();
            textBoxCity.Name = "textBoxCity";
            textBoxCity.Location = new Point(140, 77);
            textBoxCity.Width = 220;
            this.Controls.Add(textBoxCity);

            Label labelPhone = new Label();
            labelPhone.Text = "Телефон:";
            labelPhone.Location = new Point(30, 130);
            labelPhone.AutoSize = true;
            this.Controls.Add(labelPhone);

            TextBox textBoxPhone = new TextBox();
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Location = new Point(140, 127);
            textBoxPhone.Width = 220;
            this.Controls.Add(textBoxPhone);

            Button buttonAdd = new Button();
            buttonAdd.Text = "Добавить";
            buttonAdd.Location = new Point(65, 200);
            buttonAdd.AutoSize = true;
            this.Controls.Add(buttonAdd);

            Button buttonCancel = new Button();
            buttonCancel.Text = "Отмена";
            buttonCancel.Location = new Point(170, 200);
            buttonCancel.AutoSize = true;
            this.Controls.Add(buttonCancel);

            buttonAdd.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBoxName.Text))
                {
                    MessageBox.Show("Введите имя контакта.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxName.Focus();
                    return;
                }

                NewContact = new Contact
                {
                    Name = Controls["textBoxName"].Text,
                    City = Controls["textBoxCity"].Text,
                    Phone = Controls["textBoxPhone"].Text
                };

                DialogResult = DialogResult.OK;
                Close();
            };

            buttonCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

        }
    }
}
