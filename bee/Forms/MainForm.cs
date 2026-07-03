using bee.CustomUserControl;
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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            FillGuestList();
        }

        private void FillGuestList()
        {
            List<Guest> guests = Program.context.Guest.ToList();
            foreach (Guest guest in guests) { 
                var gue = new UserControlInfo(guest);
                flowLayoutPanel1.Controls.Add(gue);
            }

        }

        public void RefreshGuestList()
        {
            splitContainer1.Panel2.Controls[0].Controls.Clear();
            FillGuestList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateUpdateForm createUpdateForm = new CreateUpdateForm();
            DialogResult result = createUpdateForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                RefreshGuestList();
            }
        }
    }
}
