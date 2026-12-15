using System.ComponentModel;
using static System.Windows.Forms.DataFormats;
namespace LAB12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Мои контакты";
            this.Size = new Size(1000, 800);

            DataGridView dataContacts = new DataGridView();
            dataContacts.Name = "dataContacts";
            dataContacts.Location = new Point(20, 20);
            dataContacts.Size = new Size(550, 200);
            dataContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(dataContacts);

            Button btnAdd = new Button();
            btnAdd.Text = "Добавить";
            btnAdd.AutoSize = true;
            btnAdd.Location = new Point(20, 240);
            btnAdd.Width = 100;
            this.Controls.Add(btnAdd);

            Button btnDetails = new Button();
            btnDetails.Text = "Подробности";
            btnDetails.AutoSize = true;
            btnDetails.Location = new Point(140, 240);
            btnDetails.Width = 100;
            this.Controls.Add(btnDetails);

            Button btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.AutoSize = true;
            btnDelete.Location = new Point(260, 240);
            btnDelete.Width = 100;
            this.Controls.Add(btnDelete);

            Label lblStatus = new Label();
            lblStatus.Text = "Готово";
            lblStatus.Location = new Point(20, 300);
            lblStatus.AutoSize = true;
            this.Controls.Add(lblStatus);

            BindingList<Contact> contacts = new BindingList<Contact>();
            contacts.Add(new Contact { Name = "Варвара", City = "Гродно", Phone = "+375291111222" });
            contacts.Add(new Contact { Name = "Мария", City = "Брест", Phone = "+375253344555" });
            contacts.Add(new Contact { Name = "Дарья", City = "Минск", Phone = "+375290000111" });

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = contacts;
            dataContacts.DataSource = bindingSource;

            btnAdd.Click += (sender, e) =>
            {
                FormAdd addForm = new FormAdd();
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    contacts.Add(addForm.NewContact);
                    MessageBox.Show("Контакт добавлен", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = "Контакт добавлен";
                }
            };

            btnDetails.Click += (s, e) =>
            {
                if (dataContacts.CurrentRow != null)
                {
                    Contact selected = dataContacts.CurrentRow.DataBoundItem as Contact;
                    FormDetail detailsForm = new FormDetail(selected);
                    detailsForm.Show();
                }
                else
                {
                    MessageBox.Show("Выберите контакт", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnDelete.Click += (s, e) =>
            {
                if (dataContacts.CurrentRow != null)
                {
                    Contact selected = dataContacts.CurrentRow.DataBoundItem as Contact;

                    DialogResult res = MessageBox.Show($"Удалить {selected.Name}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (res == DialogResult.Yes)
                    {
                        contacts.Remove(selected);
                        MessageBox.Show("Контакт удален", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblStatus.Text = "Контакт удален";
                    }
                }
                else
                {
                    MessageBox.Show("Выберите контакт", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
        }
    }     
}
