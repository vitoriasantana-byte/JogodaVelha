namespace JogoDaVelha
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            GroupBox1 = new GroupBox();
            txtJogador2 = new TextBox();
            txtJogador1 = new TextBox();
            groupBox2 = new GroupBox();
            lblPlacar2 = new Label();
            lblPlacar1 = new Label();
            groupBox3 = new GroupBox();
            lblEmpates = new Label();
            groupBox4 = new GroupBox();
            rbO = new RadioButton();
            rbX = new RadioButton();
            label3 = new Label();
            label2 = new Label();
            btnIniciar = new Button();
            btnReiniciar = new Button();
            btnSair = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            GroupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(txtJogador2);
            GroupBox1.Controls.Add(txtJogador1);
            GroupBox1.Font = new Font("Bauer", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GroupBox1.ForeColor = SystemColors.ControlLightLight;
            GroupBox1.Location = new Point(12, 12);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(260, 123);
            GroupBox1.TabIndex = 0;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Jogadores";
            // 
            // txtJogador2
            // 
            txtJogador2.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtJogador2.Location = new Point(21, 71);
            txtJogador2.Multiline = true;
            txtJogador2.Name = "txtJogador2";
            txtJogador2.Size = new Size(248, 30);
            txtJogador2.TabIndex = 1;
            txtJogador2.TextChanged += txtJogador2_TextChanged;
            // 
            // txtJogador1
            // 
            txtJogador1.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtJogador1.Location = new Point(6, 36);
            txtJogador1.Multiline = true;
            txtJogador1.Name = "txtJogador1";
            txtJogador1.Size = new Size(248, 29);
            txtJogador1.TabIndex = 0;
            txtJogador1.TextChanged += txtJogador1_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblPlacar2);
            groupBox2.Controls.Add(lblPlacar1);
            groupBox2.Font = new Font("Bauer", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = SystemColors.ControlLightLight;
            groupBox2.Location = new Point(278, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(243, 123);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Placar";
            // 
            // lblPlacar2
            // 
            lblPlacar2.AutoSize = true;
            lblPlacar2.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlacar2.Location = new Point(34, 83);
            lblPlacar2.Name = "lblPlacar2";
            lblPlacar2.Size = new Size(14, 18);
            lblPlacar2.TabIndex = 1;
            lblPlacar2.Text = " ";
            // 
            // lblPlacar1
            // 
            lblPlacar1.AutoSize = true;
            lblPlacar1.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlacar1.Location = new Point(31, 47);
            lblPlacar1.Name = "lblPlacar1";
            lblPlacar1.Size = new Size(14, 18);
            lblPlacar1.TabIndex = 0;
            lblPlacar1.Text = " ";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblEmpates);
            groupBox3.Font = new Font("Bauer", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = SystemColors.ControlLightLight;
            groupBox3.Location = new Point(527, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(179, 123);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Empate";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // lblEmpates
            // 
            lblEmpates.AutoSize = true;
            lblEmpates.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmpates.Location = new Point(33, 39);
            lblEmpates.Name = "lblEmpates";
            lblEmpates.Size = new Size(14, 18);
            lblEmpates.TabIndex = 1;
            lblEmpates.Text = " ";
            lblEmpates.Click += lblEmpates_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(rbO);
            groupBox4.Controls.Add(rbX);
            groupBox4.Controls.Add(label3);
            groupBox4.Controls.Add(label2);
            groupBox4.Font = new Font("Bauer", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox4.ForeColor = SystemColors.ControlLightLight;
            groupBox4.Location = new Point(12, 141);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(193, 91);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opções";
            // 
            // rbO
            // 
            rbO.AutoSize = true;
            rbO.Font = new Font("Arial Narrow", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbO.Location = new Point(112, 56);
            rbO.Name = "rbO";
            rbO.Size = new Size(14, 13);
            rbO.TabIndex = 3;
            rbO.TabStop = true;
            rbO.UseVisualStyleBackColor = true;
            // 
            // rbX
            // 
            rbX.AutoSize = true;
            rbX.Font = new Font("Arial Narrow", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbX.Location = new Point(21, 56);
            rbX.Name = "rbX";
            rbX.Size = new Size(14, 13);
            rbX.TabIndex = 2;
            rbX.TabStop = true;
            rbX.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("BadaBoom BB", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(132, 43);
            label3.Name = "label3";
            label3.Size = new Size(36, 40);
            label3.TabIndex = 1;
            label3.Text = "o";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("BadaBoom BB", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(41, 43);
            label2.Name = "label2";
            label2.Size = new Size(33, 40);
            label2.TabIndex = 0;
            label2.Text = "x";
            // 
            // btnIniciar
            // 
            btnIniciar.Font = new Font("Bauer", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIniciar.ForeColor = Color.Teal;
            btnIniciar.Location = new Point(278, 192);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(124, 35);
            btnIniciar.TabIndex = 3;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Font = new Font("Bauer", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReiniciar.ForeColor = Color.Teal;
            btnReiniciar.Location = new Point(408, 193);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(146, 35);
            btnReiniciar.TabIndex = 4;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = true;
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Bauer", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Teal;
            btnSair.Location = new Point(560, 193);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(124, 35);
            btnSair.TabIndex = 5;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(326, 334);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 6;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ScrollBar;
            textBox1.Location = new Point(-6, 233);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(721, 232);
            textBox1.TabIndex = 7;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btn1
            // 
            btn1.BackColor = Color.Teal;
            btn1.Font = new Font("BadaBoom BB", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn1.ForeColor = SystemColors.ControlLight;
            btn1.Location = new Point(220, 243);
            btn1.Name = "btn1";
            btn1.Size = new Size(83, 66);
            btn1.TabIndex = 8;
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += btn1_Click;
            // 
            // btn2
            // 
            btn2.BackColor = Color.Teal;
            btn2.Font = new Font("BadaBoom BB", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn2.ForeColor = SystemColors.ControlLight;
            btn2.Location = new Point(309, 243);
            btn2.Name = "btn2";
            btn2.Size = new Size(83, 66);
            btn2.TabIndex = 9;
            btn2.UseVisualStyleBackColor = false;
            // 
            // btn3
            // 
            btn3.BackColor = Color.Teal;
            btn3.Font = new Font("BadaBoom BB", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn3.ForeColor = SystemColors.ControlLight;
            btn3.Location = new Point(398, 243);
            btn3.Name = "btn3";
            btn3.Size = new Size(83, 66);
            btn3.TabIndex = 10;
            btn3.UseVisualStyleBackColor = false;
            // 
            // btn4
            // 
            btn4.BackColor = Color.Teal;
            btn4.Font = new Font("BadaBoom BB", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn4.ForeColor = SystemColors.ControlLight;
            btn4.Location = new Point(220, 315);
            btn4.Name = "btn4";
            btn4.Size = new Size(83, 66);
            btn4.TabIndex = 11;
            btn4.UseVisualStyleBackColor = false;
            // 
            // btn5
            // 
            btn5.BackColor = Color.Teal;
            btn5.Font = new Font("BadaBoom BB", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn5.ForeColor = SystemColors.ControlLight;
            btn5.Location = new Point(309, 315);
            btn5.Name = "btn5";
            btn5.Size = new Size(83, 66);
            btn5.TabIndex = 12;
            btn5.UseVisualStyleBackColor = false;
            // 
            // btn6
            // 
            btn6.BackColor = Color.Teal;
            btn6.Font = new Font("BadaBoom BB", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn6.ForeColor = SystemColors.ControlLight;
            btn6.Location = new Point(398, 315);
            btn6.Name = "btn6";
            btn6.Size = new Size(83, 66);
            btn6.TabIndex = 13;
            btn6.UseVisualStyleBackColor = false;
            // 
            // btn7
            // 
            btn7.BackColor = Color.Teal;
            btn7.Font = new Font("BadaBoom BB", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn7.ForeColor = SystemColors.ControlLight;
            btn7.Location = new Point(220, 387);
            btn7.Name = "btn7";
            btn7.Size = new Size(83, 66);
            btn7.TabIndex = 14;
            btn7.UseVisualStyleBackColor = false;
            // 
            // btn8
            // 
            btn8.BackColor = Color.Teal;
            btn8.Font = new Font("BadaBoom BB", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn8.ForeColor = SystemColors.ControlLight;
            btn8.Location = new Point(309, 387);
            btn8.Name = "btn8";
            btn8.Size = new Size(83, 66);
            btn8.TabIndex = 15;
            btn8.UseVisualStyleBackColor = false;
            // 
            // btn9
            // 
            btn9.BackColor = Color.Teal;
            btn9.Font = new Font("BadaBoom BB", 39.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn9.ForeColor = SystemColors.ControlLight;
            btn9.Location = new Point(398, 387);
            btn9.Name = "btn9";
            btn9.Size = new Size(83, 66);
            btn9.TabIndex = 16;
            btn9.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(709, 461);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(btnSair);
            Controls.Add(btnReiniciar);
            Controls.Add(btnIniciar);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(GroupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Jogo da Velha";
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox GroupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Button btnIniciar;
        private Button btnReiniciar;
        private Button btnSair;
        private Label label1;
        private TextBox txtJogador2;
        private TextBox txtJogador1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private RadioButton rbO;
        private RadioButton rbX;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Label lblPlacar1;
        private Label lblPlacar2;
        private Label lblEmpates;
    }
}
