using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _002_bmiForm
{
  public partial class Form1 : Form
  {
    //
    public Form1()
    {
      InitializeComponent();
    }

    // button1을 클릭했을 때 실행되는 이벤트 처리 함수
    private void button1_Click(object sender, EventArgs e)
    {
      double h = double.Parse(txtH.Text);
      double w = double.Parse(txtW.Text);

      h /= 100;   // m 단위 환산
      double bmi = w / (h * h);

      // .ToString()은 문자열로 바꾸어 준다
      lblBMI.Text = "BMI = " + bmi.ToString();

      if(bmi < 20)
      {
        lblResult.Text = "저체중입니다.";
        pictureBox1.BackColor = Color.Blue;
      }
      else if (bmi < 25)
      {
        lblResult.Text = "정상체중입니다.";
        pictureBox1.BackColor = Color.Green;
      }
      else if (bmi < 30)
      {
        lblResult.Text = "경도비만입니다.";
        pictureBox1.BackColor = Color.Yellow;
      }
      else if (bmi < 40)
      {
        lblResult.Text = "비만입니다.";
        pictureBox1.BackColor = Color.Orange;
      }
      else 
      {
        lblResult.Text = "고도미만입니다.";
        pictureBox1.BackColor = Color.Red;
      }
    }
  }
}
