namespace _014_susi1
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
      this.label2 = new System.Windows.Forms.Label();
      this.label3 = new System.Windows.Forms.Label();
      this.cbxBeverage = new System.Windows.Forms.ComboBox();
      this.txtName = new System.Windows.Forms.TextBox();
      this.txtCount = new System.Windows.Forms.TextBox();
      this.btnCalc = new System.Windows.Forms.Button();
      this.button1 = new System.Windows.Forms.Button();
      this.txtResult = new System.Windows.Forms.TextBox();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label1.Location = new System.Drawing.Point(24, 32);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(78, 17);
      this.label1.TabIndex = 0;
      this.label1.Text = "주문자 이름";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label2.Location = new System.Drawing.Point(24, 67);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(65, 17);
      this.label2.TabIndex = 1;
      this.label2.Text = "음료 종류";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label3.Location = new System.Drawing.Point(24, 107);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(34, 17);
      this.label3.TabIndex = 2;
      this.label3.Text = "수량";
      // 
      // cbxBeverage
      // 
      this.cbxBeverage.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.cbxBeverage.FormattingEnabled = true;
      this.cbxBeverage.Location = new System.Drawing.Point(119, 64);
      this.cbxBeverage.Name = "cbxBeverage";
      this.cbxBeverage.Size = new System.Drawing.Size(121, 25);
      this.cbxBeverage.TabIndex = 3;
      // 
      // txtName
      // 
      this.txtName.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.txtName.Location = new System.Drawing.Point(119, 24);
      this.txtName.Name = "txtName";
      this.txtName.Size = new System.Drawing.Size(121, 25);
      this.txtName.TabIndex = 4;
      this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
      // 
      // txtCount
      // 
      this.txtCount.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.txtCount.Location = new System.Drawing.Point(119, 104);
      this.txtCount.Name = "txtCount";
      this.txtCount.Size = new System.Drawing.Size(121, 25);
      this.txtCount.TabIndex = 5;
      this.txtCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
      // 
      // btnCalc
      // 
      this.btnCalc.AutoSize = true;
      this.btnCalc.FlatAppearance.BorderColor = System.Drawing.Color.Blue;
      this.btnCalc.FlatAppearance.BorderSize = 2;
      this.btnCalc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.btnCalc.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.btnCalc.Location = new System.Drawing.Point(27, 153);
      this.btnCalc.Name = "btnCalc";
      this.btnCalc.Size = new System.Drawing.Size(93, 31);
      this.btnCalc.TabIndex = 6;
      this.btnCalc.Text = "계산";
      this.btnCalc.UseVisualStyleBackColor = true;
      this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
      // 
      // button1
      // 
      this.button1.AutoSize = true;
      this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
      this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
      this.button1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.button1.Location = new System.Drawing.Point(147, 153);
      this.button1.Name = "button1";
      this.button1.Size = new System.Drawing.Size(93, 31);
      this.button1.TabIndex = 7;
      this.button1.Text = "초기화";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Click += new System.EventHandler(this.button1_Click);
      // 
      // txtResult
      // 
      this.txtResult.Location = new System.Drawing.Point(27, 204);
      this.txtResult.Multiline = true;
      this.txtResult.Name = "txtResult";
      this.txtResult.Size = new System.Drawing.Size(213, 218);
      this.txtResult.TabIndex = 8;
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(268, 450);
      this.Controls.Add(this.txtResult);
      this.Controls.Add(this.button1);
      this.Controls.Add(this.btnCalc);
      this.Controls.Add(this.txtCount);
      this.Controls.Add(this.txtName);
      this.Controls.Add(this.cbxBeverage);
      this.Controls.Add(this.label3);
      this.Controls.Add(this.label2);
      this.Controls.Add(this.label1);
      this.Name = "Form1";
      this.Text = "카페 주문 프로그램";
      this.Load += new System.EventHandler(this.Form1_Load);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.ComboBox cbxBeverage;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.TextBox txtCount;
    private System.Windows.Forms.Button btnCalc;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.TextBox txtResult;
  }
}

