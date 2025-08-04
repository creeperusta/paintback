namespace paintback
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
            this.Backedcolor = new System.Windows.Forms.ColorDialog();
            this.Colorbutton = new System.Windows.Forms.Button();
            this.Colorcode = new System.Windows.Forms.Label();
            this.Colorname = new System.Windows.Forms.Label();
            this.colorred = new System.Windows.Forms.Label();
            this.colorblue = new System.Windows.Forms.Label();
            this.colorgreen = new System.Windows.Forms.Label();
            this.colorAnly = new System.Windows.Forms.Panel();
            this.colorAnly.SuspendLayout();
            this.SuspendLayout();
            // 
            // Colorbutton
            // 
            this.Colorbutton.CausesValidation = false;
            this.Colorbutton.Location = new System.Drawing.Point(268, 80);
            this.Colorbutton.Name = "Colorbutton";
            this.Colorbutton.Size = new System.Drawing.Size(267, 60);
            this.Colorbutton.TabIndex = 0;
            this.Colorbutton.Text = "color code";
            this.Colorbutton.UseVisualStyleBackColor = true;
            this.Colorbutton.Click += new System.EventHandler(this.Color_Click);
            // 
            // Colorcode
            // 
            this.Colorcode.AutoSize = true;
            this.Colorcode.Font = new System.Drawing.Font("Noto Sans Hebrew", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Colorcode.Location = new System.Drawing.Point(87, 38);
            this.Colorcode.Name = "Colorcode";
            this.Colorcode.Size = new System.Drawing.Size(47, 33);
            this.Colorcode.TabIndex = 1;
            this.Colorcode.Text = "##";
            // 
            // Colorname
            // 
            this.Colorname.AutoSize = true;
            this.Colorname.Font = new System.Drawing.Font("Sitka Small", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Colorname.Location = new System.Drawing.Point(63, 0);
            this.Colorname.Name = "Colorname";
            this.Colorname.Size = new System.Drawing.Size(89, 40);
            this.Colorname.TabIndex = 2;
            this.Colorname.Text = "Color";
            // 
            // colorred
            // 
            this.colorred.AutoSize = true;
            this.colorred.Font = new System.Drawing.Font("Consolas", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colorred.Location = new System.Drawing.Point(36, 71);
            this.colorred.Name = "colorred";
            this.colorred.Size = new System.Drawing.Size(31, 34);
            this.colorred.TabIndex = 3;
            this.colorred.Text = "0";
            // 
            // colorblue
            // 
            this.colorblue.AutoSize = true;
            this.colorblue.Font = new System.Drawing.Font("Consolas", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colorblue.Location = new System.Drawing.Point(87, 71);
            this.colorblue.Name = "colorblue";
            this.colorblue.Size = new System.Drawing.Size(31, 34);
            this.colorblue.TabIndex = 4;
            this.colorblue.Text = "0";
            // 
            // colorgreen
            // 
            this.colorgreen.AutoSize = true;
            this.colorgreen.Font = new System.Drawing.Font("Consolas", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colorgreen.Location = new System.Drawing.Point(144, 71);
            this.colorgreen.Name = "colorgreen";
            this.colorgreen.Size = new System.Drawing.Size(31, 34);
            this.colorgreen.TabIndex = 5;
            this.colorgreen.Text = "0";
            // 
            // colorAnly
            // 
            this.colorAnly.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.colorAnly.Controls.Add(this.Colorname);
            this.colorAnly.Controls.Add(this.colorgreen);
            this.colorAnly.Controls.Add(this.Colorcode);
            this.colorAnly.Controls.Add(this.colorblue);
            this.colorAnly.Controls.Add(this.colorred);
            this.colorAnly.ForeColor = System.Drawing.Color.Coral;
            this.colorAnly.Location = new System.Drawing.Point(295, 160);
            this.colorAnly.Name = "colorAnly";
            this.colorAnly.Size = new System.Drawing.Size(240, 152);
            this.colorAnly.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.colorAnly);
            this.Controls.Add(this.Colorbutton);
            this.Name = "Form1";
            this.Text = "Form1";
            this.colorAnly.ResumeLayout(false);
            this.colorAnly.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ColorDialog Backedcolor;
        private System.Windows.Forms.Button Colorbutton;
        private System.Windows.Forms.Label Colorcode;
        private System.Windows.Forms.Label Colorname;
        private System.Windows.Forms.Label colorred;
        private System.Windows.Forms.Label colorblue;
        private System.Windows.Forms.Label colorgreen;
        private System.Windows.Forms.Panel colorAnly;
    }
}

