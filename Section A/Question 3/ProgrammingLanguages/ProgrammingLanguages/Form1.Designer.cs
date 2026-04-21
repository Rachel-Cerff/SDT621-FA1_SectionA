namespace ProgrammingLanguages
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lboxPrograms = new ListBox();
            txtLanguage = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            lblMessage = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(40, 32);
            label1.Name = "label1";
            label1.Size = new Size(394, 30);
            label1.TabIndex = 0;
            label1.Text = "My Favourite Programming Languages";
            // 
            // lboxPrograms
            // 
            lboxPrograms.FormattingEnabled = true;
            lboxPrograms.Location = new Point(40, 85);
            lboxPrograms.Name = "lboxPrograms";
            lboxPrograms.Size = new Size(394, 79);
            lboxPrograms.TabIndex = 1;
            lboxPrograms.SelectedIndexChanged += lboxPrograms_SelectedIndexChanged;
            // 
            // txtLanguage
            // 
            txtLanguage.ForeColor = SystemColors.ScrollBar;
            txtLanguage.Location = new Point(40, 179);
            txtLanguage.Name = "txtLanguage";
            txtLanguage.Size = new Size(394, 23);
            txtLanguage.TabIndex = 2;
            txtLanguage.Text = "Enter Programming Language";
            txtLanguage.TextChanged += txtLanguage_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Blue;
            btnAdd.Font = new Font("Constantia", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.Control;
            btnAdd.Location = new Point(40, 218);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Language";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.Red;
            btnRemove.Font = new Font("Constantia", 9.75F, FontStyle.Bold);
            btnRemove.ForeColor = SystemColors.Control;
            btnRemove.Location = new Point(156, 218);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(98, 23);
            btnRemove.TabIndex = 4;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(44, 266);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(53, 15);
            lblMessage.TabIndex = 5;
            lblMessage.Text = "Message";
            lblMessage.Click += lblMessage_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(498, 338);
            Controls.Add(lblMessage);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(txtLanguage);
            Controls.Add(lboxPrograms);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Favourtie Programming Languages";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lboxPrograms;
        private TextBox txtLanguage;
        private Button btnAdd;
        private Button btnRemove;
        private Label lblMessage;
    }
}
