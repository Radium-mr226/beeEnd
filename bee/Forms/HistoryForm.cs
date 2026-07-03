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
    public partial class HistoryForm : Form
    {
        
        private Guest _guest;
        public HistoryForm(Guest guest)
        {
            InitializeComponent();
            _guest = guest;
        }

       

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "beeDataSet.Hotel". При необходимости она может быть перемещена или удалена.
            this.hotelTableAdapter.Fill(this.beeDataSet.Hotel);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "beeDataSet.Room". При необходимости она может быть перемещена или удалена.
            this.roomTableAdapter.Fill(this.beeDataSet.Room);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "beeDataSet.Guest". При необходимости она может быть перемещена или удалена.
            this.guestTableAdapter.Fill(this.beeDataSet.Guest);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "beeDataSet.History". При необходимости она может быть перемещена или удалена.
            this.historyTableAdapter.Fill(this.beeDataSet.History);

            

            historyBindingSource.DataSource = Program.context.History.Where(p => p.GuestId == _guest.IdGuest).ToList();
            historyDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ViewName",
                HeaderText = "Отель"
            });
            TitleLabel.Text = _guest.FullName;

        }
    }
}
