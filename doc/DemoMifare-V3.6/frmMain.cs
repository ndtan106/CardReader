// Decompiled with JetBrains decompiler
// Type: DemoMifare.frmMain
// Assembly: DemoMifare, Version=1.0.3.6, Culture=neutral, PublicKeyToken=null
// MVID: 8E87D56E-DE5B-43E0-AD21-D215723C40C8
// Assembly location: D:\Code\CardReader\doc\DemoMifare-V3.6.exe

using DemoMifare.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;


namespace DemoMifare
{
  [DesignerGenerated]
  public class frmMain : Form
  {
    private IContainer components;
    [AccessedThroughProperty("GroupBox1")]
    private GroupBox _GroupBox1;
    [AccessedThroughProperty("cmbBaudRate")]
    private ComboBox _cmbBaudRate;
    [AccessedThroughProperty("Label2")]
    private Label _Label2;
    [AccessedThroughProperty("cmbPort")]
    private ComboBox _cmbPort;
    [AccessedThroughProperty("Label1")]
    private Label _Label1;
    [AccessedThroughProperty("Serial_Comm")]
    private SerialPort _Serial_Comm;
    [AccessedThroughProperty("BtnOpenDevice")]
    private Button _BtnOpenDevice;
    [AccessedThroughProperty("LB")]
    private ListBox _LB;
    [AccessedThroughProperty("BtnReadData")]
    private Button _BtnReadData;
    [AccessedThroughProperty("BtnWriteData")]
    private Button _BtnWriteData;
    [AccessedThroughProperty("BtnChangeKey")]
    private Button _BtnChangeKey;
    [AccessedThroughProperty("GroupBox2")]
    private GroupBox _GroupBox2;
    [AccessedThroughProperty("lblNewKey")]
    private Label _lblNewKey;
    [AccessedThroughProperty("lblKey")]
    private Label _lblKey;
    [AccessedThroughProperty("txtNewKey")]
    private TextBox _txtNewKey;
    [AccessedThroughProperty("txtKey")]
    private TextBox _txtKey;
    [AccessedThroughProperty("Label5")]
    private Label _Label5;
    [AccessedThroughProperty("CmbSector")]
    private ComboBox _CmbSector;
    [AccessedThroughProperty("GroupBox3")]
    private GroupBox _GroupBox3;
    [AccessedThroughProperty("CheckBox16")]
    private CheckBox _CheckBox16;
    [AccessedThroughProperty("BtnClearData")]
    private Button _BtnClearData;
    [AccessedThroughProperty("Timer1")]
    private System.Windows.Forms.Timer _Timer1;
    [AccessedThroughProperty("GroupBox4")]
    private GroupBox _GroupBox4;
    [AccessedThroughProperty("lblblock")]
    private Label _lblblock;
    [AccessedThroughProperty("CmbBlock")]
    private ComboBox _CmbBlock;
    [AccessedThroughProperty("CheckBox17")]
    private CheckBox _CheckBox17;
    [AccessedThroughProperty("txtBlock0")]
    private TextBox _txtBlock0;
    [AccessedThroughProperty("CheckedListBox1")]
    private CheckedListBox _CheckedListBox1;
    [AccessedThroughProperty("BtnGetFirmVersion")]
    private Button _BtnGetFirmVersion;
    [AccessedThroughProperty("ComAntenna")]
    private ComboBox _ComAntenna;
    [AccessedThroughProperty("BtnOpenCom")]
    private Button _BtnOpenCom;
    [AccessedThroughProperty("ChkWithAddress")]
    private CheckBox _ChkWithAddress;
    [AccessedThroughProperty("CmbAddress")]
    private ComboBox _CmbAddress;
    [AccessedThroughProperty("GroupBox5")]
    private GroupBox _GroupBox5;
    [AccessedThroughProperty("Button1")]
    private Button _Button1;
    [AccessedThroughProperty("Label4")]
    private Label _Label4;
    [AccessedThroughProperty("cmbNewRAD")]
    private ComboBox _cmbNewRAD;
    [AccessedThroughProperty("Label3")]
    private Label _Label3;
    [AccessedThroughProperty("CheckBox1")]
    private CheckBox _CheckBox1;
    [AccessedThroughProperty("BtnSerialNumber")]
    private Button _BtnSerialNumber;
    [AccessedThroughProperty("Button2")]
    private Button _Button2;
    [AccessedThroughProperty("CmbKeyMode")]
    private ComboBox _CmbKeyMode;
    [AccessedThroughProperty("txtBlock2")]
    private TextBox _txtBlock2;
    [AccessedThroughProperty("txtBlock1")]
    private TextBox _txtBlock1;
    [AccessedThroughProperty("Label7")]
    private Label _Label7;
    [AccessedThroughProperty("Label6")]
    private Label _Label6;
    [AccessedThroughProperty("ToolTip1")]
    private ToolTip _ToolTip1;
    [AccessedThroughProperty("CheckBox2")]
    private CheckBox _CheckBox2;
    [AccessedThroughProperty("Label8")]
    private Label _Label8;
    [AccessedThroughProperty("Button3")]
    private Button _Button3;
    [AccessedThroughProperty("f")]
    private frmKey _f;
    private int MessageResponse;
    private int CardType;
    private int CurrentCardType;

    public frmMain()
    {
      this.Load += new EventHandler(this.frmMain_Load);
      this.f = new frmKey();
      this.InitializeComponent();
    }

    [DebuggerNonUserCode]
    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    [DebuggerStepThrough]
    private void InitializeComponent()
    {
      this.components = (IContainer) new System.ComponentModel.Container();
      ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (frmMain));
      this.GroupBox1 = new GroupBox();
      this.BtnOpenCom = new Button();
      this.BtnOpenDevice = new Button();
      this.cmbBaudRate = new ComboBox();
      this.Label2 = new Label();
      this.cmbPort = new ComboBox();
      this.Label1 = new Label();
      this.Serial_Comm = new SerialPort(this.components);
      this.LB = new ListBox();
      this.BtnReadData = new Button();
      this.BtnWriteData = new Button();
      this.BtnChangeKey = new Button();
      this.GroupBox2 = new GroupBox();
      this.Label8 = new Label();
      this.Button3 = new Button();
      this.CmbKeyMode = new ComboBox();
      this.Button2 = new Button();
      this.Label5 = new Label();
      this.CmbSector = new ComboBox();
      this.lblNewKey = new Label();
      this.lblKey = new Label();
      this.txtNewKey = new TextBox();
      this.txtKey = new TextBox();
      this.BtnSerialNumber = new Button();
      this.GroupBox3 = new GroupBox();
      this.CheckedListBox1 = new CheckedListBox();
      this.CheckBox16 = new CheckBox();
      this.BtnClearData = new Button();
      this.Timer1 = new System.Windows.Forms.Timer(this.components);
      this.GroupBox4 = new GroupBox();
      this.Label7 = new Label();
      this.Label6 = new Label();
      this.txtBlock2 = new TextBox();
      this.txtBlock1 = new TextBox();
      this.txtBlock0 = new TextBox();
      this.lblblock = new Label();
      this.CmbBlock = new ComboBox();
      this.CheckBox17 = new CheckBox();
      this.BtnGetFirmVersion = new Button();
      this.ComAntenna = new ComboBox();
      this.ChkWithAddress = new CheckBox();
      this.CmbAddress = new ComboBox();
      this.GroupBox5 = new GroupBox();
      this.Button1 = new Button();
      this.Label4 = new Label();
      this.cmbNewRAD = new ComboBox();
      this.Label3 = new Label();
      this.CheckBox1 = new CheckBox();
      this.ToolTip1 = new ToolTip(this.components);
      this.CheckBox2 = new CheckBox();
      this.GroupBox1.SuspendLayout();
      this.GroupBox2.SuspendLayout();
      this.GroupBox3.SuspendLayout();
      this.GroupBox4.SuspendLayout();
      this.GroupBox5.SuspendLayout();
      this.SuspendLayout();
      this.GroupBox1.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.GroupBox1.Controls.Add((Control) this.BtnOpenCom);
      this.GroupBox1.Controls.Add((Control) this.BtnOpenDevice);
      this.GroupBox1.Controls.Add((Control) this.cmbBaudRate);
      this.GroupBox1.Controls.Add((Control) this.Label2);
      this.GroupBox1.Controls.Add((Control) this.cmbPort);
      this.GroupBox1.Controls.Add((Control) this.Label1);
      GroupBox groupBox1_1 = this.GroupBox1;
      Point point1 = new Point(12, 12);
      Point point2 = point1;
      groupBox1_1.Location = point2;
      this.GroupBox1.Name = "GroupBox1";
      GroupBox groupBox1_2 = this.GroupBox1;
      Size size1 = new Size(260, 109);
      Size size2 = size1;
      groupBox1_2.Size = size2;
      this.GroupBox1.TabIndex = 2;
      this.GroupBox1.TabStop = false;
      this.GroupBox1.Text = "Comport Setting";
      Button btnOpenCom1 = this.BtnOpenCom;
      point1 = new Point(30, 69);
      Point point3 = point1;
      btnOpenCom1.Location = point3;
      this.BtnOpenCom.Name = "BtnOpenCom";
      Button btnOpenCom2 = this.BtnOpenCom;
      size1 = new Size(87, 28);
      Size size3 = size1;
      btnOpenCom2.Size = size3;
      this.BtnOpenCom.TabIndex = 7;
      this.BtnOpenCom.Text = "Open Comport";
      this.BtnOpenCom.UseVisualStyleBackColor = true;
      this.BtnOpenDevice.Enabled = false;
      Button btnOpenDevice1 = this.BtnOpenDevice;
      point1 = new Point(123, 69);
      Point point4 = point1;
      btnOpenDevice1.Location = point4;
      this.BtnOpenDevice.Name = "BtnOpenDevice";
      Button btnOpenDevice2 = this.BtnOpenDevice;
      size1 = new Size(113, 28);
      Size size4 = size1;
      btnOpenDevice2.Size = size4;
      this.BtnOpenDevice.TabIndex = 6;
      this.BtnOpenDevice.Text = "Synchronize Device";
      this.BtnOpenDevice.UseVisualStyleBackColor = true;
      this.cmbBaudRate.AutoCompleteCustomSource.AddRange(new string[8]
      {
        "4800",
        "9600",
        "14400",
        "19200",
        "28800",
        "38400",
        "57600",
        "115200"
      });
      this.cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbBaudRate.FormattingEnabled = true;
      ComboBox cmbBaudRate1 = this.cmbBaudRate;
      point1 = new Point(123, 43);
      Point point5 = point1;
      cmbBaudRate1.Location = point5;
      this.cmbBaudRate.Name = "cmbBaudRate";
      ComboBox cmbBaudRate2 = this.cmbBaudRate;
      size1 = new Size(113, 20);
      Size size5 = size1;
      cmbBaudRate2.Size = size5;
      this.cmbBaudRate.TabIndex = 5;
      this.Label2.AutoSize = true;
      this.Label2.BackColor = Color.Orange;
      Label label2_1 = this.Label2;
      point1 = new Point(38, 51);
      Point point6 = point1;
      label2_1.Location = point6;
      this.Label2.Name = "Label2";
      Label label2_2 = this.Label2;
      size1 = new Size(60, 12);
      Size size6 = size1;
      label2_2.Size = size6;
      this.Label2.TabIndex = 4;
      this.Label2.Text = "Baud Rate  ";
      this.cmbPort.AutoCompleteCustomSource.AddRange(new string[5]
      {
        "Com 1",
        "Com 2",
        "Com 3",
        "Com 4",
        ""
      });
      this.cmbPort.DropDownStyle = ComboBoxStyle.DropDownList;
      this.cmbPort.FormattingEnabled = true;
      ComboBox cmbPort1 = this.cmbPort;
      point1 = new Point(123, 17);
      Point point7 = point1;
      cmbPort1.Location = point7;
      this.cmbPort.Name = "cmbPort";
      ComboBox cmbPort2 = this.cmbPort;
      size1 = new Size(113, 20);
      Size size7 = size1;
      cmbPort2.Size = size7;
      this.cmbPort.TabIndex = 3;
      this.Label1.AutoSize = true;
      this.Label1.BackColor = Color.Orange;
      Label label1_1 = this.Label1;
      point1 = new Point(38, 20);
      Point point8 = point1;
      label1_1.Location = point8;
      this.Label1.Name = "Label1";
      Label label1_2 = this.Label1;
      size1 = new Size(67, 12);
      Size size8 = size1;
      label1_2.Size = size8;
      this.Label1.TabIndex = 2;
      this.Label1.Text = "Comport No.";
      this.LB.FormattingEnabled = true;
      this.LB.ItemHeight = 12;
      ListBox lb1 = this.LB;
      point1 = new Point(289, 247);
      Point point9 = point1;
      lb1.Location = point9;
      this.LB.Name = "LB";
      ListBox lb2 = this.LB;
      size1 = new Size(500, 220);
      Size size9 = size1;
      lb2.Size = size9;
      this.LB.TabIndex = 3;
      this.BtnReadData.Enabled = false;
      Button btnReadData1 = this.BtnReadData;
      point1 = new Point(28, 360);
      Point point10 = point1;
      btnReadData1.Location = point10;
      this.BtnReadData.Name = "BtnReadData";
      Button btnReadData2 = this.BtnReadData;
      size1 = new Size(105, 30);
      Size size10 = size1;
      btnReadData2.Size = size10;
      this.BtnReadData.TabIndex = 7;
      this.BtnReadData.Text = "Read Data";
      this.BtnReadData.UseVisualStyleBackColor = true;
      this.BtnWriteData.Enabled = false;
      Button btnWriteData1 = this.BtnWriteData;
      point1 = new Point(143, 360);
      Point point11 = point1;
      btnWriteData1.Location = point11;
      this.BtnWriteData.Name = "BtnWriteData";
      Button btnWriteData2 = this.BtnWriteData;
      size1 = new Size(105, 30);
      Size size11 = size1;
      btnWriteData2.Size = size11;
      this.BtnWriteData.TabIndex = 8;
      this.BtnWriteData.Text = "Write Data";
      this.BtnWriteData.UseVisualStyleBackColor = true;
      this.BtnChangeKey.Enabled = false;
      Button btnChangeKey1 = this.BtnChangeKey;
      point1 = new Point(29, 368);
      Point point12 = point1;
      btnChangeKey1.Location = point12;
      this.BtnChangeKey.Name = "BtnChangeKey";
      Button btnChangeKey2 = this.BtnChangeKey;
      size1 = new Size(32, 24);
      Size size12 = size1;
      btnChangeKey2.Size = size12;
      this.BtnChangeKey.TabIndex = 9;
      this.BtnChangeKey.Text = "Change Key";
      this.BtnChangeKey.UseVisualStyleBackColor = true;
      this.BtnChangeKey.Visible = false;
      this.GroupBox2.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.GroupBox2.Controls.Add((Control) this.Label8);
      this.GroupBox2.Controls.Add((Control) this.Button3);
      this.GroupBox2.Controls.Add((Control) this.CmbKeyMode);
      this.GroupBox2.Controls.Add((Control) this.Button2);
      this.GroupBox2.Controls.Add((Control) this.Label5);
      this.GroupBox2.Controls.Add((Control) this.CmbSector);
      this.GroupBox2.Controls.Add((Control) this.lblNewKey);
      this.GroupBox2.Controls.Add((Control) this.lblKey);
      this.GroupBox2.Controls.Add((Control) this.txtNewKey);
      this.GroupBox2.Controls.Add((Control) this.txtKey);
      GroupBox groupBox2_1 = this.GroupBox2;
      point1 = new Point(12, (int) sbyte.MaxValue);
      Point point13 = point1;
      groupBox2_1.Location = point13;
      this.GroupBox2.Name = "GroupBox2";
      GroupBox groupBox2_2 = this.GroupBox2;
      size1 = new Size(260, 131);
      Size size13 = size1;
      groupBox2_2.Size = size13;
      this.GroupBox2.TabIndex = 10;
      this.GroupBox2.TabStop = false;
      this.GroupBox2.Text = "Sector";
      this.Label8.AutoSize = true;
      this.Label8.BackColor = Color.Orange;
      Label label8_1 = this.Label8;
      point1 = new Point(6, 107);
      Point point14 = point1;
      label8_1.Location = point14;
      this.Label8.Name = "Label8";
      Label label8_2 = this.Label8;
      size1 = new Size(107, 12);
      Size size14 = size1;
      label8_2.Size = size14;
      this.Label8.TabIndex = 20;
      this.Label8.Text = "Sector N and Block N";
      this.Button3.Enabled = false;
      Button button3_1 = this.Button3;
      point1 = new Point(119, 102);
      Point point15 = point1;
      button3_1.Location = point15;
      this.Button3.Name = "Button3";
      Button button3_2 = this.Button3;
      size1 = new Size(117, 23);
      Size size15 = size1;
      button3_2.Size = size15;
      this.Button3.TabIndex = 19;
      this.Button3.Text = "Write Key to E2";
      this.Button3.UseVisualStyleBackColor = true;
      this.CmbKeyMode.FormattingEnabled = true;
      ComboBox cmbKeyMode1 = this.CmbKeyMode;
      point1 = new Point(179, 21);
      Point point16 = point1;
      cmbKeyMode1.Location = point16;
      this.CmbKeyMode.Name = "CmbKeyMode";
      ComboBox cmbKeyMode2 = this.CmbKeyMode;
      size1 = new Size(57, 20);
      Size size16 = size1;
      cmbKeyMode2.Size = size16;
      this.CmbKeyMode.TabIndex = 18;
      this.Button2.Enabled = false;
      Button button2_1 = this.Button2;
      point1 = new Point(76, 76);
      Point point17 = point1;
      button2_1.Location = point17;
      this.Button2.Name = "Button2";
      Button button2_2 = this.Button2;
      size1 = new Size(160, 23);
      Size size17 = size1;
      button2_2.Size = size17;
      this.Button2.TabIndex = 17;
      this.Button2.Text = "Change Access Conditions";
      this.Button2.UseVisualStyleBackColor = true;
      this.Label5.AutoSize = true;
      this.Label5.BackColor = Color.Orange;
      Label label5_1 = this.Label5;
      point1 = new Point(20, 24);
      Point point18 = point1;
      label5_1.Location = point18;
      this.Label5.Name = "Label5";
      Label label5_2 = this.Label5;
      size1 = new Size(34, 12);
      Size size18 = size1;
      label5_2.Size = size18;
      this.Label5.TabIndex = 15;
      this.Label5.Text = "Sector";
      this.CmbSector.FormattingEnabled = true;
      ComboBox cmbSector1 = this.CmbSector;
      point1 = new Point(76, 21);
      Point point19 = point1;
      cmbSector1.Location = point19;
      this.CmbSector.Name = "CmbSector";
      ComboBox cmbSector2 = this.CmbSector;
      size1 = new Size(97, 20);
      Size size19 = size1;
      cmbSector2.Size = size19;
      this.CmbSector.TabIndex = 14;
      this.lblNewKey.AutoSize = true;
      this.lblNewKey.BackColor = Color.Orange;
      Label lblNewKey1 = this.lblNewKey;
      point1 = new Point(22, 76);
      Point point20 = point1;
      lblNewKey1.Location = point20;
      this.lblNewKey.Name = "lblNewKey";
      Label lblNewKey2 = this.lblNewKey;
      size1 = new Size(48, 12);
      Size size20 = size1;
      lblNewKey2.Size = size20;
      this.lblNewKey.TabIndex = 13;
      this.lblNewKey.Text = "New Key";
      this.lblNewKey.Visible = false;
      this.lblKey.AutoSize = true;
      this.lblKey.BackColor = Color.Orange;
      Label lblKey1 = this.lblKey;
      point1 = new Point(20, 55);
      Point point21 = point1;
      lblKey1.Location = point21;
      this.lblKey.Name = "lblKey";
      Label lblKey2 = this.lblKey;
      size1 = new Size(24, 12);
      Size size21 = size1;
      lblKey2.Size = size21;
      this.lblKey.TabIndex = 12;
      this.lblKey.Text = "Key";
      TextBox txtNewKey1 = this.txtNewKey;
      point1 = new Point(76, 73);
      Point point22 = point1;
      txtNewKey1.Location = point22;
      this.txtNewKey.MaxLength = 12;
      this.txtNewKey.Name = "txtNewKey";
      TextBox txtNewKey2 = this.txtNewKey;
      size1 = new Size(160, 22);
      Size size22 = size1;
      txtNewKey2.Size = size22;
      this.txtNewKey.TabIndex = 11;
      this.txtNewKey.Text = "FFFFFFFFFFFF";
      this.txtNewKey.Visible = false;
      TextBox txtKey1 = this.txtKey;
      point1 = new Point(76, 47);
      Point point23 = point1;
      txtKey1.Location = point23;
      this.txtKey.MaxLength = 12;
      this.txtKey.Name = "txtKey";
      TextBox txtKey2 = this.txtKey;
      size1 = new Size(160, 22);
      Size size23 = size1;
      txtKey2.Size = size23;
      this.txtKey.TabIndex = 10;
      this.txtKey.Text = "FFFFFFFFFFFF";
      this.BtnSerialNumber.Enabled = false;
      Button btnSerialNumber1 = this.BtnSerialNumber;
      point1 = new Point(149, 17);
      Point point24 = point1;
      btnSerialNumber1.Location = point24;
      this.BtnSerialNumber.Name = "BtnSerialNumber";
      Button btnSerialNumber2 = this.BtnSerialNumber;
      size1 = new Size(105, 27);
      Size size24 = size1;
      btnSerialNumber2.Size = size24;
      this.BtnSerialNumber.TabIndex = 17;
      this.BtnSerialNumber.Text = "Get Serial Number";
      this.BtnSerialNumber.UseVisualStyleBackColor = true;
      this.GroupBox3.BackgroundImage = (Image) componentResourceManager.GetObject("GroupBox3.BackgroundImage");
      this.GroupBox3.Controls.Add((Control) this.CheckedListBox1);
      this.GroupBox3.Controls.Add((Control) this.CheckBox16);
      GroupBox groupBox3_1 = this.GroupBox3;
      point1 = new Point(289, 12);
      Point point25 = point1;
      groupBox3_1.Location = point25;
      this.GroupBox3.Name = "GroupBox3";
      GroupBox groupBox3_2 = this.GroupBox3;
      size1 = new Size(500, 109);
      Size size25 = size1;
      groupBox3_2.Size = size25;
      this.GroupBox3.TabIndex = 11;
      this.GroupBox3.TabStop = false;
      this.GroupBox3.Text = "Read Data";
      this.CheckedListBox1.CheckOnClick = true;
      this.CheckedListBox1.FormattingEnabled = true;
      CheckedListBox checkedListBox1_1 = this.CheckedListBox1;
      point1 = new Point(16, 17);
      Point point26 = point1;
      checkedListBox1_1.Location = point26;
      this.CheckedListBox1.MultiColumn = true;
      this.CheckedListBox1.Name = "CheckedListBox1";
      CheckedListBox checkedListBox1_2 = this.CheckedListBox1;
      size1 = new Size(478, 89);
      Size size26 = size1;
      checkedListBox1_2.Size = size26;
      this.CheckedListBox1.TabIndex = 14;
      this.CheckBox16.AutoSize = true;
      this.CheckBox16.BackgroundImage = (Image) componentResourceManager.GetObject("CheckBox16.BackgroundImage");
      this.CheckBox16.Enabled = false;
      CheckBox checkBox16_1 = this.CheckBox16;
      point1 = new Point(303, 115);
      Point point27 = point1;
      checkBox16_1.Location = point27;
      this.CheckBox16.Name = "CheckBox16";
      CheckBox checkBox16_2 = this.CheckBox16;
      size1 = new Size(67, 16);
      Size size27 = size1;
      checkBox16_2.Size = size27;
      this.CheckBox16.TabIndex = 35;
      this.CheckBox16.Text = "Block 15";
      this.CheckBox16.UseVisualStyleBackColor = true;
      this.CheckBox16.Visible = false;
      Button btnClearData1 = this.BtnClearData;
      point1 = new Point(143, 394);
      Point point28 = point1;
      btnClearData1.Location = point28;
      this.BtnClearData.Name = "BtnClearData";
      Button btnClearData2 = this.BtnClearData;
      size1 = new Size(105, 30);
      Size size28 = size1;
      btnClearData2.Size = size28;
      this.BtnClearData.TabIndex = 12;
      this.BtnClearData.Text = "Clear Data";
      this.BtnClearData.UseVisualStyleBackColor = true;
      this.Timer1.Interval = 1000;
      this.GroupBox4.BackgroundImage = (Image) componentResourceManager.GetObject("GroupBox4.BackgroundImage");
      this.GroupBox4.Controls.Add((Control) this.Label7);
      this.GroupBox4.Controls.Add((Control) this.Label6);
      this.GroupBox4.Controls.Add((Control) this.txtBlock2);
      this.GroupBox4.Controls.Add((Control) this.txtBlock1);
      this.GroupBox4.Controls.Add((Control) this.txtBlock0);
      this.GroupBox4.Controls.Add((Control) this.lblblock);
      this.GroupBox4.Controls.Add((Control) this.CmbBlock);
      this.GroupBox4.Controls.Add((Control) this.CheckBox17);
      GroupBox groupBox4_1 = this.GroupBox4;
      point1 = new Point(289, (int) sbyte.MaxValue);
      Point point29 = point1;
      groupBox4_1.Location = point29;
      this.GroupBox4.Name = "GroupBox4";
      GroupBox groupBox4_2 = this.GroupBox4;
      size1 = new Size(500, 114);
      Size size29 = size1;
      groupBox4_2.Size = size29;
      this.GroupBox4.TabIndex = 13;
      this.GroupBox4.TabStop = false;
      this.GroupBox4.Text = "Write Data";
      this.Label7.AutoSize = true;
      this.Label7.BackColor = Color.Orange;
      Label label7_1 = this.Label7;
      point1 = new Point(42, 83);
      Point point30 = point1;
      label7_1.Location = point30;
      this.Label7.Name = "Label7";
      Label label7_2 = this.Label7;
      size1 = new Size(42, 12);
      Size size30 = size1;
      label7_2.Size = size30;
      this.Label7.TabIndex = 42;
      this.Label7.Text = "Block 2";
      this.Label6.AutoSize = true;
      this.Label6.BackColor = Color.Orange;
      Label label6_1 = this.Label6;
      point1 = new Point(42, 52);
      Point point31 = point1;
      label6_1.Location = point31;
      this.Label6.Name = "Label6";
      Label label6_2 = this.Label6;
      size1 = new Size(42, 12);
      Size size31 = size1;
      label6_2.Size = size31;
      this.Label6.TabIndex = 41;
      this.Label6.Text = "Block 1";
      TextBox txtBlock2_1 = this.txtBlock2;
      point1 = new Point(114, 78);
      Point point32 = point1;
      txtBlock2_1.Location = point32;
      this.txtBlock2.MaxLength = 32;
      this.txtBlock2.Name = "txtBlock2";
      TextBox txtBlock2_2 = this.txtBlock2;
      size1 = new Size(341, 22);
      Size size32 = size1;
      txtBlock2_2.Size = size32;
      this.txtBlock2.TabIndex = 40;
      TextBox txtBlock1_1 = this.txtBlock1;
      point1 = new Point(114, 49);
      Point point33 = point1;
      txtBlock1_1.Location = point33;
      this.txtBlock1.MaxLength = 32;
      this.txtBlock1.Name = "txtBlock1";
      TextBox txtBlock1_2 = this.txtBlock1;
      size1 = new Size(341, 22);
      Size size33 = size1;
      txtBlock1_2.Size = size33;
      this.txtBlock1.TabIndex = 39;
      TextBox txtBlock0_1 = this.txtBlock0;
      point1 = new Point(114, 21);
      Point point34 = point1;
      txtBlock0_1.Location = point34;
      this.txtBlock0.MaxLength = 32;
      this.txtBlock0.Name = "txtBlock0";
      TextBox txtBlock0_2 = this.txtBlock0;
      size1 = new Size(341, 22);
      Size size34 = size1;
      txtBlock0_2.Size = size34;
      this.txtBlock0.TabIndex = 38;
      this.lblblock.AutoSize = true;
      this.lblblock.BackColor = Color.Orange;
      Label lblblock1 = this.lblblock;
      point1 = new Point(42, 25);
      Point point35 = point1;
      lblblock1.Location = point35;
      this.lblblock.Name = "lblblock";
      Label lblblock2 = this.lblblock;
      size1 = new Size(42, 12);
      Size size35 = size1;
      lblblock2.Size = size35;
      this.lblblock.TabIndex = 37;
      this.lblblock.Text = "Block 0";
      this.CmbBlock.DropDownStyle = ComboBoxStyle.DropDownList;
      this.CmbBlock.Enabled = false;
      this.CmbBlock.FormattingEnabled = true;
      ComboBox cmbBlock1 = this.CmbBlock;
      point1 = new Point(-35, 25);
      Point point36 = point1;
      cmbBlock1.Location = point36;
      this.CmbBlock.Name = "CmbBlock";
      ComboBox cmbBlock2 = this.CmbBlock;
      size1 = new Size(60, 20);
      Size size36 = size1;
      cmbBlock2.Size = size36;
      this.CmbBlock.TabIndex = 36;
      this.CmbBlock.Visible = false;
      this.CheckBox17.AutoSize = true;
      this.CheckBox17.BackgroundImage = (Image) componentResourceManager.GetObject("CheckBox17.BackgroundImage");
      this.CheckBox17.Enabled = false;
      CheckBox checkBox17_1 = this.CheckBox17;
      point1 = new Point(303, 115);
      Point point37 = point1;
      checkBox17_1.Location = point37;
      this.CheckBox17.Name = "CheckBox17";
      CheckBox checkBox17_2 = this.CheckBox17;
      size1 = new Size(67, 16);
      Size size37 = size1;
      checkBox17_2.Size = size37;
      this.CheckBox17.TabIndex = 35;
      this.CheckBox17.Text = "Block 15";
      this.CheckBox17.UseVisualStyleBackColor = true;
      this.CheckBox17.Visible = false;
      this.BtnGetFirmVersion.Enabled = false;
      this.BtnGetFirmVersion.Font = new Font("新細明體", 8f, FontStyle.Regular, GraphicsUnit.Point, (byte) 136);
      Button btnGetFirmVersion1 = this.BtnGetFirmVersion;
      point1 = new Point(28, 396);
      Point point38 = point1;
      btnGetFirmVersion1.Location = point38;
      this.BtnGetFirmVersion.Name = "BtnGetFirmVersion";
      Button btnGetFirmVersion2 = this.BtnGetFirmVersion;
      size1 = new Size(105, 28);
      Size size38 = size1;
      btnGetFirmVersion2.Size = size38;
      this.BtnGetFirmVersion.TabIndex = 14;
      this.BtnGetFirmVersion.Text = "Get FirmwareVersion\r\n";
      this.BtnGetFirmVersion.UseVisualStyleBackColor = true;
      this.ComAntenna.DropDownStyle = ComboBoxStyle.DropDownList;
      this.ComAntenna.Enabled = false;
      this.ComAntenna.FormattingEnabled = true;
      this.ComAntenna.Items.AddRange(new object[2]
      {
        (object) "Open Antenna",
        (object) "Close Antenna"
      });
      ComboBox comAntenna1 = this.ComAntenna;
      point1 = new Point(28, 431);
      Point point39 = point1;
      comAntenna1.Location = point39;
      this.ComAntenna.Name = "ComAntenna";
      ComboBox comAntenna2 = this.ComAntenna;
      size1 = new Size(105, 20);
      Size size39 = size1;
      comAntenna2.Size = size39;
      this.ComAntenna.TabIndex = 15;
      this.ChkWithAddress.AutoSize = true;
      this.ChkWithAddress.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.ChkWithAddress.Checked = true;
      this.ChkWithAddress.CheckState = CheckState.Checked;
      CheckBox chkWithAddress1 = this.ChkWithAddress;
      point1 = new Point(22, 11);
      Point point40 = point1;
      chkWithAddress1.Location = point40;
      this.ChkWithAddress.Name = "ChkWithAddress";
      CheckBox chkWithAddress2 = this.ChkWithAddress;
      size1 = new Size(87, 16);
      Size size40 = size1;
      chkWithAddress2.Size = size40;
      this.ChkWithAddress.TabIndex = 16;
      this.ChkWithAddress.Text = "With Address";
      this.ChkWithAddress.UseVisualStyleBackColor = true;
      this.CmbAddress.FormattingEnabled = true;
      ComboBox cmbAddress1 = this.CmbAddress;
      point1 = new Point(76, 33);
      Point point41 = point1;
      cmbAddress1.Location = point41;
      this.CmbAddress.Name = "CmbAddress";
      ComboBox cmbAddress2 = this.CmbAddress;
      size1 = new Size(59, 20);
      Size size41 = size1;
      cmbAddress2.Size = size41;
      this.CmbAddress.TabIndex = 17;
      this.GroupBox5.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.GroupBox5.Controls.Add((Control) this.BtnSerialNumber);
      this.GroupBox5.Controls.Add((Control) this.Button1);
      this.GroupBox5.Controls.Add((Control) this.Label4);
      this.GroupBox5.Controls.Add((Control) this.cmbNewRAD);
      this.GroupBox5.Controls.Add((Control) this.Label3);
      this.GroupBox5.Controls.Add((Control) this.CmbAddress);
      this.GroupBox5.Controls.Add((Control) this.ChkWithAddress);
      GroupBox groupBox5_1 = this.GroupBox5;
      point1 = new Point(12, 260);
      Point point42 = point1;
      groupBox5_1.Location = point42;
      this.GroupBox5.Name = "GroupBox5";
      GroupBox groupBox5_2 = this.GroupBox5;
      size1 = new Size(260, 94);
      Size size42 = size1;
      groupBox5_2.Size = size42;
      this.GroupBox5.TabIndex = 18;
      this.GroupBox5.TabStop = false;
      this.GroupBox5.Text = "RAD";
      this.Button1.Enabled = false;
      Button button1_1 = this.Button1;
      point1 = new Point(154, 50);
      Point point43 = point1;
      button1_1.Location = point43;
      this.Button1.Name = "Button1";
      Button button1_2 = this.Button1;
      size1 = new Size(82, 29);
      Size size43 = size1;
      button1_2.Size = size43;
      this.Button1.TabIndex = 22;
      this.Button1.Text = "Change RAD";
      this.Button1.UseVisualStyleBackColor = true;
      this.Label4.AutoSize = true;
      this.Label4.BackColor = Color.Orange;
      Label label4_1 = this.Label4;
      point1 = new Point(14, 59);
      Point point44 = point1;
      label4_1.Location = point44;
      this.Label4.Name = "Label4";
      Label label4_2 = this.Label4;
      size1 = new Size(53, 12);
      Size size44 = size1;
      label4_2.Size = size44;
      this.Label4.TabIndex = 20;
      this.Label4.Text = "New RAD";
      this.cmbNewRAD.FormattingEnabled = true;
      ComboBox cmbNewRad1 = this.cmbNewRAD;
      point1 = new Point(76, 59);
      Point point45 = point1;
      cmbNewRad1.Location = point45;
      this.cmbNewRAD.Name = "cmbNewRAD";
      ComboBox cmbNewRad2 = this.cmbNewRAD;
      size1 = new Size(59, 20);
      Size size45 = size1;
      cmbNewRad2.Size = size45;
      this.cmbNewRAD.TabIndex = 19;
      this.Label3.AutoSize = true;
      this.Label3.BackColor = Color.Orange;
      Label label3_1 = this.Label3;
      point1 = new Point(25, 36);
      Point point46 = point1;
      label3_1.Location = point46;
      this.Label3.Name = "Label3";
      Label label3_2 = this.Label3;
      size1 = new Size(29, 12);
      Size size46 = size1;
      label3_2.Size = size46;
      this.Label3.TabIndex = 18;
      this.Label3.Text = "RAD";
      this.CheckBox1.AutoSize = true;
      this.CheckBox1.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.CheckBox1.Enabled = false;
      CheckBox checkBox1_1 = this.CheckBox1;
      point1 = new Point(150, 436);
      Point point47 = point1;
      checkBox1_1.Location = point47;
      this.CheckBox1.Name = "CheckBox1";
      CheckBox checkBox1_2 = this.CheckBox1;
      size1 = new Size(98, 16);
      Size size47 = size1;
      checkBox1_2.Size = size47;
      this.CheckBox1.TabIndex = 24;
      this.CheckBox1.Text = "Auto Scan Card";
      this.CheckBox1.UseVisualStyleBackColor = true;
      this.CheckBox2.AutoSize = true;
      this.CheckBox2.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.CheckBox2.Enabled = false;
      CheckBox checkBox2_1 = this.CheckBox2;
      point1 = new Point(150, 458);
      Point point48 = point1;
      checkBox2_1.Location = point48;
      this.CheckBox2.Name = "CheckBox2";
      CheckBox checkBox2_2 = this.CheckBox2;
      size1 = new Size(114, 16);
      Size size48 = size1;
      checkBox2_2.Size = size48;
      this.CheckBox2.TabIndex = 25;
      this.CheckBox2.Text = "Auto Reader Block";
      this.CheckBox2.UseVisualStyleBackColor = true;
      this.CheckBox2.Visible = false;
      this.AutoScaleDimensions = new SizeF(6f, 12f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      size1 = new Size(804, 475);
      this.ClientSize = size1;
      this.Controls.Add((Control) this.CheckBox2);
      this.Controls.Add((Control) this.CheckBox1);
      this.Controls.Add((Control) this.GroupBox5);
      this.Controls.Add((Control) this.ComAntenna);
      this.Controls.Add((Control) this.BtnGetFirmVersion);
      this.Controls.Add((Control) this.GroupBox4);
      this.Controls.Add((Control) this.BtnClearData);
      this.Controls.Add((Control) this.GroupBox3);
      this.Controls.Add((Control) this.GroupBox2);
      this.Controls.Add((Control) this.BtnWriteData);
      this.Controls.Add((Control) this.BtnReadData);
      this.Controls.Add((Control) this.LB);
      this.Controls.Add((Control) this.BtnChangeKey);
      this.Controls.Add((Control) this.GroupBox1);
      this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
      this.MaximizeBox = false;
      this.Name = nameof (frmMain);
      this.GroupBox1.ResumeLayout(false);
      this.GroupBox1.PerformLayout();
      this.GroupBox2.ResumeLayout(false);
      this.GroupBox2.PerformLayout();
      this.GroupBox3.ResumeLayout(false);
      this.GroupBox3.PerformLayout();
      this.GroupBox4.ResumeLayout(false);
      this.GroupBox4.PerformLayout();
      this.GroupBox5.ResumeLayout(false);
      this.GroupBox5.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    internal virtual GroupBox GroupBox1
    {
      [DebuggerNonUserCode] get => this._GroupBox1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._GroupBox1 = value;
      }
    }

    internal virtual ComboBox cmbBaudRate
    {
      [DebuggerNonUserCode] get => this._cmbBaudRate;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._cmbBaudRate = value;
      }
    }

    internal virtual Label Label2
    {
      [DebuggerNonUserCode] get => this._Label2;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label2 = value;
    }

    internal virtual ComboBox cmbPort
    {
      [DebuggerNonUserCode] get => this._cmbPort;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._cmbPort = value;
      }
    }

    internal virtual Label Label1
    {
      [DebuggerNonUserCode] get => this._Label1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label1 = value;
    }

    internal virtual SerialPort Serial_Comm
    {
      [DebuggerNonUserCode] get => this._Serial_Comm;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._Serial_Comm = value;
      }
    }

    internal virtual Button BtnOpenDevice
    {
      [DebuggerNonUserCode] get => this._BtnOpenDevice;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnOpenDevice != null)
          this._BtnOpenDevice.Click -= new EventHandler(this.btnOpendevice_Click);
        this._BtnOpenDevice = value;
        if (this._BtnOpenDevice == null)
          return;
        this._BtnOpenDevice.Click += new EventHandler(this.btnOpendevice_Click);
      }
    }

    internal virtual ListBox LB
    {
      [DebuggerNonUserCode] get => this._LB;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._LB != null)
        {
          this._LB.SelectedIndexChanged -= new EventHandler(this.LB_SelectedIndexChanged);
          this._LB.Invalidated -= new InvalidateEventHandler(this.LB_Invalidated);
          this._LB.DrawItem -= new DrawItemEventHandler(this.LB_DrawItem);
        }
        this._LB = value;
        if (this._LB == null)
          return;
        this._LB.SelectedIndexChanged += new EventHandler(this.LB_SelectedIndexChanged);
        this._LB.Invalidated += new InvalidateEventHandler(this.LB_Invalidated);
        this._LB.DrawItem += new DrawItemEventHandler(this.LB_DrawItem);
      }
    }

    internal virtual Button BtnReadData
    {
      [DebuggerNonUserCode] get => this._BtnReadData;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnReadData != null)
          this._BtnReadData.Click -= new EventHandler(this.BtnReadData_Click);
        this._BtnReadData = value;
        if (this._BtnReadData == null)
          return;
        this._BtnReadData.Click += new EventHandler(this.BtnReadData_Click);
      }
    }

    internal virtual Button BtnWriteData
    {
      [DebuggerNonUserCode] get => this._BtnWriteData;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnWriteData != null)
          this._BtnWriteData.Click -= new EventHandler(this.BtnWriteData_Click);
        this._BtnWriteData = value;
        if (this._BtnWriteData == null)
          return;
        this._BtnWriteData.Click += new EventHandler(this.BtnWriteData_Click);
      }
    }

    internal virtual Button BtnChangeKey
    {
      [DebuggerNonUserCode] get => this._BtnChangeKey;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnChangeKey != null)
          this._BtnChangeKey.Click -= new EventHandler(this.BtnChangeKey_Click);
        this._BtnChangeKey = value;
        if (this._BtnChangeKey == null)
          return;
        this._BtnChangeKey.Click += new EventHandler(this.BtnChangeKey_Click);
      }
    }

    internal virtual GroupBox GroupBox2
    {
      [DebuggerNonUserCode] get => this._GroupBox2;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._GroupBox2 = value;
      }
    }

    internal virtual Label lblNewKey
    {
      [DebuggerNonUserCode] get => this._lblNewKey;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._lblNewKey = value;
      }
    }

    internal virtual Label lblKey
    {
      [DebuggerNonUserCode] get => this._lblKey;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._lblKey = value;
    }

    internal virtual TextBox txtNewKey
    {
      [DebuggerNonUserCode] get => this._txtNewKey;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._txtNewKey = value;
      }
    }

    internal virtual TextBox txtKey
    {
      [DebuggerNonUserCode] get => this._txtKey;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._txtKey != null)
          this._txtKey.TextChanged -= new EventHandler(this.txtKey_TextChanged);
        this._txtKey = value;
        if (this._txtKey == null)
          return;
        this._txtKey.TextChanged += new EventHandler(this.txtKey_TextChanged);
      }
    }

    internal virtual Label Label5
    {
      [DebuggerNonUserCode] get => this._Label5;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label5 = value;
    }

    internal virtual ComboBox CmbSector
    {
      [DebuggerNonUserCode] get => this._CmbSector;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._CmbSector != null)
          this._CmbSector.SelectedIndexChanged -= new EventHandler(this.CmbSector_SelectedIndexChanged);
        this._CmbSector = value;
        if (this._CmbSector == null)
          return;
        this._CmbSector.SelectedIndexChanged += new EventHandler(this.CmbSector_SelectedIndexChanged);
      }
    }

    internal virtual GroupBox GroupBox3
    {
      [DebuggerNonUserCode] get => this._GroupBox3;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._GroupBox3 = value;
      }
    }

    internal virtual CheckBox CheckBox16
    {
      [DebuggerNonUserCode] get => this._CheckBox16;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._CheckBox16 = value;
      }
    }

    internal virtual Button BtnClearData
    {
      [DebuggerNonUserCode] get => this._BtnClearData;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnClearData != null)
          this._BtnClearData.Click -= new EventHandler(this.BtnClearData_Click);
        this._BtnClearData = value;
        if (this._BtnClearData == null)
          return;
        this._BtnClearData.Click += new EventHandler(this.BtnClearData_Click);
      }
    }

    internal virtual System.Windows.Forms.Timer Timer1
    {
      [DebuggerNonUserCode] get => this._Timer1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._Timer1 != null)
          this._Timer1.Tick -= new EventHandler(this.Timer1_Tick);
        this._Timer1 = value;
        if (this._Timer1 == null)
          return;
        this._Timer1.Tick += new EventHandler(this.Timer1_Tick);
      }
    }

    internal virtual GroupBox GroupBox4
    {
      [DebuggerNonUserCode] get => this._GroupBox4;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._GroupBox4 = value;
      }
    }

    internal virtual Label lblblock
    {
      [DebuggerNonUserCode] get => this._lblblock;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._lblblock = value;
      }
    }

    internal virtual ComboBox CmbBlock
    {
      [DebuggerNonUserCode] get => this._CmbBlock;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._CmbBlock = value;
      }
    }

    internal virtual CheckBox CheckBox17
    {
      [DebuggerNonUserCode] get => this._CheckBox17;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._CheckBox17 = value;
      }
    }

    internal virtual TextBox txtBlock0
    {
      [DebuggerNonUserCode] get => this._txtBlock0;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._txtBlock0 = value;
      }
    }

    internal virtual CheckedListBox CheckedListBox1
    {
      [DebuggerNonUserCode] get => this._CheckedListBox1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._CheckedListBox1 = value;
      }
    }

    internal virtual Button BtnGetFirmVersion
    {
      [DebuggerNonUserCode] get => this._BtnGetFirmVersion;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnGetFirmVersion != null)
          this._BtnGetFirmVersion.Click -= new EventHandler(this.BtnGetFirmVersion_Click);
        this._BtnGetFirmVersion = value;
        if (this._BtnGetFirmVersion == null)
          return;
        this._BtnGetFirmVersion.Click += new EventHandler(this.BtnGetFirmVersion_Click);
      }
    }

    internal virtual ComboBox ComAntenna
    {
      [DebuggerNonUserCode] get => this._ComAntenna;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._ComAntenna != null)
          this._ComAntenna.SelectedIndexChanged -= new EventHandler(this.ComAntenna_SelectedIndexChanged);
        this._ComAntenna = value;
        if (this._ComAntenna == null)
          return;
        this._ComAntenna.SelectedIndexChanged += new EventHandler(this.ComAntenna_SelectedIndexChanged);
      }
    }

    internal virtual Button BtnOpenCom
    {
      [DebuggerNonUserCode] get => this._BtnOpenCom;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnOpenCom != null)
          this._BtnOpenCom.Click -= new EventHandler(this.btnopencom_Click);
        this._BtnOpenCom = value;
        if (this._BtnOpenCom == null)
          return;
        this._BtnOpenCom.Click += new EventHandler(this.btnopencom_Click);
      }
    }

    internal virtual CheckBox ChkWithAddress
    {
      [DebuggerNonUserCode] get => this._ChkWithAddress;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._ChkWithAddress != null)
          this._ChkWithAddress.CheckedChanged -= new EventHandler(this.ChkWithAddress_CheckedChanged);
        this._ChkWithAddress = value;
        if (this._ChkWithAddress == null)
          return;
        this._ChkWithAddress.CheckedChanged += new EventHandler(this.ChkWithAddress_CheckedChanged);
      }
    }

    internal virtual ComboBox CmbAddress
    {
      [DebuggerNonUserCode] get => this._CmbAddress;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._CmbAddress != null)
          this._CmbAddress.KeyPress -= new KeyPressEventHandler(this.CmbAddress_KeyPress);
        this._CmbAddress = value;
        if (this._CmbAddress == null)
          return;
        this._CmbAddress.KeyPress += new KeyPressEventHandler(this.CmbAddress_KeyPress);
      }
    }

    internal virtual GroupBox GroupBox5
    {
      [DebuggerNonUserCode] get => this._GroupBox5;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._GroupBox5 = value;
      }
    }

    internal virtual Button Button1
    {
      [DebuggerNonUserCode] get => this._Button1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._Button1 != null)
          this._Button1.Click -= new EventHandler(this.Button1_Click);
        this._Button1 = value;
        if (this._Button1 == null)
          return;
        this._Button1.Click += new EventHandler(this.Button1_Click);
      }
    }

    internal virtual Label Label4
    {
      [DebuggerNonUserCode] get => this._Label4;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label4 = value;
    }

    internal virtual ComboBox cmbNewRAD
    {
      [DebuggerNonUserCode] get => this._cmbNewRAD;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._cmbNewRAD = value;
      }
    }

    internal virtual Label Label3
    {
      [DebuggerNonUserCode] get => this._Label3;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label3 = value;
    }

    internal virtual CheckBox CheckBox1
    {
      [DebuggerNonUserCode] get => this._CheckBox1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._CheckBox1 != null)
          this._CheckBox1.CheckedChanged -= new EventHandler(this.CheckBox1_CheckedChanged);
        this._CheckBox1 = value;
        if (this._CheckBox1 == null)
          return;
        this._CheckBox1.CheckedChanged += new EventHandler(this.CheckBox1_CheckedChanged);
      }
    }

    internal virtual Button BtnSerialNumber
    {
      [DebuggerNonUserCode] get => this._BtnSerialNumber;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnSerialNumber != null)
          this._BtnSerialNumber.Click -= new EventHandler(this.Button2_Click);
        this._BtnSerialNumber = value;
        if (this._BtnSerialNumber == null)
          return;
        this._BtnSerialNumber.Click += new EventHandler(this.Button2_Click);
      }
    }

    internal virtual Button Button2
    {
      [DebuggerNonUserCode] get => this._Button2;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._Button2 != null)
          this._Button2.Click -= new EventHandler(this.Button2_Click_1);
        this._Button2 = value;
        if (this._Button2 == null)
          return;
        this._Button2.Click += new EventHandler(this.Button2_Click_1);
      }
    }

    internal virtual ComboBox CmbKeyMode
    {
      [DebuggerNonUserCode] get => this._CmbKeyMode;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._CmbKeyMode = value;
      }
    }

    internal virtual TextBox txtBlock2
    {
      [DebuggerNonUserCode] get => this._txtBlock2;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._txtBlock2 = value;
      }
    }

    internal virtual TextBox txtBlock1
    {
      [DebuggerNonUserCode] get => this._txtBlock1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._txtBlock1 = value;
      }
    }

    internal virtual Label Label7
    {
      [DebuggerNonUserCode] get => this._Label7;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label7 = value;
    }

    internal virtual Label Label6
    {
      [DebuggerNonUserCode] get => this._Label6;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label6 = value;
    }

    internal virtual ToolTip ToolTip1
    {
      [DebuggerNonUserCode] get => this._ToolTip1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._ToolTip1 = value;
      }
    }

    internal virtual CheckBox CheckBox2
    {
      [DebuggerNonUserCode] get => this._CheckBox2;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._CheckBox2 != null)
          this._CheckBox2.CheckedChanged -= new EventHandler(this.CheckBox2_CheckedChanged);
        this._CheckBox2 = value;
        if (this._CheckBox2 == null)
          return;
        this._CheckBox2.CheckedChanged += new EventHandler(this.CheckBox2_CheckedChanged);
      }
    }

    internal virtual Label Label8
    {
      [DebuggerNonUserCode] get => this._Label8;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label8 = value;
    }

    internal virtual Button Button3
    {
      [DebuggerNonUserCode] get => this._Button3;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._Button3 != null)
          this._Button3.Click -= new EventHandler(this.Button3_Click);
        this._Button3 = value;
        if (this._Button3 == null)
          return;
        this._Button3.Click += new EventHandler(this.Button3_Click);
      }
    }

    private virtual frmKey f
    {
      [DebuggerNonUserCode] get => this._f;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._f = value;
    }

    private void BtnClearData_Click(object sender, EventArgs e) => this.LB.Items.Clear();

    private void frmMain_Load(object sender, EventArgs e)
    {
      try
      {
        this.Text = MyProject.Application.Info.Title + " V " + MyProject.Application.Info.Version.ToString();
        int count = MyProject.Computer.Ports.SerialPortNames.Count;
        int num = 1;
        while (num <= count)
        {
          this.cmbPort.Items.Add((object) MyProject.Computer.Ports.SerialPortNames[checked (num - 1)]);
          checked { ++num; }
        }
        this.CmbKeyMode.Items.Add((object) "Key A");
        this.CmbKeyMode.Items.Add((object) "Key B");
        this.CmbKeyMode.SelectedIndex = 0;
        this.cmbBaudRate.Items.Add((object) "4800");
        this.cmbBaudRate.Items.Add((object) "9600");
        this.cmbBaudRate.Items.Add((object) "14400");
        this.cmbBaudRate.Items.Add((object) "19200");
        this.cmbBaudRate.Items.Add((object) "28800");
        this.cmbBaudRate.Items.Add((object) "38400");
        this.cmbPort.SelectedIndex = 0;
        this.cmbBaudRate.SelectedIndex = 3;
        this.CmbAddress.Items.Clear();
        this.cmbNewRAD.Items.Clear();
        int Number = 0;
        do
        {
                    
          this.CmbAddress.Items.Add((object) Module1.Fstr(Conversion.Hex(Number).ToString(), 2));
          this.cmbNewRAD.Items.Add((object) Module1.Fstr(Conversion.Hex(Number).ToString(), 2));
          checked { ++Number; }
        }
        while (Number <= 254);
        if (this.CmbAddress.Items.Count <= 0)
          return;
        this.CmbAddress.SelectedIndex = 0;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void btnOpendevice_Click(object sender, EventArgs e)
    {
      try
      {
        this.ComAntenna.SelectedIndex = 1;
        long tRate = this.cmbBaudRate.SelectedIndex >= 0 ? Conversions.ToLong(Conversion.Int(RuntimeHelpers.GetObjectValue(this.cmbBaudRate.SelectedItem))) : 19200L;
        string text = this.cmbPort.Text;
        int num = 0;
        bool flag;
        do
        {
          flag = Module1.RW310.BaudRate(tRate, 500L);
          checked { ++num; }
        }
        while (!(flag | num > 2));
        if (flag)
        {
          Module1.AddLB("Device Setting " + tRate.ToString() + "bps->OK");
        }
        else
        {
          Module1.AddLB("Device Setting " + tRate.ToString() + "bps->Not OK");
          Module1.AddLB(Module1.RW310.ErrorMessage);
          this.BtnOpenDevice.Enabled = false;
          this.BtnOpenCom.Enabled = true;
          this.CheckBox1.Enabled = false;
          this.CheckBox2.Enabled = false;
        }
        Module1.RW310.Device_Address = !this.ChkWithAddress.Checked ? "00" : Module1.Fstr(Strings.Trim(this.CmbAddress.Text), 2);
        PUA310M2 rw310 = Module1.RW310;
        string iPort = text;
        long bRate = tRate;
        string str = "";
        ref string local = ref str;
        if (rw310.OpenComport(iPort, bRate, ref local))
        {
          Module1.AddLB(text + " ->OK");
        }
        else
        {
          Module1.AddLB(text + "->Not OK");
          Module1.AddLB(Module1.RW310.ErrorMessage);
          this.BtnReadData.Enabled = false;
          this.BtnWriteData.Enabled = false;
          this.BtnGetFirmVersion.Enabled = false;
          this.ComAntenna.Enabled = false;
          this.Button1.Enabled = false;
        }
        if (!flag)
          return;
        this.ComAntenna.SelectedIndex = 1;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void OpenCom()
    {
      try
      {
        Module1.RW310.CloseComport();
        long num1 = this.cmbBaudRate.SelectedIndex >= 0 ? Conversions.ToLong(Conversion.Int(RuntimeHelpers.GetObjectValue(this.cmbBaudRate.SelectedItem))) : 19200L;
        int num2 = this.cmbPort.SelectedIndex >= 0 ? checked (this.cmbPort.SelectedIndex + 1) : 1;
        PUA310M2 rw310 = Module1.RW310;
        string iPort = Conversions.ToString(num2);
        long bRate = num1;
        string str = "";
        ref string local = ref str;
        if (rw310.OpenComport(iPort, bRate, ref local))
        {
          Module1.AddLB("COM " + num2.ToString() + "," + num1.ToString() + "bps->OK");
        }
        else
        {
          Module1.AddLB("COM " + num2.ToString() + "," + num1.ToString() + "bps->Not OK");
          Module1.AddLB(Module1.RW310.ErrorMessage);
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void Timer1_Tick(object sender, EventArgs e)
    {
      this.CheckSerialNumberMsg(Conversions.ToString(Module1.RW310.GetSerialNumber));
    }

    private void CheckSerialNumberMsg(string MifareData)
    {
      try
      {
        string Left1 = "";
        string Left2 = "";
        if (Operators.CompareString(MifareData, "", false) == 0)
          return;
        int Start = Strings.InStrRev(MifareData, "\u0002");
        int num1 = Strings.InStrRev(MifareData, "\u0003");
        if (Start > 0)
          MifareData = Strings.Mid(MifareData, Start, checked (num1 - Start + 1));
        if (Operators.CompareString(Strings.Mid(MifareData, 6, 2), "04", false) == 0)
        {
          if (MifareData.Length > 20)
          {
            if (Operators.CompareString(Strings.Mid(MifareData, 4, 2), "14", false) == 0)
            {
              Left1 = Strings.Mid(MifareData, 8, 14);
              Left2 = Strings.Mid(MifareData, 22, 4);
            }
            else
            {
              int num2 = checked ((int) Math.Round(unchecked ((double) MifareData.Length / 22.0)));
              int num3 = 1;
              while (num3 <= num2)
              {
                Left1 = Strings.Mid(MifareData, checked (8 + (num3 - 1) * 22), 8);
                Left2 = Strings.Mid(MifareData, checked (16 + (num3 - 1) * 22), 4);
                checked { ++num3; }
              }
            }
            if (Operators.CompareString(Left1, "00000000", false) != 0 & Operators.CompareString(Left1, "", false) != 0)
            {
              Module1.AddLB("Serial Number:" + Left1);
              this.BtnReadData.Enabled = true;
              this.BtnWriteData.Enabled = true;
              this.BtnChangeKey.Enabled = true;
              if (Operators.CompareString(Left2, "0004", false) == 0)
              {
                Module1.AddLB("Card Type : ISO14443A S50");
                this.CurrentCardType = 1;
                this.AddSector("S50");
              }
              else if (Operators.CompareString(Left2, "0002", false) == 0)
              {
                Module1.AddLB("Card Type : ISO14443A S70");
                this.CurrentCardType = 2;
                this.AddSector("S70");
              }
              else if (Operators.CompareString(Left2, "0044", false) == 0)
              {
                Module1.AddLB("Card Type : ISO14443A UltraLight ");
                this.CurrentCardType = 3;
                this.AddSector("UltraLight");
              }
              else if (Operators.CompareString(Left2, "1252", false) == 0)
              {
                Module1.AddLB("Card Type : ISO15693");
                this.CurrentCardType = 3;
              }
            }
            else
            {
              this.BtnReadData.Enabled = false;
              this.BtnWriteData.Enabled = false;
              this.BtnChangeKey.Enabled = false;
              this.AddSector("");
            }
          }
          else if (Strings.InStr(MifareData, "00000000") > 0)
          {
            Module1.AddLB("Do not get the Serial Number");
            Module1.AddLB("Card Type : Unknown");
            this.CurrentCardType = 1;
            this.AddSector("S50");
          }
        }
        else if (Operators.CompareString(Strings.Mid(MifareData, 6, 2), "05", false) == 0)
          Module1.AddLB(MifareData);
        else
          Module1.RW310.GetSerialNumber = (object) "";
        Module1.RW310.GetSerialNumber = (object) "";
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void CmbSector_SelectedIndexChanged(object sender, EventArgs e)
    {
      if (this.CmbSector.Items.Count <= 0)
        return;
      if (this.CurrentCardType == 3)
      {
        if (Operators.CompareString(this.CmbSector.Text, "02", false) == 0)
        {
          this.txtBlock0.MaxLength = 4;
          int num = (int) MessageBox.Show("You will lock pages.");
        }
        else if (Operators.CompareString(this.CmbSector.Text, "03", false) == 0)
        {
          int num = (int) MessageBox.Show("The page is one-time program.");
          this.txtBlock0.MaxLength = 8;
        }
        else
          this.txtBlock0.MaxLength = 8;
      }
      else
      {
        this.txtBlock0.MaxLength = 32;
        this.AddBlock(this.CmbSector.SelectedIndex);
        if (this.CmbSector.SelectedIndex == 0)
          this.txtBlock0.Enabled = false;
        else
          this.txtBlock0.Enabled = true;
      }
    }

    private void AddSector(string tType)
    {
      try
      {
        if (Operators.CompareString(tType, "S50", false) == 0)
        {
          this.CmbSector.Items.Clear();
          int Number = 0;
          do
          {
            this.CmbSector.Items.Add((object) Module1.Fstr(Conversion.Hex(Number), 2));
            checked { ++Number; }
          }
          while (Number <= 15);
          this.CmbBlock.Enabled = true;
          this.lblblock.Enabled = true;
          this.txtBlock0.Enabled = true;
          this.txtBlock0.MaxLength = 32;
          this.txtBlock1.Enabled = true;
          this.txtBlock1.MaxLength = 32;
          this.txtBlock2.Enabled = true;
          this.txtBlock2.MaxLength = 32;
          this.Button2.Enabled = true;
          this.Button3.Enabled = true;
          this.CmbKeyMode.Enabled = true;
          this.txtKey.Enabled = true;
          this.lblKey.Enabled = true;
          this.lblNewKey.Enabled = true;
          this.CmbSector.SelectedIndex = 1;
        }
        else if (Operators.CompareString(tType, "S70", false) == 0)
        {
          this.CmbSector.Items.Clear();
          int num = 0;
          do
          {
            this.CmbSector.Items.Add((object) Conversions.ToString(num));
            checked { ++num; }
          }
          while (num <= 39);
          this.CmbBlock.Enabled = true;
          this.lblblock.Enabled = true;
          this.txtBlock0.Enabled = true;
          this.txtBlock0.MaxLength = 32;
          this.txtBlock1.Enabled = true;
          this.txtBlock1.MaxLength = 32;
          this.txtBlock2.Enabled = true;
          this.txtBlock2.MaxLength = 32;
          this.Button2.Enabled = true;
          this.Button3.Enabled = true;
          this.CmbKeyMode.Enabled = true;
          this.txtKey.Enabled = true;
          this.lblKey.Enabled = true;
          this.lblNewKey.Enabled = true;
        }
        else if (Operators.CompareString(tType, "UltraLight", false) == 0)
        {
          this.CmbSector.Items.Clear();
          int Number = 4;
          do
          {
            this.CmbSector.Items.Add((object) Module1.Fstr(Conversion.Hex(Number), 2));
            checked { ++Number; }
          }
          while (Number <= 15);
          this.CmbSector.Items.Add((object) "02");
          this.CmbSector.Items.Add((object) "03");
          this.CmbBlock.Enabled = false;
          this.lblblock.Enabled = false;
          this.txtBlock0.Enabled = true;
          this.txtBlock0.MaxLength = 8;
          this.CmbKeyMode.Enabled = false;
          this.txtKey.Enabled = false;
          this.lblKey.Enabled = false;
          this.Button2.Enabled = false;
          this.Button3.Enabled = false;
          this.lblNewKey.Enabled = false;
        }
        else
        {
          this.CmbSector.Items.Clear();
          this.CmbBlock.Items.Clear();
          this.CheckedListBox1.Items.Clear();
          this.CmbBlock.Enabled = false;
          this.lblblock.Enabled = false;
          this.txtBlock0.Enabled = false;
          this.txtBlock1.Enabled = false;
          this.txtBlock2.Enabled = false;
          this.CmbSector.Text = "";
          this.Button2.Enabled = false;
          this.Button3.Enabled = false;
          if (Information.IsNothing((object) this.f))
            return;
          this.f.Close();
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void AddBlock(int s)
    {
      try
      {
        int num = s != 0 ? 0 : 1;
        this.CheckedListBox1.Items.Clear();
        int index = num;
        while (index <= 3)
        {
          this.CheckedListBox1.Items.Add((object) ("Block" + index.ToString()));
          if (index < 3)
          {
            if (num == 1)
              this.CheckedListBox1.SetItemCheckState(checked (index - 1), CheckState.Checked);
            else
              this.CheckedListBox1.SetItemCheckState(index, CheckState.Checked);
          }
          checked { ++index; }
        }
        index = num;
        while (index <= 2)
        {
          this.CmbBlock.Items.Add((object) index.ToString());
          checked { ++index; }
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void BtnReadData_Click(object sender, EventArgs e)
    {
      try
      {
        if (this.CurrentCardType == 3)
          this.ReadDatabyPage();
        else
          this.ReadDatabyBlock();
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void ReadDatabyPage()
    {
      string str1 = Module1.Fstr(Strings.Trim(this.CmbSector.Text), 2);
      Module1.RW310.ErrorMessage = "";
      Module1.RW310.Device_Address = !this.ChkWithAddress.Checked ? "00" : Module1.Fstr(Strings.Trim(this.CmbAddress.Text), 2);
      string str2 = Module1.RW310.ReadPage(str1 + str1);
      if (Operators.CompareString(Module1.RW310.ErrorMessage, "", false) != 0)
      {
        Module1.AddLB(Module1.RW310.ErrorMessage);
      }
      else
      {
        if (Operators.CompareString(str2, "", false) == 0)
          return;
        int num = Strings.InStr(str2, "\u0002");
        string str3 = Strings.Mid(str2, checked (num + 9), 8);
        Module1.AddLB("Page" + Strings.Mid(str2, checked (num + 7), 2) + ":" + str3);
      }
    }

    private void ReadDatabyBlock()
    {
      string str1 = "";
      string str2 = Strings.Trim(this.txtKey.Text);
      string Block = "";
      string text = this.CmbSector.Text;
      if (Operators.CompareString(str2, "", false) == 0 | str2.Length < 12)
      {
        int num1 = (int) Interaction.MsgBox((object) "The Key's length should be 12!");
      }
      else if (Operators.CompareString(text, "", false) == 0)
      {
        int num2 = (int) Interaction.MsgBox((object) "Not choose sector!");
      }
      else
      {
        int index = checked (this.CheckedListBox1.Items.Count - 1);
        while (index >= 0)
        {
          str1 = !this.CheckedListBox1.GetItemChecked(index) ? str1 + "0" : str1 + "1";
          checked { index += -1; }
        }
        if (Operators.CompareString(this.CmbSector.Text, "00", false) == 0 | Operators.CompareString(this.CmbSector.Text, "0", false) == 0)
          str1 += "0";
        if (Strings.InStr(str1, "1") == 0)
        {
          int num3 = (int) Interaction.MsgBox((object) "Not Choose block!");
        }
        else
        {
          int count = this.CheckedListBox1.CheckedItems.Count;
          string str3 = Module1.Fstr(str1, 16);
          int num4 = 1;
          do
          {
            Block += Module1.BintoHex(Strings.Mid(str3, checked ((num4 - 1) * 4 + 1), 4));
            checked { ++num4; }
          }
          while (num4 <= 4);
          Module1.RW310.ErrorMessage = "";
          Module1.RW310.Device_Address = !this.ChkWithAddress.Checked ? "00" : Module1.Fstr(Strings.Trim(this.CmbAddress.Text), 2);
          string str4 = this.CmbKeyMode.SelectedIndex != 0 ? Module1.RW310.Read(text, Block, "0B", str2) : Module1.RW310.Read(text, Block, "0A", str2);
          if (Operators.CompareString(str4, "", false) == 0)
            return;
          int num5 = count;
          int num6 = 1;
          while (num6 <= num5 && this.CheckReadDataResponse(str4))
          {
            int num7;
            string str5 = Strings.Mid(str4, checked (num7 + 8), 2);
            string str6 = Strings.Mid(str4, checked (num7 + 10), 2);
            if (Operators.CompareString(Module1.RW310.ErrorMessage, "", false) != 0)
            {
              Module1.AddLB(Module1.RW310.ErrorMessage);
              break;
            }
            string str7 = Strings.Mid(str4, checked (num7 + 12), 32);
            Module1.AddLB("Sector:" + str5 + ",Block:" + str6 + ",Data:" + str7);
            str4 = Strings.Mid(str4, checked (Strings.InStr(str4, "\u0003") + 1));
            checked { ++num6; }
          }
        }
      }
    }

    private bool CheckReadDataResponse(string wResponse)
    {
      bool flag;
      try
      {
        int num1 = Strings.InStr(wResponse, "\u0002");
        int num2 = !this.ChkWithAddress.Checked ? checked ((int) Math.Round(Conversion.Val("&H" + Strings.Mid(wResponse, num1 + 1, 2)))) : checked ((int) Math.Round(Conversion.Val("&H" + Strings.Mid(wResponse, num1 + 3, 2))));
        if (Operators.CompareString(Strings.Mid(wResponse, checked (num1 + 5), 2), "05", false) == 0)
        {
          if (num2 < 10 & Operators.CompareString(Strings.Mid(wResponse, checked (num1 + num2 + 7), 1), "\u0003", false) == 0)
          {
            string Left = Strings.Mid(wResponse, checked (num1 + num2 + 3), 2);
            if (Operators.CompareString(Left, "02", false) == 0)
            {
              int num3 = (int) MessageBox.Show("Authentication Failure");
            }
            else if (Operators.CompareString(Left, "01", false) == 0)
            {
              int num4 = (int) MessageBox.Show("Command be executed is Fail");
            }
            else
            {
              int num5 = (int) MessageBox.Show("Confused Code");
            }
            flag = false;
          }
          else
            flag = true;
        }
        else
        {
          int num6 = (int) MessageBox.Show("Confused Code");
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
      return flag;
    }

    private string ChkData(bool ChkCheck, string tData) => !ChkCheck ? "" : tData;

    private void BtnWriteData_Click(object sender, EventArgs e)
    {
      if (this.CurrentCardType == 3)
      {
        this.writeDatabyPage();
      }
      else
      {
        Module1.RW310.AutoScan00();
        this.writeDatabyBlock();
        Thread.Sleep(200);
        Module1.RW310.AutoScan01();
      }
    }

    private void writeDatabyPage()
    {
      string Page = Module1.Fstr(Strings.Trim(this.CmbSector.Text), 2);
      string Data = Module1.Fstr(this.txtBlock0.Text.Trim(), 8);
      Module1.RW310.ErrorMessage = "";
      Module1.RW310.Device_Address = !this.ChkWithAddress.Checked ? "00" : Module1.Fstr(Strings.Trim(this.CmbAddress.Text), 2);
      if (Module1.RW310.writePage(Page, Data))
        Module1.AddLB("Write Data " + Page + " Succeed!");
      else
        Module1.AddLB("Write Data Failed!");
    }

    private void writeDatabyBlock()
    {
      try
      {
        string str1 = Strings.Trim(this.txtKey.Text);
        Strings.Trim(this.txtBlock0.Text);
        string text1 = this.CmbBlock.Text;
        string text2 = this.CmbSector.Text;
        if (Operators.CompareString(str1, "", false) == 0 | str1.Length < 12)
        {
          int num1 = (int) Interaction.MsgBox((object) "The Key's length should be 12!");
        }
        else if (Operators.CompareString(text2, "", false) == 0)
        {
          int num2 = (int) Interaction.MsgBox((object) "Not choose sector!");
        }
        else
        {
          Module1.RW310.Device_Address = !this.ChkWithAddress.Checked ? "00" : Module1.Fstr(Strings.Trim(this.CmbAddress.Text), 2);
          string KeyType = this.CmbKeyMode.SelectedIndex != 0 ? "0B" : "0A";
          string str2 = Strings.Trim(this.txtBlock0.Text);
          if (Operators.CompareString(str2, "", false) != 0)
          {
            string Block = "0";
            if (Module1.RW310.write(str2, text2, Block, KeyType, str1, 100L))
              Module1.AddLB("Sector:" + text2 + "Block:" + Block + "Write Data Succeed");
            else
              Module1.AddLB("Write Data Failed" + Module1.RW310.ErrorMessage);
          }
          Thread.Sleep(200);
          string str3 = Strings.Trim(this.txtBlock1.Text);
          if (Operators.CompareString(str3, "", false) != 0)
          {
            string Block = "1";
            if (Module1.RW310.write(str3, text2, Block, KeyType, str1, 100L))
              Module1.AddLB("Sector:" + text2 + "Block:" + Block + "Write Data Succeed");
            else
              Module1.AddLB("Write Data Failed" + Module1.RW310.ErrorMessage);
          }
          Thread.Sleep(200);
          string str4 = Strings.Trim(this.txtBlock2.Text);
          if (Operators.CompareString(str4, "", false) == 0)
            return;
          string Block1 = "2";
          if (Module1.RW310.write(str4, text2, Block1, KeyType, str1, 100L))
            Module1.AddLB("Sector:" + text2 + "Block:" + Block1 + "Write Data Succeed");
          else
            Module1.AddLB("Write Data Failed" + Module1.RW310.ErrorMessage);
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void BtnChangeKey_Click(object sender, EventArgs e)
    {
      try
      {
        if (Strings.Trim(this.txtKey.Text).Length < 12)
        {
          int num1 = (int) MessageBox.Show("The length of old key should be 12 !");
        }
        else
        {
          if (Strings.Trim(this.txtNewKey.Text).Length >= 12)
            return;
          int num2 = (int) MessageBox.Show("The length of old key should be 12 !");
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void BtnGetFirmVersion_Click(object sender, EventArgs e)
    {
      try
      {
        Module1.RW310.Device_Address = !this.ChkWithAddress.Checked ? "00" : Module1.Fstr(Strings.Trim(this.CmbAddress.Text), 2);
        Module1.AddLB("The Firmware Version:" + Module1.TransSerialNubmer(Module1.RW310.FirmareVersion()));
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void btnopencom_Click(object sender, EventArgs e)
    {
      try
      {
        if (Operators.CompareString(this.BtnOpenCom.Text, "Open Comport", false) == 0)
        {
          this.BtnOpenCom.Text = "Close Comport";
          long tRate = this.cmbBaudRate.SelectedIndex >= 0 ? Conversions.ToLong(Conversion.Int(RuntimeHelpers.GetObjectValue(this.cmbBaudRate.SelectedItem))) : 19200L;
          string text = this.cmbPort.Text;
          Module1.RW310.Device_Address = !this.ChkWithAddress.Checked ? "00" : Strings.Trim(this.CmbAddress.Text);
          PUA310M2 rw310 = Module1.RW310;
          string iPort = text;
          long bRate = tRate;
          string str = "";
          ref string local = ref str;
          if (rw310.OpenComport(iPort, bRate, ref local))
          {
            Module1.AddLB("COM " + text.ToString() + " ->OK");
          }
          else
          {
            Module1.AddLB("COM " + text.ToString() + "->Not OK");
            Module1.AddLB(Module1.RW310.ErrorMessage);
          }
          if (this.ChkWithAddress.Checked)
            this.CmbAddress.Text = Module1.RW310.Scan_Address();
          if (Operators.CompareString(Module1.RW310.GetScanMode(), "01", false) == 0)
            this.CheckBox1.Checked = true;
          if (Module1.RW310.BaudRate(tRate, 500L))
          {
            Module1.AddLB("Device Setting " + tRate.ToString() + "bps->OK");
            this.BtnOpenDevice.Enabled = true;
            this.BtnGetFirmVersion.Enabled = true;
            this.ComAntenna.Enabled = true;
            this.ComAntenna.SelectedIndex = 1;
            this.Button1.Enabled = true;
            this.ComAntenna.SelectedIndex = 0;
          }
          else
          {
            Module1.AddLB("Device Setting " + tRate.ToString() + "bps->Not OK");
            this.CheckBox1.Enabled = false;
            this.CheckBox2.Enabled = false;
            Module1.AddLB(Module1.RW310.ErrorMessage);
            this.BtnOpenDevice.Enabled = false;
            this.BtnOpenCom.Enabled = true;
          }
        }
        else
        {
          Module1.RW310.CloseComport();
          Module1.AddLB("Close COMport");
          this.BtnOpenCom.Text = "Open Comport";
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void ChkWithAddress_CheckedChanged(object sender, EventArgs e)
    {
    }

    private void CmbAddress_KeyPress(object sender, KeyPressEventArgs e)
    {
      try
      {
        switch (Strings.Asc(e.KeyChar))
        {
          case 8:
            break;
          case 10:
            break;
          case 13:
            break;
          default:
            if (this.CmbAddress.Text.Length < 2)
              break;
            e.KeyChar = char.MinValue;
            break;
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void Button1_Click(object sender, EventArgs e)
    {
      try
      {
        if (Module1.RW310.ChangeRAD(Module1.Fstr(Strings.Trim(this.CmbAddress.Text), 2), Module1.Fstr(Strings.Trim(this.cmbNewRAD.Text), 2)))
        {
          Module1.AddLB("Device Change RAD Succeed!");
          this.CmbAddress.Text = this.cmbNewRAD.Text;
        }
        else
          Module1.AddLB("Device Change RAD Failed!");
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void LB_DrawItem(object sender, DrawItemEventArgs e)
    {
      try
      {
        this.LB.DrawMode = DrawMode.OwnerDrawFixed;
        e.DrawBackground();
        Brush brush;
        switch (e.Index)
        {
          case 0:
            brush = Brushes.Red;
            break;
          case 1:
            brush = Brushes.Orange;
            break;
          case 2:
            brush = Brushes.Purple;
            break;
          default:
            brush = Brushes.Blue;
            break;
        }
        e.Graphics.DrawString(Conversions.ToString(this.LB.Items[e.Index]), e.Font, brush, new RectangleF((float) e.Bounds.X, (float) e.Bounds.Y, (float) e.Bounds.Width, (float) e.Bounds.Height));
        e.DrawFocusRectangle();
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void LB_Invalidated(object sender, InvalidateEventArgs e)
    {
    }

    private void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
      if (!this.CheckBox1.Enabled)
        return;
      if (this.CheckBox1.Checked)
      {
        if (Conversions.ToBoolean(Module1.RW310.AutoScan01()))
        {
          Module1.AddLB("Auto Scan card Open");
          this.BtnSerialNumber.Enabled = true;
          this.CheckBox2.Checked = false;
          this.CheckBox2.Enabled = false;
        }
        else
        {
          this.CheckBox1.Checked = false;
          Module1.AddLB("Auto Scan card Open Fail");
        }
      }
      else if (Conversions.ToBoolean(Module1.RW310.AutoScan00()))
      {
        Module1.AddLB("Auto Scan card Close");
        this.BtnSerialNumber.Enabled = false;
        this.Button3.Enabled = true;
        this.CheckBox2.Enabled = true;
      }
      else
      {
        this.CheckBox1.Checked = true;
        Module1.AddLB("Auto Scan card Close Fail");
      }
    }

    private void Button2_Click(object sender, EventArgs e)
    {
      try
      {
        Module1.RW310.Device_Address = !this.ChkWithAddress.Checked ? "00" : Module1.Fstr(Strings.Trim(this.CmbAddress.Text), 2);
        Module1.RW310.ErrorMessage = "";
        string str = Module1.RW310.SerialNumber();
        if (Operators.CompareString(str, "", false) == 0)
          return;
        int Start = Strings.InStrRev(str, "\u0002");
        int num = Strings.InStrRev(str, "\u0003");
        if (Start <= 0)
          return;
        this.CheckSerialNumberMsg(Strings.Mid(str, Start, checked (num - Start + 1)));
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void Button2_Click_1(object sender, EventArgs e)
    {
      try
      {
        string KeyType = this.CmbKeyMode.SelectedIndex != 0 ? "0B" : "0A";
        string str = Module1.RW310.Read(this.CmbSector.Text, "0008", KeyType, this.txtKey.Text);
        if (str.Length > 31)
        {
          if (!this.CheckReadDataResponse(str))
            return;
          this.f = new frmKey();
          this.f.tAdr = Strings.Trim(this.CmbAddress.Text);
          this.f.lbltxtKey.Text = this.txtKey.Text;
          this.f.lbltxtSector.Text = this.CmbSector.Text;
          this.f.lbltxtKeyMode.Text = KeyType;
          this.f.CtrCode = Strings.Mid(str, checked (Strings.InStr(str, "\u0002") + 23), 6);
          this.f.Show();
        }
        else
        {
          int num = (int) MessageBox.Show("Command be executed is Fail");
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void ComAntenna_SelectedIndexChanged(object sender, EventArgs e)
    {
      try
      {
        int num = 0;
        bool GetSerial = false;
        if (this.ComAntenna.SelectedIndex == 0)
        {
          if (Module1.RW310.Antenna(1, ref GetSerial, 500L))
          {
            Module1.AddLB("Antenna Open Succeed");
            if (this.CheckBox1.Checked)
              this.BtnSerialNumber.Enabled = true;
            this.CheckBox1.Enabled = true;
            this.CheckBox2.Enabled = true;
            this.Timer1.Enabled = true;
            if (!GetSerial)
              return;
            this.CheckSerialNumberMsg(Conversions.ToString(Module1.RW310.GetSerialNumber));
          }
          else
          {
            Module1.AddLB("Antenna Open Failed");
            this.CheckBox1.Enabled = false;
            this.CheckBox2.Enabled = false;
            this.ComAntenna.SelectedIndex = 1;
          }
        }
        else
        {
          bool flag;
          do
          {
            flag = Module1.RW310.Antenna(0, ref GetSerial, 500L);
            checked { ++num; }
          }
          while (!(flag | num > 2));
          if (flag)
          {
            Module1.AddLB("Antenna Close Succeed");
            this.BtnReadData.Enabled = false;
            this.BtnWriteData.Enabled = false;
            this.BtnChangeKey.Enabled = false;
            this.BtnSerialNumber.Enabled = false;
            this.CheckBox1.Enabled = false;
            this.CheckBox2.Enabled = false;
            this.CheckBox2.Checked = false;
            this.AddSector("");
          }
          else
            Module1.AddLB("Antenna Close Failed");
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void CheckBox2_CheckedChanged(object sender, EventArgs e)
    {
      bool GetSerial = false;
      Module1.RW310.Antenna(0, ref GetSerial, 500L);
      if (this.CheckBox2.Checked)
      {
        if (Conversions.ToBoolean(Module1.RW310.AutoBlock01()))
        {
          Module1.AddLB("Auto Read Block Open");
          this.CheckBox1.Checked = false;
          this.CheckBox1.Enabled = false;
          this.Button3.Enabled = false;
          this.Button2.Enabled = false;
          this.BtnSerialNumber.Enabled = false;
        }
        else
        {
          this.CheckBox2.Checked = false;
          Module1.AddLB("Auto Read Block Open Fail");
        }
      }
      else if (Conversions.ToBoolean(Module1.RW310.AutoBlock00()))
      {
        Module1.AddLB("Auto Read Block Close");
        this.Button3.Enabled = true;
        this.CheckBox1.Enabled = true;
        this.BtnSerialNumber.Enabled = true;
      }
      else
      {
        this.CheckBox2.Checked = true;
        Module1.AddLB("Auto Read Block Open Fail");
      }
      Module1.RW310.Antenna(1, ref GetSerial, 500L);
    }

    private void LB_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    private void Button3_Click(object sender, EventArgs e)
    {
      int num1 = 0;
      string text = this.txtKey.Text;
      string Type = this.CmbKeyMode.SelectedIndex != 0 ? "0B" : "0A";
      if (this.CheckedListBox1.Items.Count > 3)
      {
        if (this.CheckedListBox1.GetItemChecked(0))
          num1 = 1;
        else if (this.CheckedListBox1.GetItemChecked(1))
          num1 = 2;
        else if (this.CheckedListBox1.GetItemChecked(2))
          num1 = 3;
        else if (this.CheckedListBox1.GetItemChecked(3))
          num1 = 4;
      }
      else if (this.CheckedListBox1.GetItemChecked(0))
        num1 = 2;
      else if (this.CheckedListBox1.GetItemChecked(1))
        num1 = 3;
      else if (this.CheckedListBox1.GetItemChecked(2))
        num1 = 4;
      if (Operators.CompareString(text, "", false) == 0)
      {
        int num2 = (int) MessageBox.Show("The Key's length should be 12!");
      }
      else
      {
        Module1.RW310.WriteKey(Type, text);
        if (num1 != 0)
        {
          Module1.RW310.WriteSB(this.CmbSector.Text, "0" + checked (num1 - 1).ToString());
        }
        else
        {
          int num3 = (int) MessageBox.Show("Please Choose One Block");
        }
      }
    }

    private void txtKey_TextChanged(object sender, EventArgs e)
    {
    }

    private void CheckBox3_CheckedChanged(object sender, EventArgs e)
    {
    }

    public delegate void SetTextcallback(string inputSteing);
  }
}
