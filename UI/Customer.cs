using DalApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class Customer : Form
    {

        private BlApi.IBl _bl = BlApi.Factory.Get();
        public Customer()
        {
            InitializeComponent();
        }

        private void Sava_Click(object sender, EventArgs e)
        {
            Order newForm;
            string name = null;
            //אם לא לחצו על הכפתור סתם בלי להכניס מספר זהות
            //במקרה אחר-לא יקרה כלום
            if (IdCustomer.Text != string.Empty)
            {
                bool isClub = _bl.ICustomer.isCustomerExist(int.Parse(IdCustomer.Text));
                if (isClub)
                {
                    name = _bl.ICustomer.Read(int.Parse(IdCustomer.Text)).CustName;
                }
                //פתיחת חלון ההזמנה
                newForm = new Order(isClub, name);
                newForm.Show();
                Close();
            }
        }
    }
}
