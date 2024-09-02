using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CardReader
{
    [StandardModule]
    public class PUA310M2_Module
    {
        [AccessedThroughProperty("RW310")]
        private static PUA310M2 _RW310;

        static PUA310M2_Module() => PUA310M2_Module.RW310 = new PUA310M2();

        public static PUA310M2 RW310
        {
            [DebuggerNonUserCode]
            get => PUA310M2_Module._RW310;
            [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)]
            set => PUA310M2_Module._RW310 = value;
        }

        public static string Fstr(string X, int tLen)
        {
            string str;
            try
            {
                str = "";
                if (X.Length == tLen)
                    str = X;
                else if (X.Length > tLen)
                    str = Strings.Right(X, tLen);
                else if (X.Length < tLen)
                {
                    do
                    {
                        X = "0" + X;
                    }
                    while (X.Length != tLen);
                    str = X;
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                int num = (int)MessageBox.Show(exception.Message);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public static string TextToAscii(string tMsg)
        {
            string ascii;
            try
            {
                string str = "";
                if (tMsg.Length == 0)
                {
                    ascii = "";
                }
                else
                {
                    int length = tMsg.Length;
                    int Start = 1;
                    while (Start <= length)
                    {
                        str = str + "[" + PUA310M2_Module.Fstr(Microsoft.VisualBasic.Conversion.Hex(Strings.Asc(Strings.Mid(tMsg, Start, 1))), 2) + "]";
                        checked { ++Start; }
                    }
                    ascii = str;
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                ascii = "";
                int num = (int)MessageBox.Show(exception.Message);
                ProjectData.ClearProjectError();
            }
            return ascii;
        }

        public static void AddLB(string tMsg)
        {
            try
            {
                //frmMain frmMain = MyProject.Forms.frmMain;
                //frmMain.LB.Items.Add((object)tMsg);
                //frmMain.LB.ScrollAlwaysVisible = true;
                //frmMain.LB.SetSelected(checked(frmMain.LB.Items.Count - 1), true);
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                int num = (int)MessageBox.Show(ex.Message);
                ProjectData.ClearProjectError();
            }
        }

        public static string BintoHex(string tmp)
        {
            string str;
            try
            {
                string Left = tmp;
                str = Operators.CompareString(Left, "0000", false) != 0 ? (Operators.CompareString(Left, "0001", false) != 0 ? (Operators.CompareString(Left, "0010", false) != 0 ? (Operators.CompareString(Left, "0011", false) != 0 ? (Operators.CompareString(Left, "0100", false) != 0 ? (Operators.CompareString(Left, "0101", false) != 0 ? (Operators.CompareString(Left, "0110", false) != 0 ? (Operators.CompareString(Left, "0111", false) != 0 ? (Operators.CompareString(Left, "1000", false) != 0 ? (Operators.CompareString(Left, "1001", false) != 0 ? (Operators.CompareString(Left, "1010", false) != 0 ? (Operators.CompareString(Left, "1011", false) != 0 ? (Operators.CompareString(Left, "1100", false) != 0 ? (Operators.CompareString(Left, "1101", false) != 0 ? (Operators.CompareString(Left, "1110", false) != 0 ? (Operators.CompareString(Left, "1111", false) != 0 ? "" : "F") : "E") : "D") : "C") : "B") : "A") : "9") : "8") : "7") : "6") : "5") : "4") : "3") : "2") : "1") : "0";
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                int num = (int)MessageBox.Show(exception.Message);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public static string HextoBin(string tmp)
        {
            string str;
            try
            {
                string Left = tmp;
                str = Operators.CompareString(Left, "0", false) != 0 ? (Operators.CompareString(Left, "1", false) != 0 ? (Operators.CompareString(Left, "2", false) != 0 ? (Operators.CompareString(Left, "3", false) != 0 ? (Operators.CompareString(Left, "4", false) != 0 ? (Operators.CompareString(Left, "5", false) != 0 ? (Operators.CompareString(Left, "6", false) != 0 ? (Operators.CompareString(Left, "7", false) != 0 ? (Operators.CompareString(Left, "8", false) != 0 ? (Operators.CompareString(Left, "9", false) != 0 ? (Operators.CompareString(Left, "A", false) != 0 ? (Operators.CompareString(Left, "B", false) != 0 ? (Operators.CompareString(Left, "C", false) != 0 ? (Operators.CompareString(Left, "D", false) != 0 ? (Operators.CompareString(Left, "E", false) != 0 ? (Operators.CompareString(Left, "F", false) != 0 ? "" : "1111") : "1110") : "1101") : "1100") : "1011") : "1010") : "1001") : "1000") : "0111") : "0110") : "0101") : "0100") : "0011") : "0010") : "0001") : "0000";
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                int num = (int)MessageBox.Show(exception.Message);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public static string CheckSum(string tCommand, string tData)
        {
            string str1;
            try
            {
                int Number = 0;
                string str2 = tCommand + tData;
                int length = str2.Length;
                int Start = 1;
                while (Start <= length)
                {
                    Number ^= Strings.Asc(Strings.Mid(str2, Start, 1));
                    checked { ++Start; }
                }
                str1 = PUA310M2_Module.Fstr(Microsoft.VisualBasic.Conversion.Hex(Number).ToString(), 2) ;
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str1 = "";
                int num = (int)MessageBox.Show(exception.Message);
                ProjectData.ClearProjectError();
            }
            return str1;
        }

        public static string TransSerialNubmer(string Sn)
        {
            string str1;
            try
            {
                string str2 = "";
                if (Sn.Length < 8)
                {
                    str1 = Sn;
                }
                else
                {
                    int num = 1;
                    do
                    {
                        string str3 = Strings.Mid(Sn, checked(num * 2 - 1), 2);
                        str2 += Conversions.ToString(Strings.Chr(checked((int)Math.Round(Microsoft.VisualBasic.Conversion.Val("&H" + str3)))));
                        checked { ++num; }
                    }
                    while (num <= 4);
                    str1 = str2;
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str1 = "";
                int num = (int)MessageBox.Show(exception.Message);
                ProjectData.ClearProjectError();
            }
            return str1;
        }
    }
}
