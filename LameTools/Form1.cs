using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;

namespace LameTools
{
    public partial class LameTools : Form
    {
        public LameTools()
        {
            InitializeComponent();           
            
        }
        bool isMouseDown;
        int Mx = 0, My = 0;

        private void Cikis_Click(object sender, EventArgs e)
        {
            Close();
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            isMouseDown = false; 
            //***PROCONT***
            Procont_CLB_Refresh();
            //***PROCONT***
            
        }

       

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            isMouseDown = true;
            Mx = e.Location.X;
            My = e.Location.Y;
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {                       
            if (isMouseDown == true)
            {
                LameTools.ActiveForm.Location = new Point(MousePosition.X - Mx, MousePosition.Y - My);              
            }
        }

        private void Simge_Click(object sender, EventArgs e)
        {
            LameTools.ActiveForm.WindowState = FormWindowState.Minimized;
        }

        //*****PROCONT****----------------------------------------------------------------------------------------------
        private void Procont_Refresh_Click(object sender, EventArgs e)
        {
            Procont_CLB_Refresh();
        }

        Process[] PList;
        public void Procont_CLB_Refresh()
        {
            Procont_CBL_ProcessList.Items.Clear();
            PList = Process.GetProcesses();
            foreach (Process p in PList)
            {
                string Information = p.ProcessName;
                if (p.MainWindowTitle != "")
                {
                    Information += " - " + p.MainWindowTitle;
                }
                try
                {
                    if (p.MainModule.FileName != "")
                    {
                        Information += " - " + p.MainModule.FileName.Substring(p.MainModule.FileName.LastIndexOf('\\') + 1);
                    }
                }
                catch
                { }
                
                Procont_CBL_ProcessList.Items.Add(Information);                
            }
        }

        private void Procont_SeciliOlanlariDurdur_Click(object sender, EventArgs e)
        {            
            for(int i = 0;i<Procont_CBL_ProcessList.CheckedIndices.Count;i++)
            {
                try
                {
                    PList[Procont_CBL_ProcessList.CheckedIndices[i]].Kill();
                    Procont_CBL_ProcessList.Items.RemoveAt(Procont_CBL_ProcessList.CheckedIndices[i]);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            Procont_CBL_ProcessList.Refresh();
        }

        private void Procont_Calistir_Click(object sender, EventArgs e)
        {
            Procont_TB_Calistir.SelectAll();
            try
            {
                Process P = new Process();
                P.StartInfo.FileName = Procont_TB_Calistir.Text;                
                P.Start();                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Procont_TB_Calistir_MouseLeave(object sender, EventArgs e)
        {
            this.Procont_TB_Calistir.SelectAll();
        }

        private void Procont_Calistir_MouseEnter(object sender, EventArgs e)
        {
            Procont_Calistir.Text = ">>";
        }

        private void Procont_Calistir_MouseLeave(object sender, EventArgs e)
        {
            Procont_Calistir.Text = ">";
        }

        private void Procont_TB_Calistir_Enter(object sender, EventArgs e)
        {
            Procont_TB_Calistir.BackColor = Color.LightYellow;
        }

        private void Procont_TB_Calistir_Leave(object sender, EventArgs e)
        {
            Procont_TB_Calistir.BackColor = Color.White;
        }

        //****PROCONT****------------------------------------------------------------------------------------------------------

    }
}