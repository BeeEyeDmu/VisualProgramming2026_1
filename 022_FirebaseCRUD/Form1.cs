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

      client = new FireSharp.FirebaseClient(config);

      if (client != null) {
        MessageBox.Show("Connection 성공!");
      }
    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }
  }
}
