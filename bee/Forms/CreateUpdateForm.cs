using bee.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bee.Forms
{
    public partial class CreateUpdateForm : Form
    {
        private Guest _guest;
        public CreateUpdateForm()
        {
            InitializeComponent();
            _guest = new Guest();
            this.TitleLabel.Text = "Создание гостя";
            this.Text = "Создание гостя";
            genderIdComboBox.SelectedIndex = -1;
            statusIdComboBox.SelectedIndex = -1;
            birthdayDateTimePicker.MaxDate = DateTime.Now;
        }

        public CreateUpdateForm(Guest guest)
        {
            InitializeComponent();
            _guest = guest;
            this.TitleLabel.Text = "Редактирование гостя";
            this.Text = "Редактирование гостя";
        }

        

        private void CreateUpdateForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "beeDataSet.Gender". При необходимости она может быть перемещена или удалена.
            this.genderTableAdapter.Fill(this.beeDataSet.Gender);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "beeDataSet.Status". При необходимости она может быть перемещена или удалена.
            this.statusTableAdapter.Fill(this.beeDataSet.Status);
            if (_guest.IdGuest != 0)
            {
                fullNameTextBox.Text = _guest.FullName;
                birthdayDateTimePicker.Value = _guest.Birthday.Date;
                genderIdComboBox.SelectedValue = _guest.GenderId;
                statusIdComboBox.SelectedValue = _guest.StatusId;
            }

        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            

            if (ValidateFields())
            {
                // Сохранение данных
                _guest.FullName = fullNameTextBox.Text;
                _guest.Birthday = birthdayDateTimePicker.Value;
                _guest.GenderId = (int)genderIdComboBox.SelectedValue;
                _guest.StatusId = (int)statusIdComboBox.SelectedValue;
                if (_guest.IdGuest == 0)
                { 
                    Program.context.Guest.Add(_guest);
                }
                Program.context.SaveChanges();
                this.DialogResult = DialogResult.OK;
                
            }
        
        }

        private bool ValidateFields()
        {
            if (fullNameTextBox.Text.Length <= 3)
            {
                MessageBox.Show("ФИО должно быть больше 3 символов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            } 
            if (genderIdComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите пол", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (statusIdComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите статус", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (birthdayDateTimePicker.Value > DateTime.Now)
            {
                MessageBox.Show("Дата рождения не может быть в будущем", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        
        }
    }
}
