namespace process_hw_winforms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox processTable;
        private Button updateProcessList;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.processTable = new System.Windows.Forms.TextBox();
            this.updateProcessList = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // processTable
            // 
            this.processTable.Multiline = true;
            this.processTable.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.processTable.Location = new System.Drawing.Point(12, 12);
            this.processTable.Size = new System.Drawing.Size(560, 400);
            this.processTable.Font = new System.Drawing.Font("Consolas", 10);
            // 
            // updateProcessList
            // 
            this.updateProcessList.Location = new System.Drawing.Point(12, 420);
            this.updateProcessList.Size = new System.Drawing.Size(180, 30);
            this.updateProcessList.Text = "Обновить процессы";
            this.updateProcessList.Click += new System.EventHandler(this.updateProcessList_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.processTable);
            this.Controls.Add(this.updateProcessList);
            this.Text = "Процессы и DLL-инфо";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
