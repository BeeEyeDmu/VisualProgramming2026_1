using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSharp.Interfaces;
using FireSharp.Config;
using FireSharp.Response;

namespace _022_FirebaseCRUD
{
  public partial class Form1 : Form
  {
    IFirebaseConfig config = new FirebaseConfig
    {
      AuthSecret = "Gm0kipIXI9PZQpXxS3VbUD4cIxPsMsyOoR6wIDp7",
      BasePath = "https://phonebook-2f65e-default-rtdb.firebaseio.com/"
    };

    IFirebaseClient client;

    public Form1()
    {
      InitializeComponent();      
    }

    private void Form1_Load(object sender, EventArgs e)
    {
      client = new FireSharp.FirebaseClient(config);

      if (client != null)
      {
        MessageBox.Show("client 객체 생성!");
      }

      try
      {
        var r = client.Set("test", "OK");
        MessageBox.Show("연결 성공!");
      }
      catch (Exception ex)
      {
        MessageBox.Show("연결 실패!\n" + ex.Message);
      }
    }

    // 추가
    private async void btnInsert_Click(object sender, EventArgs e)
    {
      var d = new Data
      {
        Id = txtID.Text,
        SId = txtSId.Text,
        Name = txtName.Text,
        Phone = txtPhone.Text
      };

      SetResponse s 
        = await client.SetAsync("pBook/"+ txtID.Text, d);

      Data r = s.ResultAs<Data>();
      MessageBox.Show(r.Id + "번 데이터 삽입!");

    }

    private void btnClear_Click(object sender, EventArgs e)
    {
      // 빈칸으로 만들기
      txtID.Text = "";
      txtSId.Text = "";
      txtName.Text = string.Empty;
      txtPhone.Text = string.Empty;
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
      this.Close();
    }
  }
}
