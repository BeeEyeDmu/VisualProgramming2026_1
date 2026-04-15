using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _014_susi1
{
  public partial class Form1 : Form
  {
    public Form1()
    {
      InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
      cbxBeverage.Items.Add("아메리카노");
      cbxBeverage.Items.Add("카페라테");
      cbxBeverage.Items.Add("카푸치노");

      cbxBeverage.SelectedIndex = 0;
    }

    private void btnCalc_Click(object sender, EventArgs e)
    {
      string name = txtName.Text;
      string beverage = cbxBeverage.SelectedItem.ToString();
      int count = int.Parse(txtCount.Text);

      int unitPrice = 0;

      switch (beverage)
      {
        case "아메리카노": unitPrice = 3000; break;
        case "카페라테": unitPrice = 4000; break;
        case "카푸치노": unitPrice = 4500; break;
      }

      int totalPrice = unitPrice * count;
      int discount = 0;
      int resultPrice = totalPrice;

      if (count >= 3)
      {
        discount = (int)(totalPrice * 0.1);
        resultPrice = totalPrice - discount;
      }

      txtResult.Text = $"주문자: {name}\r\n" +
                       $"주문내용: {beverage} X {count}\r\n" +
                       $"주문금액: {totalPrice}\r\n" +
                       $"할인금액: {discount}\r\n" +
                       $"결재금액: {resultPrice}\r\n";


    }

    private void button1_Click(object sender, EventArgs e)
    {
      txtName.Clear();
      txtName.Text = "";

      txtCount.Clear();
      txtResult.Clear();
      cbxBeverage.SelectedIndex = 0;
    }
  }
}
