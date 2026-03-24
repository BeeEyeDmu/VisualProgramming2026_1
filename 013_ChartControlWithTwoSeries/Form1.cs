using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _013_ChartControlWithTwoSeries
{
  public partial class Form1 : Form
  {
    public Form1()
    {
      InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
      chart1.Titles.Add("성적");

      chart1.Series.Add("Series2");

      chart1.Series[0].LegendText = "수학";
      chart1.Series[1].LegendText = "영어";

      Random r = new Random();  // Random 객체 r 생성

      for(int i=1; i<=10; i++)
      {
        chart1.Series[0].Points.AddXY(i, r.Next(101)); // 수학
        chart1.Series[1].Points.AddXY(i, r.Next(101)); // 영어
      }

      btnOneChartArea.Enabled = false;
    }

    private void btnTwoChartArea_Click(object sender, EventArgs e)
    {
      if (chart1.ChartAreas.Count >= 2)
        return;
      chart1.ChartAreas.Add("ChartArea2");
      chart1.Series[1].ChartArea = "ChartArea2";

      btnTwoChartArea.Enabled = false;
      btnOneChartArea.Enabled = true;
    }

    private void btnOneChartArea_Click(object sender, EventArgs e)
    {
      if (chart1.ChartAreas.Count == 1)
        return;
      chart1.ChartAreas.RemoveAt(1);  // 두번째 ChartArea 삭제
      chart1.Series[1].ChartArea = "ChartArea1";

      btnTwoChartArea.Enabled = true;
      btnOneChartArea.Enabled = false;
    }
  }
}
