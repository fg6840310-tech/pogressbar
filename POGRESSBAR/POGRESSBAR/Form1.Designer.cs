namespace POGRESSBAR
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txttimer = new TextBox();
            btniniciar = new Button();
            btndetener = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            progressBar1 = new ProgressBar();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(118, 148);
            label1.Name = "label1";
            label1.Size = new Size(108, 25);
            label1.TabIndex = 0;
            label1.Text = "CONTADOR";
            // 
            // txttimer
            // 
            txttimer.Location = new Point(263, 142);
            txttimer.Name = "txttimer";
            txttimer.ReadOnly = true;
            txttimer.Size = new Size(356, 31);
            txttimer.TabIndex = 1;
            // 
            // btniniciar
            // 
            btniniciar.Location = new Point(255, 306);
            btniniciar.Name = "btniniciar";
            btniniciar.Size = new Size(195, 34);
            btniniciar.TabIndex = 2;
            btniniciar.Text = "Iniciar o continuar";
            btniniciar.UseVisualStyleBackColor = true;
            btniniciar.Click += btniniciar_Click_1;
            // 
            // btndetener
            // 
            btndetener.Location = new Point(507, 306);
            btndetener.Name = "btndetener";
            btndetener.Size = new Size(112, 34);
            btndetener.TabIndex = 3;
            btndetener.Text = "Detener";
            btndetener.UseVisualStyleBackColor = true;
            btndetener.Click += btndetener_Click_1;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick_1;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(255, 204);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(364, 34);
            progressBar1.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 347);
            Controls.Add(progressBar1);
            Controls.Add(btndetener);
            Controls.Add(btniniciar);
            Controls.Add(txttimer);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Pogressbar";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txttimer;
        private Button btniniciar;
        private Button btndetener;
        private System.Windows.Forms.Timer timer1;
        private ProgressBar progressBar1;
    }
}
