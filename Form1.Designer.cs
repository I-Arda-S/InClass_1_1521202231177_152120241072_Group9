namespace InClass_1_1521202231177_152120241072_Group9
{
    partial class Form1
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
            if(disposing && (components != null))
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
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnMul = new System.Windows.Forms.Button();
            this.btnSub = new System.Windows.Forms.Button();
            this.btnDiv = new System.Windows.Forms.Button();
            this.lbl = new System.Windows.Forms.Label();
            this.txtBox = new System.Windows.Forms.TextBox();
            this.txtBox2 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAdd.Location = new System.Drawing.Point(112, 233);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 30);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Addtition";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnAdd.MouseEnter += new System.EventHandler(this.btnAdd_MouseEnter);
            this.btnAdd.MouseLeave += new System.EventHandler(this.btnAdd_MouseLeave);
            // 
            // btnMul
            // 
            this.btnMul.Location = new System.Drawing.Point(112, 161);
            this.btnMul.Name = "btnMul";
            this.btnMul.Size = new System.Drawing.Size(110, 30);
            this.btnMul.TabIndex = 1;
            this.btnMul.Text = "Multiplication";
            this.btnMul.UseVisualStyleBackColor = true;
            this.btnMul.Click += new System.EventHandler(this.btnMul_Click);
            this.btnMul.MouseEnter += new System.EventHandler(this.btnMul_MouseEnter);
            this.btnMul.MouseLeave += new System.EventHandler(this.btnMul_MouseLeave);
            // 
            // btnSub
            // 
            this.btnSub.Location = new System.Drawing.Point(112, 197);
            this.btnSub.Name = "btnSub";
            this.btnSub.Size = new System.Drawing.Size(110, 30);
            this.btnSub.TabIndex = 2;
            this.btnSub.Text = "Substract";
            this.btnSub.UseVisualStyleBackColor = true;
            this.btnSub.Click += new System.EventHandler(this.btnSub_Click);
            this.btnSub.MouseEnter += new System.EventHandler(this.btnSub_MouseEnter);
            this.btnSub.MouseLeave += new System.EventHandler(this.btnSub_MouseLeave);
            // 
            // btnDiv
            // 
            this.btnDiv.Location = new System.Drawing.Point(112, 125);
            this.btnDiv.Name = "btnDiv";
            this.btnDiv.Size = new System.Drawing.Size(110, 30);
            this.btnDiv.TabIndex = 3;
            this.btnDiv.Text = "Division";
            this.btnDiv.UseVisualStyleBackColor = true;
            this.btnDiv.Click += new System.EventHandler(this.btnDiv_Click);
            this.btnDiv.MouseEnter += new System.EventHandler(this.btnDiv_MouseEnter);
            this.btnDiv.MouseLeave += new System.EventHandler(this.btnDiv_MouseLeave);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl.Location = new System.Drawing.Point(108, 88);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(180, 20);
            this.lbl.TabIndex = 4;
            this.lbl.Text = "2 sayi girip islem secin";
            // 
            // txtBox
            // 
            this.txtBox.Location = new System.Drawing.Point(329, 63);
            this.txtBox.Name = "txtBox";
            this.txtBox.Size = new System.Drawing.Size(197, 22);
            this.txtBox.TabIndex = 5;
            this.txtBox.TextChanged += new System.EventHandler(this.txtBox_TextChanged);
            // 
            // txtBox2
            // 
            this.txtBox2.Location = new System.Drawing.Point(112, 63);
            this.txtBox2.Name = "txtBox2";
            this.txtBox2.Size = new System.Drawing.Size(197, 22);
            this.txtBox2.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtBox2);
            this.Controls.Add(this.txtBox);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.btnDiv);
            this.Controls.Add(this.btnSub);
            this.Controls.Add(this.btnMul);
            this.Controls.Add(this.btnAdd);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnMul;
        private System.Windows.Forms.Button btnSub;
        private System.Windows.Forms.Button btnDiv;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.TextBox txtBox;
        private System.Windows.Forms.TextBox txtBox2;
    }
}

