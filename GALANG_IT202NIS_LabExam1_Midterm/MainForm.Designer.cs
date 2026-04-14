namespace GALANG_IT202NIS_LabExam1_Midterm
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1           = new System.Windows.Forms.MenuStrip();
            this.toolStrip1           = new System.Windows.Forms.ToolStrip();

            // Top-level menus
            this.mnuCashier           = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAdministrator     = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUserAccount       = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPayroll           = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEmployee          = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports           = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWindow            = new System.Windows.Forms.ToolStripMenuItem();

            // POS Cashier submenus
            this.mnuPOSInc            = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPOSOrdering       = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSimplePOS         = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout            = new System.Windows.Forms.ToolStripMenuItem();

            // POS Administrator submenus
            this.mnuAdminPOSInc       = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAdminPOSOrdering  = new System.Windows.Forms.ToolStripMenuItem();

            // User Account submenu
            this.mnuUserAccountPage   = new System.Windows.Forms.ToolStripMenuItem();

            // Payroll submenu
            this.mnuPayrollApp        = new System.Windows.Forms.ToolStripMenuItem();

            // Employee Information submenu
            this.mnuEmpRegistration   = new System.Windows.Forms.ToolStripMenuItem();

            // Reports submenus
            this.mnuSalesReports      = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProductReports    = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEmpReports        = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPayrollReports    = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUserReports       = new System.Windows.Forms.ToolStripMenuItem();

            // Window submenus
            this.mnuTileVertical      = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTileHorizontal    = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCascade           = new System.Windows.Forms.ToolStripMenuItem();

            // ToolStrip buttons
            this.tsBtnPOS1            = new System.Windows.Forms.ToolStripButton();
            this.tsBtnPOS2            = new System.Windows.Forms.ToolStripButton();

            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();

            // ══════════════════════════════════════
            //  MENUSTRIP
            // ══════════════════════════════════════
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                mnuCashier, mnuAdministrator, mnuUserAccount,
                mnuPayroll, mnuEmployee, mnuReports, mnuWindow
            });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name     = "menuStrip1";
            this.menuStrip1.Size     = new System.Drawing.Size(1100, 24);
            this.menuStrip1.Text     = "menuStrip1";

            // ── POS Cashier ──
            this.mnuCashier.Text = "POS Cashier";
            this.mnuCashier.Name = "mnuCashier";

            this.mnuPOSInc.Text      = "4Jee POS Inc.";
            this.mnuPOSInc.Name      = "mnuPOSInc";
            this.mnuPOSOrdering.Text = "4Jee POS Ordering";
            this.mnuPOSOrdering.Name = "mnuPOSOrdering";
            this.mnuSimplePOS.Text   = "Simple POS";
            this.mnuSimplePOS.Name   = "mnuSimplePOS";
            this.mnuLogout.Text      = "Logout";
            this.mnuLogout.Name      = "mnuLogout";

            this.mnuCashier.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                mnuPOSInc, mnuPOSOrdering, mnuSimplePOS, mnuLogout
            });
            this.mnuPOSInc.Click      += new System.EventHandler(this.mnuPOSInc_Click);
            this.mnuPOSOrdering.Click += new System.EventHandler(this.mnuPOSOrdering_Click);
            this.mnuSimplePOS.Click   += new System.EventHandler(this.mnuSimplePOS_Click);
            this.mnuLogout.Click      += new System.EventHandler(this.mnuLogout_Click);

            // ── POS Administrator ──
            this.mnuAdministrator.Text = "POS Administrator";
            this.mnuAdministrator.Name = "mnuAdministrator";

            this.mnuAdminPOSInc.Text      = "4Jee POS Inc.";
            this.mnuAdminPOSInc.Name      = "mnuAdminPOSInc";
            this.mnuAdminPOSOrdering.Text = "4Jee POS Ordering";
            this.mnuAdminPOSOrdering.Name = "mnuAdminPOSOrdering";

            this.mnuAdministrator.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                mnuAdminPOSInc, mnuAdminPOSOrdering
            });
            this.mnuAdminPOSInc.Click      += new System.EventHandler(this.mnuAdminPOSInc_Click);
            this.mnuAdminPOSOrdering.Click += new System.EventHandler(this.mnuAdminPOSOrdering_Click);

            // ── User Account ──
            this.mnuUserAccount.Text     = "User Account";
            this.mnuUserAccount.Name     = "mnuUserAccount";
            this.mnuUserAccountPage.Text = "User Account Page";
            this.mnuUserAccountPage.Name = "mnuUserAccountPage";
            this.mnuUserAccount.DropDownItems.Add(this.mnuUserAccountPage);
            this.mnuUserAccountPage.Click += new System.EventHandler(this.mnuUserAccountPage_Click);

            // ── Payroll ──
            this.mnuPayroll.Text     = "Payroll";
            this.mnuPayroll.Name     = "mnuPayroll";
            this.mnuPayrollApp.Text  = "Payroll Application";
            this.mnuPayrollApp.Name  = "mnuPayrollApp";
            this.mnuPayroll.DropDownItems.Add(this.mnuPayrollApp);
            this.mnuPayrollApp.Click += new System.EventHandler(this.mnuPayrollApp_Click);

            // ── Employee Information ──
            this.mnuEmployee.Text          = "Employee Information";
            this.mnuEmployee.Name          = "mnuEmployee";
            this.mnuEmpRegistration.Text   = "Employee Registration Page";
            this.mnuEmpRegistration.Name   = "mnuEmpRegistration";
            this.mnuEmployee.DropDownItems.Add(this.mnuEmpRegistration);
            this.mnuEmpRegistration.Click += new System.EventHandler(this.mnuEmpRegistration_Click);

            // ── Reports ──
            this.mnuReports.Text        = "Reports";
            this.mnuReports.Name        = "mnuReports";
            this.mnuSalesReports.Text   = "Sales Reports";
            this.mnuProductReports.Text = "Product Reports";
            this.mnuEmpReports.Text     = "Employees Reports";
            this.mnuPayrollReports.Text = "Payroll Reports";
            this.mnuUserReports.Text    = "User Reports";
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                mnuSalesReports, mnuProductReports, mnuEmpReports,
                mnuPayrollReports, mnuUserReports
            });
            this.mnuSalesReports.Click   += new System.EventHandler(this.mnuSalesReports_Click);
            this.mnuProductReports.Click += new System.EventHandler(this.mnuProductReports_Click);
            this.mnuEmpReports.Click     += new System.EventHandler(this.mnuEmployeesReports_Click);
            this.mnuPayrollReports.Click += new System.EventHandler(this.mnuPayrollReports_Click);
            this.mnuUserReports.Click    += new System.EventHandler(this.mnuUserReports_Click);

            // ── Window ──
            this.mnuWindow.Text         = "Window";
            this.mnuWindow.Name         = "mnuWindow";
            this.mnuTileVertical.Text   = "Tile Vertical";
            this.mnuTileHorizontal.Text = "Tile Horizontal";
            this.mnuCascade.Text        = "Cascade";
            this.mnuWindow.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                mnuTileVertical, mnuTileHorizontal, mnuCascade
            });
            this.mnuTileVertical.Click   += new System.EventHandler(this.mnuTileVertical_Click);
            this.mnuTileHorizontal.Click += new System.EventHandler(this.mnuTileHorizontal_Click);
            this.mnuCascade.Click        += new System.EventHandler(this.mnuCascade_Click);

            // ══════════════════════════════════════
            //  TOOLSTRIP
            // ══════════════════════════════════════
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                tsBtnPOS1, tsBtnPOS2
            });
            this.toolStrip1.Location     = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name         = "toolStrip1";
            this.toolStrip1.Size         = new System.Drawing.Size(1100, 25);
            this.tsBtnPOS1.Text          = "POS";
            this.tsBtnPOS1.Name          = "tsBtnPOS1";
            this.tsBtnPOS1.DisplayStyle  = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsBtnPOS2.Text          = "POS";
            this.tsBtnPOS2.Name          = "tsBtnPOS2";
            this.tsBtnPOS2.DisplayStyle  = System.Windows.Forms.ToolStripItemDisplayStyle.Text;

            // ══════════════════════════════════════
            //  FORM
            // ══════════════════════════════════════
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();

            this.ClientSize     = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.toolStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip  = this.menuStrip1;
            this.Name           = "MainForm";
            this.Text           = "MainFrm";
            this.WindowState    = System.Windows.Forms.FormWindowState.Maximized;
            this.StartPosition  = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;

        private System.Windows.Forms.ToolStripMenuItem mnuCashier;
        private System.Windows.Forms.ToolStripMenuItem mnuAdministrator;
        private System.Windows.Forms.ToolStripMenuItem mnuUserAccount;
        private System.Windows.Forms.ToolStripMenuItem mnuPayroll;
        private System.Windows.Forms.ToolStripMenuItem mnuEmployee;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem mnuWindow;

        private System.Windows.Forms.ToolStripMenuItem mnuPOSInc;
        private System.Windows.Forms.ToolStripMenuItem mnuPOSOrdering;
        private System.Windows.Forms.ToolStripMenuItem mnuSimplePOS;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;

        private System.Windows.Forms.ToolStripMenuItem mnuAdminPOSInc;
        private System.Windows.Forms.ToolStripMenuItem mnuAdminPOSOrdering;

        private System.Windows.Forms.ToolStripMenuItem mnuUserAccountPage;
        private System.Windows.Forms.ToolStripMenuItem mnuPayrollApp;
        private System.Windows.Forms.ToolStripMenuItem mnuEmpRegistration;

        private System.Windows.Forms.ToolStripMenuItem mnuSalesReports;
        private System.Windows.Forms.ToolStripMenuItem mnuProductReports;
        private System.Windows.Forms.ToolStripMenuItem mnuEmpReports;
        private System.Windows.Forms.ToolStripMenuItem mnuPayrollReports;
        private System.Windows.Forms.ToolStripMenuItem mnuUserReports;

        private System.Windows.Forms.ToolStripMenuItem mnuTileVertical;
        private System.Windows.Forms.ToolStripMenuItem mnuTileHorizontal;
        private System.Windows.Forms.ToolStripMenuItem mnuCascade;

        private System.Windows.Forms.ToolStripButton tsBtnPOS1;
        private System.Windows.Forms.ToolStripButton tsBtnPOS2;
    }
}
