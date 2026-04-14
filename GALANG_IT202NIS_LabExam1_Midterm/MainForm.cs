using System;
using System.Windows.Forms;

namespace GALANG_IT202NIS_LabExam1_Midterm
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void mnuPOSInc_Click(object sender, EventArgs e)
        {
            Example2 newMDIChild = new Example2();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void mnuPOSOrdering_Click(object sender, EventArgs e)
        {
            Example4 newMDIChild = new Example4();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void mnuSimplePOS_Click(object sender, EventArgs e)
        {
            Example1 newMDIChild = new Example1();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuAdminPOSInc_Click(object sender, EventArgs e)
        {
            POS_Admin posAdmin = new POS_Admin();
            posAdmin.MdiParent = this;
            posAdmin.Show();
        }

        private void mnuAdminPOSOrdering_Click(object sender, EventArgs e)
        {
            OrderingPOS_Admin orderAdmin = new OrderingPOS_Admin();
            orderAdmin.MdiParent = this;
            orderAdmin.Show();
        }

        private void mnuUserAccountPage_Click(object sender, EventArgs e)
        {
            User_AccountFrm newMDIChild = new User_AccountFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void mnuPayrollApp_Click(object sender, EventArgs e)
        {
            ExamplePayroll newMDIChild = new ExamplePayroll();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void mnuEmpRegistration_Click(object sender, EventArgs e)
        {
            ExampleEmp newMDIChild = new ExampleEmp();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void mnuSalesReports_Click(object sender, EventArgs e)
        {
            ExampleReport newMDIChild = new ExampleReport("Sales Reports");
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }
        private void mnuProductReports_Click(object sender, EventArgs e)
        {
            ExampleReport newMDIChild = new ExampleReport("Product Reports");
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }
        private void mnuEmployeesReports_Click(object sender, EventArgs e)
        {
            ExampleReport newMDIChild = new ExampleReport("Employees Reports");
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }
        private void mnuPayrollReports_Click(object sender, EventArgs e)
        {
            ExampleReport newMDIChild = new ExampleReport("Payroll Reports");
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }
        private void mnuUserReports_Click(object sender, EventArgs e)
        {
            ExampleReport newMDIChild = new ExampleReport("User Reports");
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void mnuTileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void mnuTileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }

    public class Example1 : Form
    {
        public Example1() { Text = "Simple POS"; Size = new System.Drawing.Size(600, 400); }
    }

    public class Example2 : Form
    {
        public Example2() { Text = "4Jee POS Inc."; Size = new System.Drawing.Size(600, 400); }
    }

    public class Example4 : Form
    {
        public Example4() { Text = "4Jee POS Ordering"; Size = new System.Drawing.Size(600, 400); }
    }

    public class POS_Admin : Form
    {
        public POS_Admin() { Text = "POS Admin - 4Jee POS Inc."; Size = new System.Drawing.Size(600, 400); }
    }

    public class OrderingPOS_Admin : Form
    {
        public OrderingPOS_Admin() { Text = "POS Admin - 4Jee POS Ordering"; Size = new System.Drawing.Size(600, 400); }
    }

    public class User_AccountFrm : Form
    {
        public User_AccountFrm() { Text = "User Account Page"; Size = new System.Drawing.Size(600, 400); }
    }

    public class ExamplePayroll : Form
    {
        public ExamplePayroll() { Text = "Payroll Application"; Size = new System.Drawing.Size(600, 400); }
    }

    public class ExampleEmp : Form
    {
        public ExampleEmp() { Text = "Employee Registration Page"; Size = new System.Drawing.Size(600, 400); }
    }

    public class ExampleReport : Form
    {
        public ExampleReport(string title) { Text = title; Size = new System.Drawing.Size(600, 400); }
    }
}
