namespace WinFormsApp43
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnregister = new Button();
            btnstudentlist = new Button();
            SuspendLayout();
            // 
            // btnregister
            // 
            btnregister.FlatStyle = FlatStyle.Popup;
            btnregister.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnregister.Location = new Point(137, 177);
            btnregister.Name = "btnregister";
            btnregister.Size = new Size(276, 52);
            btnregister.TabIndex = 0;
            btnregister.Text = " REGISTER STUDENT";
            btnregister.UseVisualStyleBackColor = true;
            // 
            // btnstudentlist
            // 
            btnstudentlist.FlatStyle = FlatStyle.Popup;
            btnstudentlist.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnstudentlist.Location = new Point(436, 177);
            btnstudentlist.Name = "btnstudentlist";
            btnstudentlist.Size = new Size(276, 52);
            btnstudentlist.TabIndex = 1;
            btnstudentlist.Text = "STUDENT LIST";
            btnstudentlist.UseVisualStyleBackColor = true;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnstudentlist);
            Controls.Add(btnregister);
            Name = "Dashboard";
            Text = "Dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnregister;
        private Button btnstudentlist;
    }
}