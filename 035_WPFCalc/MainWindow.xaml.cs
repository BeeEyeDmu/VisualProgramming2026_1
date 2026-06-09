using System;
using System.Windows;
using System.Windows.Controls;

namespace _035_WPFCalc
{
  /// <summary>
  /// MainWindow.xaml에 대한 상호 작용 논리
  /// </summary>
  public partial class MainWindow : Window
  {
    private double saved = 0;
    private string op = string.Empty;
    private bool opFlag = false;  // true일때 숫자 새로 쓰기
    private double memory = 0;
    private bool memoryFlag = false;  // memory 버튼이 눌린 후 true(숫자 새로 쓴다)
    public MainWindow()
    {
      InitializeComponent();
    }

    private void btn1_Click(object sender, RoutedEventArgs e)
    {     
      Button btn = sender as Button;  //Button btn = (Button)sender;

      if (txtResult.Text == "0" || opFlag == true || memoryFlag == true) // 0 일때는 "1"로 바꾸고
      {  
        txtResult.Text = btn.Content.ToString();
        opFlag = false;
        memoryFlag = false;
      }
      else   // 0이 아닐 때는 "1"을 뒤에 붙여준다        
        txtResult.Text += btn.Content as string;    //txtResult.Text += (string)btn.Content;     
    }

    // 소수점
    private void btnDot_Click(object sender, RoutedEventArgs e)
    {
      if (!txtResult.Text.Contains("."))
        txtResult.Text += ".";
    }

    // ±
    private void btnPlusMinus_Click(object sender, RoutedEventArgs e)
    {
      // txtResult.Text = (-double.Parse(txtResult.Text)).ToString();
      double x = double.Parse(txtResult.Text);
      x = -x;
      txtResult.Text = x.ToString();
    }

    // 4개 연산자 처리 함수
    private void btnPlus_Click(object sender, RoutedEventArgs e)
    {
      Button btn = (Button)sender;

      // (1) 현재 결과창의 값을 숫자로 저장
      saved = double.Parse(txtResult.Text);

      // (2) 연산자를 저장
      op = btn.Content.ToString();

      // (3) opFlag 설정
      opFlag = true;

      txtExp.Text = txtResult.Text + op;
    }

    // = 버튼
    private void btnEqual_Click(object sender, RoutedEventArgs e)
    {
      txtExp.Text += txtResult.Text + "=";

      switch(op)
      {
        case "＋":
          txtResult.Text = (saved + double.Parse(txtResult.Text)).ToString();
          break;
        case "－":
          txtResult.Text = (saved - double.Parse(txtResult.Text)).ToString();
          break;
        case "×":
          txtResult.Text = (saved * double.Parse(txtResult.Text)).ToString();
          break;
        case "÷":
          txtResult.Text = (saved / double.Parse(txtResult.Text)).ToString();
          break;
        default:
          break;
      }
    }

    private void btnSqrt_Click(object sender, RoutedEventArgs e)
    {
      // 수식창 처리
      if (txtExp.Text == "")
        txtExp.Text = "√(" + txtResult.Text + ")";
      else
        txtExp.Text = "√(" + txtExp.Text + ")";

      // 결과창 처리
      txtResult.Text = Math.Sqrt(double.Parse(txtResult.Text)).ToString();
    }

    private void btnSqr_Click(object sender, RoutedEventArgs e)
    {
      if (txtExp.Text == "")
        txtExp.Text = "sqr(" + txtResult.Text + ")";
      else
        txtExp.Text = "sqr(" + txtExp.Text + ")";

      // 결과창 처리
      double x = double.Parse(txtResult.Text);
      txtResult.Text = (x*x).ToString();
    }

    private void btnRecip_Click(object sender, RoutedEventArgs e)
    {
      if (txtExp.Text == "")
        txtExp.Text = "1/(" + txtResult.Text + ")";
      else
        txtExp.Text = "1/(" + txtExp.Text + ")";

      // 결과창 처리
      double x = double.Parse(txtResult.Text);
      txtResult.Text = (1/x).ToString();
    }

    // 현재 txtResult 창만 0으로 만들기
    private void btnCE_Click(object sender, RoutedEventArgs e)
    {
      txtResult.Text = "0";
    }

    private void btnC_Click(object sender, RoutedEventArgs e)
    {
      txtResult.Text = "0";
      txtExp.Text = "";
      saved = 0;
      op = "";  // string.Empty
      opFlag = false;
    }

    private void btnDelete_Click(object sender, RoutedEventArgs e)
    {
      txtResult.Text = txtResult.Text.Remove(txtResult.Text.Length - 1);
      if (txtResult.Text == "")
        txtResult.Text = "0";

      //string s = txtResult.Text;
      //s = s.Remove(s.Length - 1);
      //if (s == "")
      //  s = "0";
      //txtResult.Text = s;
    }

    // 메모리에 값을 저장한다
    private void btnMS_Click(object sender, RoutedEventArgs e)
    {
      memory = double.Parse(txtResult.Text);
      btnMC.IsEnabled = true;
      btnMR.IsEnabled = true;
      memoryFlag = true;
    }

    // 메모리 리드 : 값을 가져온다
    private void btnMR_Click(object sender, RoutedEventArgs e)
    {
      txtResult.Text = memory.ToString();
      memoryFlag = true;
    }

    private void btnMC_Click(object sender, RoutedEventArgs e)
    {
      memory = 0;
      memoryFlag = true;
      btnMC.IsEnabled = false;
      btnMR.IsEnabled = false;
    }

    private void btnMPlus_Click(object sender, RoutedEventArgs e)
    {
      memory += double.Parse(txtResult.Text);
      memoryFlag = true;
    }

    private void btnMMinus_Click(object sender, RoutedEventArgs e)
    {
      memory -= double.Parse(txtResult.Text);
      memoryFlag = true;
    }
  }
}
