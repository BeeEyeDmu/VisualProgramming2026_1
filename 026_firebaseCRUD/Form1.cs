using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using System;
using System.Data;
using System.Drawing;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _026_firebaseCRUD
{
  public partial class Form1 : Form
  {
    DataTable dt = new DataTable(); // 데이터그리드뷰에 표시되는 객체

    IFirebaseConfig config = new FirebaseConfig
    {
      AuthSecret = "",
      BasePath = ""
    };

    IFirebaseClient client;

    public Form1()
    {
      InitializeComponent();
    }

    private async void Form1_Load(object sender, EventArgs e)
    {
      client = new FireSharp.FirebaseClient(config);

      FirebaseResponse res = await client.GetAsync("Counter");

      if (res == null)
      {
        MessageBox.Show("Firebase 서버와 통신할 수 없습니다. 네트워크 확인!");
        return;
      }
      if (res.Body == "null")  // "Counter"가 없다. 최초 접속했다는 뜻
      {
        await client.SetAsync("Counter", 0);
        MessageBox.Show("Counter 세팅 성공!");
      }

      MessageBox.Show("Firebase 연결 성공!");

      SetDataGridView();

      export(); // firebase에 저장된 연락처를 dataGridView에 표시
    }

    private async void export()
    {
      dt.Rows.Clear();

      FirebaseResponse res = await client.GetAsync("Counter");

      // 에러 체크
      if(res == null ||  res.Body == "null") { return; }

      int cnt = res.ResultAs<int>();

      for(int i=1; i<=cnt; i++)
      {
        FirebaseResponse r = await client.GetAsync("pBook/" + i);

        if(r != null &&  r.Body != "null")
        {
          Data d = r.ResultAs<Data>();
          dt.Rows.Add(d.Id, d.SId, d.Name, d.Phone);
        }
      }
    }

    private void SetDataGridView()
    {
      dt.Columns.Add("Id");
      dt.Columns.Add("학번");
      dt.Columns.Add("이름");
      dt.Columns.Add("전화번호");

      Font headerFont = new Font("맑은 고딕", 10, FontStyle.Bold);
      Font rowFont = new Font("맑은 고딕", 10, FontStyle.Regular);

      dataGridView1.ColumnHeadersDefaultCellStyle.Font = headerFont;
      dataGridView1.RowsDefaultCellStyle.Font = rowFont;

      dataGridView1.DataSource = dt;

      // 전화번호 컬럼이 창 전체 너비의 남은 공간을 꽉 채우도록 설정
      dataGridView1.Columns["전화번호"].AutoSizeMode =
        DataGridViewAutoSizeColumnMode.Fill;
    }


    // 추가
    private async void btnInsert_Click(object sender, EventArgs e)
    {
      FirebaseResponse res = await client.GetAsync("Counter");

      if (res == null || res.Body == "null")
      {
        MessageBox.Show("Counter를 읽지 못합니다!");
        return;
      }

      int cnt = res.ResultAs<int>();
      cnt++;

      if(txtID.Text != string.Empty)
      {
        MessageBox.Show("ID는 자동으로 부여됩니다!");        
      }

      txtID.Text = cnt.ToString();

      Data d = new Data
      {
        Id = txtID.Text,
        SId = txtSId.Text,
        Name = txtName.Text,
        Phone = txtPhone.Text
      };

      SetResponse r = await client.SetAsync("pBook/" + d.Id, d);

      Data result = r.ResultAs<Data>();
      MessageBox.Show("추가 성공 : Id = " + result.Id);

      SetResponse re = await client.SetAsync("Counter", cnt);

      export();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
      txtID.Text = string.Empty;  // ""
      txtSId.Text = string.Empty;
      txtName.Text = string.Empty;
      txtPhone.Text = string.Empty;
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    // 검색은 ID로 할 것임
    private async void btnSearch_Click(object sender, EventArgs e)
    {
      if (txtID.Text == string.Empty)
        return;

      FirebaseResponse res = await client.GetAsync("pBook/" + txtID.Text);

      Data d = res.ResultAs<Data>();

      if(d != null)
      {
        txtID.Text = d.Id;
        txtSId.Text = d.SId;
        txtName.Text = d.Name;
        txtPhone.Text = d.Phone;
      }
      else
      {
        MessageBox.Show("찾는 값이 없습니다!");
      }
    }

    private async void btnUpdate_Click(object sender, EventArgs e)
    {
      if(txtID.Text == string.Empty) return;

      var d = new Data
      {
        Id = txtID.Text,
        SId = txtSId.Text,
        Name = txtName.Text,
        Phone = txtPhone.Text
      };

      FirebaseResponse res
        = await client.UpdateAsync("pBook/" + txtID.Text, d);

      Data data = res.ResultAs<Data>();
      MessageBox.Show(data.Id + "번 데이터가 수정되었습니다!");

      export();
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
      if (txtID.Text == string.Empty)
        return;

      FirebaseResponse resCheck = await client.GetAsync("pBook/"+txtID.Text);
      if(resCheck.Body == "null")
      {
        MessageBox.Show(txtID.Text + "번 데이터는 없습니다!");
        txtID.Text = "";
        return;
      }

      FirebaseResponse res = await client.DeleteAsync("pBook/" + txtID.Text);
      Data d = res.ResultAs<Data>();

      MessageBox.Show(txtID.Text + "번 데이터가 삭제되었습니다!");
      
      txtID.Text = "";
      export();
    }

    private async void btnDeleteAll_Click(object sender, EventArgs e)
    {
      DialogResult dr = MessageBox.Show("정말 모두 삭제할겁니까?", 
        "확인!", MessageBoxButtons.YesNo);

      if (dr == DialogResult.Yes)
      {
        FirebaseResponse res = await client.DeleteAsync("pBook");
        FirebaseResponse r = await client.SetAsync("Counter", 0);
        MessageBox.Show("모두 삭제 완료!");
        export();
      }
    }

    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
      // 이게 아님
    }

    private void dataGridView1_CellClick(object sender, 
      DataGridViewCellEventArgs e)
    {
      DataGridView dgv = (DataGridView)sender;

      if(e.RowIndex < 0)
        return;

      txtID.Text = dgv.Rows[e.RowIndex].Cells[0].Value.ToString();
      txtSId.Text = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
      txtName.Text = dgv.Rows[e.RowIndex].Cells[2].Value.ToString();
      txtPhone.Text = dgv.Rows[e.RowIndex].Cells[3].Value.ToString();
    }
  }
}
