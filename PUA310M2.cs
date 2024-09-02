using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CardReader
{

    public class PUA310M2
    {
        [AccessedThroughProperty("Serial_Comm")]
        private SerialPort _Serial_Comm;
        [AccessedThroughProperty("Timer1")]
        private System.Timers.Timer _Timer1;
        [AccessedThroughProperty("txtReceive")]
        private TextBox _txtReceive;
        private string mvarBaudRate;
        private bool mvarAntenna;
        private string mvarRawData;
        private string mvarCardType;
        private string SendCmd;
        private string tResult;
        private string LRC;
        private string mvarCurrentValue;
        private string mvarOldValue;
        private int mvarErrorNumber;
        private string mvarErrorMessage;
        private string BufferData;
        private string mvarGetInBuffer;
        private string mvarGetOutBuffer;
        private string mvarGetBlockData;
        private string mvarCommand;
        private string mvarDevice_Address;

        public PUA310M2()
        {
            this.Serial_Comm = new SerialPort();
            this.Timer1 = new System.Timers.Timer();
            this.txtReceive = new TextBox();
            this.LRC = "";
            this.OldValue = "";
        }

        public virtual SerialPort Serial_Comm
        {
            [DebuggerNonUserCode]
            get => this._Serial_Comm;
            [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (this._Serial_Comm != null)
                    this._Serial_Comm.DataReceived -= new SerialDataReceivedEventHandler(this.Serial_Comm_DataReceived);
                this._Serial_Comm = value;
                if (this._Serial_Comm == null)
                    return;
                this._Serial_Comm.DataReceived += new SerialDataReceivedEventHandler(this.Serial_Comm_DataReceived);
            }
        }

        public virtual System.Timers.Timer Timer1
        {
            [DebuggerNonUserCode]
            get => this._Timer1;
            [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)]
            set => this._Timer1 = value;
        }

        public virtual TextBox txtReceive
        {
            [DebuggerNonUserCode]
            get => this._txtReceive;
            [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)]
            set => this._txtReceive = value;
        }

        public string Device_Address
        {
            get => this.mvarDevice_Address;
            set => this.mvarDevice_Address = value;
        }

        public object GetInBuffer
        {
            get => (object)this.mvarGetInBuffer;
            set => this.mvarGetInBuffer = Conversions.ToString(value);
        }

        public object GetOutBuffer
        {
            get => (object)this.mvarGetOutBuffer;
            set => this.mvarGetOutBuffer = Conversions.ToString(value);
        }

        public object RawData
        {
            get => (object)this.mvarRawData;
            set => this.mvarRawData = Conversions.ToString(value);
        }

        public object GetBlockData
        {
            get => (object)this.mvarGetBlockData;
            set => this.mvarGetBlockData = Conversions.ToString(value);
        }

        public bool OpenComport(string iPort, long bRate, ref string ErrMsg)
        {
            bool flag;
            try
            {
                if (this.Serial_Comm != null && this.Serial_Comm.IsOpen)
                    this.Serial_Comm.Close();
                this.Serial_Comm.PortName = iPort;
                this.Serial_Comm.Parity = Parity.None;
                this.Serial_Comm.DataBits = 8;
                this.Serial_Comm.StopBits = StopBits.One;
                this.Serial_Comm.BaudRate = checked((int)bRate);
                this.Serial_Comm.Handshake = Handshake.None;
                this.Serial_Comm.ReceivedBytesThreshold = 1;
                if (!this.Serial_Comm.IsOpen)
                {
                    this.Serial_Comm.Open();
                    flag = true;
                }
                else
                {
                    flag = false;
                    this.mvarErrorMessage = "Com " + iPort.ToString() + "is already open";
                    this.CheckError(9);
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                flag = false;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public bool CloseComport()
        {
            bool flag;
            try
            {
                this.Serial_Comm.Close();
                flag = true;
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                flag = false;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        private string GetCommString()
        {
            Thread.Sleep(100);
            string commString;
            if (!this.Serial_Comm.IsOpen)
            {
                commString = "";
            }
            else
            {
                try
                {
                    string str = this.Serial_Comm.ReadExisting();
                    commString = str.Length != 0 ? str : "";
                }
                catch (Exception ex)
                {
                    ProjectData.SetProjectError(ex);
                    this.mvarErrorMessage = ex.Message;
                    commString = "";
                    this.CheckError(9);
                    ProjectData.ClearProjectError();
                }
            }
            return commString;
        }

        public bool SendCommand(string cmd, long Timing = 1000)
        {
            bool flag;
            try
            {
                this.tResult = "";
                this.BufferData = "";
                this.mvarCommand = cmd;
                this.mvarRawData = "";
                this.Serial_Comm.ReadTimeout = checked((int)Timing);
                this.Serial_Comm.Write(cmd);
                this.mvarGetOutBuffer = cmd;
                flag = true;
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                flag = false;
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public string CurrentValue
        {
            get => this.mvarCurrentValue;
            set
            {
                 this.mvarCurrentValue = value;
            }
        }

        public string OldValue
        {
            get => this.mvarOldValue;
            set
            {
                this.mvarOldValue= value;
            }
        }

        public int ErrorNumber
        {
            get => this.mvarErrorNumber;
            set => this.mvarErrorNumber = value;
        }

        public string ErrorMessage
        {
            get => this.mvarErrorMessage;
            set => this.mvarErrorMessage = value;
        }

        public bool CardType(int tCardType, long Timing = 1000)
        {
            bool flag = false;
            try
            {
                string tData = "";
                flag = false;
                this.mvarCardType = Conversions.ToString(tCardType);
                switch (tCardType)
                {
                    case 0:
                    case 1:
                        tData = "0004";
                        break;
                    case 2:
                    case 3:
                        tData = "0002";
                        break;
                    case 4:
                        tData = "0044";
                        break;
                    case 5:
                        tData = "1252";
                        break;
                }
                this.LRC = PUA310M2_Module.CheckSum("02", tData);
                this.SendCmd = "\u0002000602" + tData + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    this.tResult = this.BufferData;
                    flag = this.CheckResult(this.tResult);
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public bool BaudRate(long tRate, long Timing = 1000)
        {
            bool flag = false;
            try
            {
                switch (tRate)
                {
                    case 4800:
                        this.mvarBaudRate = "00";
                        break;
                    case 9600:
                        this.mvarBaudRate = "01";
                        break;
                    case 14400:
                        this.mvarBaudRate = "02";
                        break;
                    case 19200:
                        this.mvarBaudRate = "03";
                        break;
                    case 28800:
                        this.mvarBaudRate = "04";
                        break;
                    case 38400:
                        this.mvarBaudRate = "05";
                        break;
                    case 57600:
                        this.mvarBaudRate = "06";
                        break;
                    case 115200:
                        this.mvarBaudRate = "07";
                        break;
                }
                this.LRC = PUA310M2_Module.CheckSum("01", this.mvarBaudRate);
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "0401" + this.mvarBaudRate + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(300);
                    this.tResult = this.BufferData;
                    flag = this.CheckResult(this.tResult);
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public bool Antenna(int tFlag, ref bool GetSerial, long Timing = 1000)
        {
            bool flag = false;
            try
            {
                flag = false;
                string tData = tFlag != 1 ? "00" : "01";
                this.LRC = PUA310M2_Module.CheckSum("03", tData);
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "0403" + tData + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(300);
                    this.tResult = this.mvarRawData;
                    if (Strings.InStr(this.tResult, this.mvarDevice_Address + "0403" + tData + this.LRC) > 0)
                    {
                        flag = true;
                        GetSerial = this.CheckSerialNo(this.tResult);
                    }
                    else
                        flag = false;
                }
                this.BufferData = "";
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public bool ChangeRAD(string OldRAD, string NewRAD, long Timing = 1000)
        {
            bool flag = false;
            try
            {
                flag = false;
                this.LRC = PUA310M2_Module.CheckSum("0C", NewRAD);
                this.SendCmd = "\u0002" + OldRAD + "040C" + NewRAD + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(300);
                    this.tResult = this.mvarRawData;
                    flag = Strings.InStr(this.tResult, NewRAD + "040C" + NewRAD) > 0;
                }
                this.BufferData = "";
                this.mvarRawData = "";
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public bool WriteSB(string SectorN, string BlockN, long Timing = 1000)
        {
            bool flag = false;
            try
            {
                flag = false;
                this.LRC = PUA310M2_Module.CheckSum("11", BlockN);
                this.LRC = PUA310M2_Module.CheckSum(this.LRC, SectorN);
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "0611" + SectorN + BlockN + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(300);
                    this.tResult = this.mvarRawData;
                    flag = Strings.InStr(this.tResult, this.mvarDevice_Address + "0811" + SectorN + BlockN + "00") > 0;
                }
                this.BufferData = "";
                this.mvarRawData = "";
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public bool WriteKey(string Type, string KeyW, long Timing = 1000)
        {
            bool flag = false;
            try
            {
                flag = false;
                this.LRC = PUA310M2_Module.CheckSum(PUA310M2_Module.CheckSum("0F", Type), KeyW);
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "100F" + Type + KeyW + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(300);
                    this.tResult = this.mvarRawData;
                    flag = Strings.InStr(this.tResult, this.mvarDevice_Address + "040F00") > 0;
                }
                this.BufferData = "";
                this.mvarRawData = "";
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public string FirmareVersion(long Timing = 1000)
        {
            string str;
            try
            {
                str = "";
                this.LRC = PUA310M2_Module.CheckSum("0B", "");
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "020B" + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(1000);
                    this.tResult = this.mvarRawData;
                    if (this.tResult.Length >= 16)
                        str = Strings.Mid(this.tResult, checked(Strings.InStr(this.tResult, "0B") + 2), 8);
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public string AutoScan01(long Timing = 1000)
        {
            string str;
            try
            {
                str = "";
                this.LRC = PUA310M2_Module.CheckSum("0E", "01");
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "040E01" + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(1000);
                    this.tResult = this.mvarRawData;
                    str = Strings.InStr(this.tResult, this.mvarDevice_Address + "040E00") <= 0 ? Conversions.ToString(false) : Conversions.ToString(true);
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public string AutoScan00(long Timing = 1000)
        {
            string str;
            try
            {
                str = "";
                this.LRC = PUA310M2_Module.CheckSum("0E", "00");
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "040E00" + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(1000);
                    this.tResult = this.mvarRawData;
                    str = Strings.InStr(this.tResult, this.mvarDevice_Address + "040E01") <= 0 ? Conversions.ToString(false) : Conversions.ToString(true);
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public string AutoBlock01(long Timing = 1000)
        {
            string str;
            try
            {
                str = "";
                this.LRC = PUA310M2_Module.CheckSum("10", "01");
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "041001" + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(1000);
                    this.tResult = this.mvarRawData;
                    str = Strings.InStr(this.tResult, this.mvarDevice_Address + "041000") <= 0 ? Conversions.ToString(false) : Conversions.ToString(true);
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public string AutoBlock00(long Timing = 1000)
        {
            string str;
            try
            {
                str = "";
                this.LRC = PUA310M2_Module.CheckSum("10", "00");
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "041000" + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(1000);
                    this.tResult = this.mvarRawData;
                    str = Strings.InStr(this.tResult, this.mvarDevice_Address + "041001") <= 0 ? Conversions.ToString(false) : Conversions.ToString(true);
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public string Read(
          string Sector,
          string Block,
          string KeyType,
          string AuthenticationKey,
          long Timing = 1000)
        {
            string str1 = "";
            try
            {
                string str2 = PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 4) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12);
                this.LRC = PUA310M2_Module.CheckSum("05", PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 4) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12));
                this.SendCmd = "\u0002" + this.mvarDevice_Address + PUA310M2_Module.Fstr(Microsoft.VisualBasic.Conversion.Hex(checked(str2.Length + 2)), 2) + "05" + str2 + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(1000);
                    this.tResult = this.mvarRawData;
                    if (Operators.CompareString(this.tResult, "", false) != 0)
                    {
                        str1 = this.tResult;
                        if (str1.Length <= 36)
                            this.CheckError(Conversions.ToInteger(Strings.Mid(str1, checked(Strings.InStr(str1, "\u0002") + 9), 2)));
                    }
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str1;
        }

        public string ReadPage(string Page, long Timing = 1000)
        {
            this.tResult = "";
            string str = "";
            try
            {
                this.LRC = PUA310M2_Module.CheckSum("05", Page);
                this.SendCmd = "\u0002" + this.mvarDevice_Address + PUA310M2_Module.Fstr(Microsoft.VisualBasic.Conversion.Hex(checked(Page.Length + 2)), 2) + "05" + Page + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(1000);
                    this.tResult = this.mvarRawData;
                    if (Operators.CompareString(this.tResult, "", false) != 0)
                        str = this.tResult;
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public bool write(
          string wData,
          string Sector = "",
          string Block = "",
          string KeyType = "",
          string AuthenticationKey = "",
          long Timing = 1000)
        {
            bool flag = false;
            try
            {
                if (Operators.CompareString(KeyType, "", false) == 0)
                    KeyType = "0A";
                Block = Conversions.ToString(Microsoft.VisualBasic.Conversion.Val(Block));
                this.LRC = PUA310M2_Module.CheckSum("06", PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Microsoft.VisualBasic.Conversion.Hex((object)Microsoft.VisualBasic.Conversion.Val(Block)), 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + PUA310M2_Module.Fstr(wData, 32));
                this.SendCmd = "\u0002" + this.mvarDevice_Address + PUA310M2_Module.Fstr(Microsoft.VisualBasic.Conversion.Hex(("06" + PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + PUA310M2_Module.Fstr(wData, 32)).Length), 2) + "06" + PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + PUA310M2_Module.Fstr(wData, 32) + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(300);
                    this.tResult = this.mvarRawData;
                    flag = this.CheckResult(this.tResult);
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public bool writePage(string Page, string Data, long Timing = 1000)
        {
            bool flag = false;
            try
            {
                this.LRC = PUA310M2_Module.CheckSum("06", PUA310M2_Module.Fstr(Page, 2) + PUA310M2_Module.Fstr(Data, 8));
                this.SendCmd = "\u0002" + this.mvarDevice_Address + PUA310M2_Module.Fstr(Microsoft.VisualBasic.Conversion.Hex(("06" + PUA310M2_Module.Fstr(Page, 2) + PUA310M2_Module.Fstr(Data, 8)).Length), 2) + "06" + PUA310M2_Module.Fstr(Page, 2) + PUA310M2_Module.Fstr(Data, 8) + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(500);
                    this.tResult = this.mvarRawData;
                    flag = Operators.CompareString(Strings.Mid(this.mvarRawData, checked(Strings.InStr(this.mvarRawData, "\u0002") + 9), 2), "00", false) == 0;
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public string SerialNumberAnswer(long Timing = 1000)
        {
            string str;
            try
            {
                str = "";
                this.LRC = PUA310M2_Module.CheckSum("00", "");
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "0200" + this.LRC + "\u0003";
                this.SendCommand(this.SendCmd);
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public string SerialNumber(long Timing = 1000)
        {
            string str;
            try
            {
                str = "";
                this.LRC = PUA310M2_Module.CheckSum("04", "");
                this.SendCmd = "\u0002" + this.mvarDevice_Address + "0204" + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(500);
                    str = this.mvarRawData;
                    int num = Strings.InStr(str, "\u0002");
                    if (num > 0 && Microsoft.VisualBasic.Conversion.Val(Strings.Mid(str, checked(num + 3), 2)) == 4.0)
                        this.CheckError(Conversions.ToInteger(Strings.Mid(str, checked(num + 7), 2)));
                    this.mvarRawData = "";
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public string MoneyInitialze(
          string Sector,
          string Block,
          string KeyType,
          string AuthenticationKey,
          string mValue)
        {
            string str = "";
            if (!(Conversions.ToDouble(this.mvarCardType) == 4.0 | Conversions.ToDouble(this.mvarRawData) == 5.0))
            {
                this.LRC = PUA310M2_Module.CheckSum("07", PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + mValue);
                this.SendCmd = "\u0002001C07" + PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + mValue + this.LRC + "\u0003";
            }
            return str;
        }

        public string IncrementMoney(
          string Sector,
          string Block,
          string KeyType,
          string AuthenticationKey,
          string mValue)
        {
            string str = "";
            if (!(Conversions.ToDouble(this.mvarCardType) == 4.0 | Conversions.ToDouble(this.mvarRawData) == 5.0))
            {
                this.LRC = PUA310M2_Module.CheckSum("08", PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + PUA310M2_Module.Fstr(mValue, 5));
                this.SendCmd = "\u0002001C08" + PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + PUA310M2_Module.Fstr(mValue, 5) + this.LRC + "\u0003";
            }
            return str;
        }

        public string DecrementMoney(
          string Sector,
          string Block,
          string KeyType,
          string AuthenticationKey,
          string mValue)
        {
            string str = "";
            if (!(Conversions.ToDouble(this.mvarCardType) == 4.0 | Conversions.ToDouble(this.mvarRawData) == 5.0))
            {
                this.LRC = PUA310M2_Module.CheckSum("09", PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + PUA310M2_Module.Fstr(mValue, 5));
                this.SendCmd = "\u0002001A09" + PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + PUA310M2_Module.Fstr(mValue, 4) + this.LRC + "\u0003";
            }
            return str;
        }

        public string ReadCurrentMoney(
          string Sector,
          string Block,
          string KeyType,
          string AuthenticationKey)
        {
            string str = "";
            if (!(Conversions.ToDouble(this.mvarCardType) == 4.0 | Conversions.ToDouble(this.mvarRawData) == 5.0))
            {
                this.LRC = PUA310M2_Module.CheckSum("0A", PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12));
                this.SendCmd = "\u000200140A" + PUA310M2_Module.Fstr(Sector, 2) + PUA310M2_Module.Fstr(Block, 2) + PUA310M2_Module.Fstr(KeyType, 2) + PUA310M2_Module.Fstr(AuthenticationKey, 12) + this.LRC + "\u0003";
            }
            return str;
        }

        public string Scan_Address(long Timing = 1000)
        {
            string str;
            try
            {
                str = "";
                this.LRC = PUA310M2_Module.CheckSum("0D", "");
                this.SendCmd = "\u000200020D" + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(1000);
                    this.tResult = this.mvarRawData;
                    int num = Strings.InStr(this.tResult, "\u0002");
                    if (num > 0 & this.tResult.Length >= 10)
                    {
                        if (Operators.CompareString(Strings.Mid(this.tResult, checked(num + 1), 2), Strings.Mid(this.tResult, checked(num + 7), 2), false) == 0)
                        {
                            this.mvarDevice_Address = Strings.Mid(this.tResult, 2, 2);
                            str = this.mvarDevice_Address;
                        }
                    }
                    else
                        str = "";
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                str = "";
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return str;
        }

        public string GetScanMode(long Timing = 1000)
        {
            string scanMode;
            try
            {
                scanMode = "";
                this.LRC = PUA310M2_Module.CheckSum("12", "");
                this.SendCmd = "\u0002000212" + this.LRC + "\u0003";
                if (this.SendCommand(this.SendCmd, Timing))
                {
                    Thread.Sleep(1000);
                    this.tResult = this.mvarRawData;
                    scanMode = !(Strings.InStr(this.tResult, "\u0002") > 0 & this.tResult.Length >= 10) ? "" : Conversions.ToString((object)Strings.Mid(this.tResult, 8, 2));
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                Exception exception = ex;
                scanMode = "";
                this.mvarErrorMessage = exception.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return scanMode;
        }

        private void CheckError(int EN)
        {
            this.mvarErrorNumber = EN;
            switch (EN)
            {
                case 0:
                    this.mvarErrorMessage = "";
                    break;
                case 1:
                    this.mvarErrorMessage = "Command be executed is fail";
                    break;
                case 2:
                    this.mvarErrorMessage = "Authentication Error";
                    break;
                case 3:
                    this.mvarErrorMessage = "Money overflow";
                    break;
                case 4:
                    this.mvarErrorMessage = "String Error";
                    break;
                case 5:
                    this.mvarErrorMessage = "LRC Error";
                    break;
                case 6:
                    this.mvarErrorMessage = "Command not support";
                    break;
                case 7:
                    this.mvarErrorMessage = "Parameter Error";
                    break;
                case 8:
                    this.mvarErrorMessage = "Hardware Error";
                    break;
                case 9:
                    this.mvarErrorMessage = "Confused Code";
                    break;
                case 10:
                    this.mvarErrorMessage = "No Response";
                    break;
            }
        }

        private void Serial_Comm_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (e.EventType != SerialData.Chars)
                    return;
                Thread.Sleep(100);
                this.BufferData += this.Serial_Comm.ReadExisting();
                this.mvarRawData = this.BufferData;
                if (!this.CheckSerialNo(this.mvarRawData))
                    return;
                this.BufferData = "";
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
        }

        public bool CheckSerialNo(string SN)
        {
            bool flag = false;
            try
            {
                int Start = Strings.InStrRev(SN, "\u0002");
                int num = Strings.InStrRev(SN, "\u0003");
                string str = Strings.Mid(SN, Start, checked(num - Start + 1));
                Strings.Mid(str, checked(num - 5), 4);
                if (Operators.CompareString(Strings.Mid(str, 6, 2), "04", false) == 0)
                    flag = true;
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                this.mvarErrorMessage = ex.Message;
                this.CheckError(9);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        private void ShowString(string comData)
        {
            this.txtReceive.Text += comData;
            this.BufferData = this.txtReceive.Text;
            this.mvarGetInBuffer = this.BufferData;
        }

        private bool CheckResult(string strResponse)
        {
            bool flag = false;
            try
            {
                if (Operators.CompareString(strResponse, "", false) == 0)
                {
                    this.CheckError(10);
                }
                else
                {
                    int num = Operators.CompareString(this.mvarDevice_Address, "00", false) != 0 ? checked((int)Math.Round(Microsoft.VisualBasic.Conversion.Val("&H" + Strings.Mid(strResponse, Strings.InStr(strResponse, "\u0002") + 3, 2)))) : checked((int)Math.Round(Microsoft.VisualBasic.Conversion.Val("&H" + Strings.Mid(strResponse, Strings.InStr(strResponse, "\u0002") + 1, 4))));
                    string String2_1 = "404";
                    string String2_2 = "505";
                    if (strResponse.Length >= 12)
                    {
                        string str = Strings.Mid(strResponse, checked(num - 1 + 5), 2);
                        if (Operators.CompareString(str, "00", false) == 0)
                        {
                            this.CheckError(0);
                            flag = true;
                        }
                        else if (Versioned.IsNumeric((object)str))
                            this.CheckError(Conversions.ToInteger(Microsoft.VisualBasic.Conversion.Int((object)str)));
                        else
                            this.CheckError(9);
                        if (Strings.InStr(strResponse, String2_1) > 0)
                        {
                            this.CheckError(0);
                            flag = true;
                        }
                    }
                    else if (Strings.InStr(strResponse, String2_2) > 0)
                    {
                        this.CheckError(1);
                        flag = false;
                    }
                    else if (Operators.CompareString(strResponse, "", false) != 0)
                    {
                        this.CheckError(9);
                        flag = false;
                    }
                    else
                    {
                        this.CheckError(10);
                        flag = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ProjectData.SetProjectError(ex);
                int num = (int)MessageBox.Show(ex.Message);
                ProjectData.ClearProjectError();
            }
            return flag;
        }

        public delegate void SetTextCallback(string InputString);

    }
}
