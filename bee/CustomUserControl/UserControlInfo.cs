using bee.Forms;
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

namespace bee.CustomUserControl
{
    public partial class UserControlInfo : UserControl
    {
        private Guest _guest;
        public UserControlInfo(Guest guest)
        {
            InitializeComponent();
            _guest = guest;
            FillFields();
        }

        private void FillFields()
        {
            if (_guest != null)
            {
                FIOLabel.Text += _guest.FullName.ToString();
                GenderLabel.Text += _guest.Gender.GenderName.ToString();
                BirthDateLabel.Text += Convert.ToDateTime(_guest.Birthday).ToString("dd.MM.yyyy");
                StopQuantityabel.Text += Program.context.History.Where(p => p.GuestId == _guest.IdGuest).ToList().Count.ToString();
                StatusLabel.Text += _guest.Status.StatusName.ToString();
            }
        }

        private void FIOLabel_Click(object sender, EventArgs e)
        {
            CreateUpdateForm createUpdateForm = new CreateUpdateForm(_guest);
            DialogResult isSaved = createUpdateForm.ShowDialog();

            if (isSaved == DialogResult.OK)
            {
                MainForm mainForm = (MainForm)this.Parent.Parent.Parent.Parent;
                mainForm.RefreshGuestList();
            }
        }

        private void HistoryButton_Click(object sender, EventArgs e)
        {
            HistoryForm historyForm = new HistoryForm(_guest);
            historyForm.ShowDialog();
        }
    }
}
