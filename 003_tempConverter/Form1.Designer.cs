namespace _003_tempConverter
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
      this.label1 = new System.Windows.Forms.Label();
      this.txtC = new System.Windows.Forms.TextBox();
      this.txtF = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.btnC2F = new System.Windows.Forms.Button();
      this.btnF2C = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label1.Location = new System.Drawing.Point(85, 62);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(34, 17);
      this.label1.TabIndex = 0;
      this.label1.Text = "섭씨";
      // 
      // txtC
      // 
      this.txtC.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.txtC.Location = new System.Drawing.Point(52, 97);
      this.txtC.Name = "txtC";
      this.txtC.Size = new System.Drawing.Size(100, 25);
      this.txtC.TabIndex = 1;
      this.txtC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
      // 
      // txtF
      // 
      this.txtF.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.txtF.Location = new System.Drawing.Point(290, 97);
      this.txtF.Name = "txtF";
      this.txtF.Size = new System.Drawing.Size(100, 25);
      this.txtF.TabIndex = 3;
      this.txtF.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label2.Location = new System.Drawing.Point(323, 62);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(34, 17);
      this.label2.TabIndex = 2;
      this.label2.Text = "화씨";
      // 
      // btnC2F
      // 
      this.btnC2F.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.btnC2F.Location = new System.Drawing.Point(179, 71);
      this.btnC2F.Name = "btnC2F";
      this.btnC2F.Size = new System.Drawing.Size(75, 23);
      this.btnC2F.TabIndex = 4;
      this.btnC2F.Text = "->";
      this.btnC2F.UseVisualStyleBackColor = true;
      this.btnC2F.Click += new System.EventHandler(this.btnC2F_Click);
      // 
      // btnF2C
      // 
      this.btnF2C.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.btnF2C.Location = new System.Drawing.Point(179, 123);
      this.btnF2C.Name = "btnF2C";
      this.btnF2C.Size = new System.Drawing.Size(75, 23);
      this.btnF2C.TabIndex = 5;
      this.btnF2C.Text = "<-";
      this.btnF2C.UseVisualStyleBackColor = true;
      this.btnF2C.Click += new System.EventHandler(this.btnF2C_Click);
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(440, 213);
      this.Controls.Add(this.btnF2C);
      this.Controls.Add(this.btnC2F);
      this.Controls.Add(this.txtF);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.txtC);
      this.Controls.Add(this.label1);
      this.Name = "Form1";
      this.Text = "섭씨/화씨 변환기";
      this.ResumeLayout(false);
      this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.TextBox txtF;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnC2F;
        private System.Windows.Forms.Button btnF2C;
    }
}

