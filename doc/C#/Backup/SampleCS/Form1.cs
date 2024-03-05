using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SampleCS;
using Y4Module;

namespace SampleCS
{
    public partial class Form1 : Form
    {
        Y4Module.Y4Encoder Y4 = new Y4Module.Y4Encoder();

        public Form1()
        {
            InitializeComponent();
		}

		private void Form1_Load(object sender, EventArgs e)
        {
            int i = 0;
            for (i = 0; i <= 15; i++)
            {
                CmbSector.Items.Add("0" + i.ToString("X"));

            }

            for (i = 0; i <= 255; i++)
            {
                if (i < 16)
                {
                    CmbChangeRAD.Items.Add("0" + i.ToString("X"));
                }
                else
                {
                    CmbChangeRAD.Items.Add(i.ToString("X"));
                }

            }

            for (i = 1; i <= 8; i++)
            {
                CmbB0.Items.Add(i.ToString());
                CmbB1.Items.Add(i.ToString());
                CmbB2.Items.Add(i.ToString());
                CmbB3.Items.Add(i.ToString());
            }

            CmbBlock.Items.AddRange(new object[] {
		    "0",
		    "1",
		    "2"
			});
            CmbKeyMode.Items.AddRange(new object[] {
		    "Key A",
		    "Key B"
			});
        }




        private void BtnComport_Click(System.Object sender, System.EventArgs e)
        {
            if (CmbComport.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Comport No.!");
                return;
            }
            if (CmbBaudRate.Text=="")
            {
                MessageBox.Show("Please select Baud Rate!");
                return;
            }
            if (Y4.OpenComport(CmbComport.SelectedIndex + 1, Convert.ToInt64(CmbBaudRate.Text)) == true)
            {
                LB.Items.Add("Open Comport " + CmbComport.Text + " OK");
                string RAD = Y4.Scan_Address(0);
               
                if (!string.IsNullOrEmpty(RAD))
                {
                    txtAddress.Text = RAD;
                    Y4.Device_Address = RAD;
                }

            }
            else
            {
                LB.Items.Add("Open Comport " + CmbComport.Text + " Not OK");
            }
        }

        private void BtnBaudRate_Click(System.Object sender, System.EventArgs e)
        {
            if (Y4.BaudRate(Convert.ToInt64(CmbBaudRate.Text),0) == true)
            {
                LB.Items.Add("Setting BaudRate " + CmbBaudRate.Text + " OK");
            }
            else
            {
                LB.Items.Add("Setting BaudRate " + CmbBaudRate.Text + " Not OK");
            }
        }

        private void BtnRead_Click(System.Object sender, System.EventArgs e)
        {
            string KM = null;
            string key = txtKey.Text;
            if (CmbKeyMode.SelectedIndex == 0)
            {
                KM = "0A";
            }
            else
            {
                KM = "0B";
            }

            string tBlock = "";

            switch (CmbBlock.Text)
            {
                case "0":
                    tBlock = "0001";
                    break;
                case "1":
                    tBlock = "0002";
                    break;
                case "2":
                    tBlock = "0004";
                    break;
            }

            // clear error message
            Y4.ErrorMessage = "";

            string tData = Y4.Read(CmbSector.Text, tBlock, KM, key, 1000);

            if (!string.IsNullOrEmpty(tData))
            {
                LB.Items.Add(tData);
            }
            else
            {
                LB.Items.Add(Y4.ErrorMessage);

            }

        }



        private void BtnWrite_Click(System.Object sender, System.EventArgs e)
        {
            string KM = null;

            if (CmbKeyMode.SelectedIndex == 0)
            {
                KM = "0A";
            }
            else
            {
                KM = "0B";
            }

            string key = txtKey.Text;

            string tBlock = CmbBlock.Text;
            string tData = txtData.Text;

            // clear error message
            Y4.ErrorMessage = "";
           
            if (Y4.write(tData, CmbSector.Text, tBlock, KM, key,0) == true)
            {
                LB.Items.Add("Sector " + CmbSector.Text + "Block " + tBlock + " Write Data OK");
            }
            else
            {
                LB.Items.Add("Sector " + CmbSector.Text + "Block " + tBlock + " Write Data Not OK");
                LB.Items.Add(Y4.ErrorMessage);
            }


        }

        private void Button1_Click(System.Object sender, System.EventArgs e)
        {
            //open antenna:00, close antenna:01
            if (Y4.Antenna(1,0) == true)
            {
                LB.Items.Add("Open Antenna OK");
            }
            else
            {
                LB.Items.Add("Open Antenna Not OK");

                LB.Items.Add(Y4.ErrorMessage);

            }


        }

        private void BtnWriteKey_Click(System.Object sender, System.EventArgs e)
        {
            string s = CmbSector.Text;
            string KA = txtKeyA.Text;
            string KB = txtKeyB.Text;
            string B0 = CmbB0.Text;
            string b1 = CmbB1.Text;
            string b2 = CmbB2.Text;
            string b3 = CmbB3.Text;
            string key = txtKey.Text;
            string KM = null;

            if (CmbKeyMode.SelectedIndex == 0)
            {
                KM = "0A";
            }
            else
            {
                KM = "0B";
            }

            if (Y4.WriteKeyCode(s, KA, KB, B0, b1, b2, b3, KM, key,0) == true)
            {
                LB.Items.Add("Sector " + s + " Update Access Conditions OK");
            }
            else
            {
                LB.Items.Add("Sector " + s + " Update Access Conditions Not OK");
                LB.Items.Add(Y4.ErrorMessage);
            }
        }



        private void Button2_Click(System.Object sender, System.EventArgs e)
        {
            LB.Items.Add("The Firmware Version:" + Y4.FirmareVersion(0));
        }

        private void Button4_Click(System.Object sender, System.EventArgs e)
        {
            if (Y4.ChangeRAD(txtAddress.Text, CmbChangeRAD.Text,0) == true)
            {
                LB.Items.Add("RAD change to " + CmbChangeRAD.Text + " OK");
            }
            else
            {
                LB.Items.Add("RAD change to " + CmbChangeRAD.Text + " Not OK");
            }
        }

 
    }

}
