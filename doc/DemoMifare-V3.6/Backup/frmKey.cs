// Decompiled with JetBrains decompiler
// Type: DemoMifare.frmKey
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
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace DemoMifare
{
  [DesignerGenerated]
  public class frmKey : Form
  {
    private IContainer components;
    [AccessedThroughProperty("Label5")]
    private Label _Label5;
    [AccessedThroughProperty("lblKey")]
    private Label _lblKey;
    [AccessedThroughProperty("txtKeyA")]
    private TextBox _txtKeyA;
    [AccessedThroughProperty("GroupBox2")]
    private GroupBox _GroupBox2;
    [AccessedThroughProperty("lblNewKey")]
    private Label _lblNewKey;
    [AccessedThroughProperty("txtKeyB")]
    private TextBox _txtKeyB;
    [AccessedThroughProperty("BtnOK")]
    private Button _BtnOK;
    [AccessedThroughProperty("BtnClose")]
    private Button _BtnClose;
    [AccessedThroughProperty("Label10")]
    private Label _Label10;
    [AccessedThroughProperty("GroupBox4")]
    private GroupBox _GroupBox4;
    [AccessedThroughProperty("Label11")]
    private Label _Label11;
    [AccessedThroughProperty("BtnAdvanced")]
    private Button _BtnAdvanced;
    [AccessedThroughProperty("lbltxtSector")]
    private Label _lbltxtSector;
    [AccessedThroughProperty("lbltxtKeyMode")]
    private Label _lbltxtKeyMode;
    [AccessedThroughProperty("lbltxtKey")]
    private Label _lbltxtKey;
    [AccessedThroughProperty("GroupBox1")]
    private GroupBox _GroupBox1;
    [AccessedThroughProperty("Button1")]
    private Button _Button1;
    [AccessedThroughProperty("Label14")]
    private Label _Label14;
    [AccessedThroughProperty("CmbBlock0")]
    private ComboBox _CmbBlock0;
    [AccessedThroughProperty("DGData")]
    private DataGridView _DGData;
    [AccessedThroughProperty("Label13")]
    private Label _Label13;
    [AccessedThroughProperty("CmbBlock2")]
    private ComboBox _CmbBlock2;
    [AccessedThroughProperty("Label12")]
    private Label _Label12;
    [AccessedThroughProperty("CmbBlock1")]
    private ComboBox _CmbBlock1;
    [AccessedThroughProperty("Number")]
    private DataGridViewTextBoxColumn _Number;
    [AccessedThroughProperty("Read")]
    private DataGridViewTextBoxColumn _Read;
    [AccessedThroughProperty("Write")]
    private DataGridViewTextBoxColumn _Write;
    [AccessedThroughProperty("Increment")]
    private DataGridViewTextBoxColumn _Increment;
    [AccessedThroughProperty("Decr")]
    private DataGridViewTextBoxColumn _Decr;
    [AccessedThroughProperty("GroupBox3")]
    private GroupBox _GroupBox3;
    [AccessedThroughProperty("DGSectorTrailer")]
    private DataGridView _DGSectorTrailer;
    [AccessedThroughProperty("Label18")]
    private Label _Label18;
    [AccessedThroughProperty("CmbST")]
    private ComboBox _CmbST;
    [AccessedThroughProperty("STNo")]
    private DataGridViewTextBoxColumn _STNo;
    [AccessedThroughProperty("KeyAR")]
    private DataGridViewTextBoxColumn _KeyAR;
    [AccessedThroughProperty("KeyW")]
    private DataGridViewTextBoxColumn _KeyW;
    [AccessedThroughProperty("ReadAC")]
    private DataGridViewTextBoxColumn _ReadAC;
    [AccessedThroughProperty("ACWrite")]
    private DataGridViewTextBoxColumn _ACWrite;
    [AccessedThroughProperty("KeyBR")]
    private DataGridViewTextBoxColumn _KeyBR;
    [AccessedThroughProperty("KeyBW")]
    private DataGridViewTextBoxColumn _KeyBW;
    [AccessedThroughProperty("GroupBox5")]
    private GroupBox _GroupBox5;
    public string tAdr;
    public string CtrCode;
    private string[] C1;
    private string[] C2;
    private string[] C3;
    private string[] D1;
    private string[] D2;
    private string[] D3;

    public frmKey()
    {
      this.Load += new EventHandler(this.frmKey_Load);
      this.C1 = new string[4];
      this.C2 = new string[4];
      this.C3 = new string[4];
      this.D1 = new string[4];
      this.D2 = new string[4];
      this.D3 = new string[4];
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
      DataGridViewCellStyle gridViewCellStyle1 = new DataGridViewCellStyle();
      DataGridViewCellStyle gridViewCellStyle2 = new DataGridViewCellStyle();
      this.Label5 = new Label();
      this.lblKey = new Label();
      this.txtKeyA = new TextBox();
      this.GroupBox2 = new GroupBox();
      this.lbltxtKeyMode = new Label();
      this.lbltxtKey = new Label();
      this.lbltxtSector = new Label();
      this.Label11 = new Label();
      this.Label10 = new Label();
      this.lblNewKey = new Label();
      this.txtKeyB = new TextBox();
      this.BtnOK = new Button();
      this.BtnClose = new Button();
      this.GroupBox4 = new GroupBox();
      this.BtnAdvanced = new Button();
      this.GroupBox1 = new GroupBox();
      this.GroupBox5 = new GroupBox();
      this.CmbBlock0 = new ComboBox();
      this.Label13 = new Label();
      this.Label14 = new Label();
      this.CmbBlock2 = new ComboBox();
      this.CmbBlock1 = new ComboBox();
      this.Label12 = new Label();
      this.DGData = new DataGridView();
      this.Number = new DataGridViewTextBoxColumn();
      this.Read = new DataGridViewTextBoxColumn();
      this.Write = new DataGridViewTextBoxColumn();
      this.Increment = new DataGridViewTextBoxColumn();
      this.Decr = new DataGridViewTextBoxColumn();
      this.Button1 = new Button();
      this.GroupBox3 = new GroupBox();
      this.DGSectorTrailer = new DataGridView();
      this.STNo = new DataGridViewTextBoxColumn();
      this.KeyAR = new DataGridViewTextBoxColumn();
      this.KeyW = new DataGridViewTextBoxColumn();
      this.ReadAC = new DataGridViewTextBoxColumn();
      this.ACWrite = new DataGridViewTextBoxColumn();
      this.KeyBR = new DataGridViewTextBoxColumn();
      this.KeyBW = new DataGridViewTextBoxColumn();
      this.Label18 = new Label();
      this.CmbST = new ComboBox();
      this.GroupBox2.SuspendLayout();
      this.GroupBox4.SuspendLayout();
      this.GroupBox1.SuspendLayout();
      this.GroupBox5.SuspendLayout();
      ((ISupportInitialize) this.DGData).BeginInit();
      this.GroupBox3.SuspendLayout();
      ((ISupportInitialize) this.DGSectorTrailer).BeginInit();
      this.SuspendLayout();
      this.Label5.AutoSize = true;
      this.Label5.BackColor = Color.Orange;
      Label label5_1 = this.Label5;
      Point point1 = new Point(20, 24);
      Point point2 = point1;
      label5_1.Location = point2;
      this.Label5.Name = "Label5";
      Label label5_2 = this.Label5;
      Size size1 = new Size(34, 12);
      Size size2 = size1;
      label5_2.Size = size2;
      this.Label5.TabIndex = 15;
      this.Label5.Text = "Sector";
      this.lblKey.AutoSize = true;
      this.lblKey.BackColor = Color.Orange;
      Label lblKey1 = this.lblKey;
      point1 = new Point(46, 24);
      Point point3 = point1;
      lblKey1.Location = point3;
      this.lblKey.Name = "lblKey";
      Label lblKey2 = this.lblKey;
      size1 = new Size(35, 12);
      Size size3 = size1;
      lblKey2.Size = size3;
      this.lblKey.TabIndex = 12;
      this.lblKey.Text = "Key A";
      TextBox txtKeyA1 = this.txtKeyA;
      point1 = new Point(87, 19);
      Point point4 = point1;
      txtKeyA1.Location = point4;
      this.txtKeyA.MaxLength = 12;
      this.txtKeyA.Name = "txtKeyA";
      TextBox txtKeyA2 = this.txtKeyA;
      size1 = new Size(223, 22);
      Size size4 = size1;
      txtKeyA2.Size = size4;
      this.txtKeyA.TabIndex = 10;
      this.GroupBox2.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.GroupBox2.Controls.Add((Control) this.lbltxtKeyMode);
      this.GroupBox2.Controls.Add((Control) this.lbltxtKey);
      this.GroupBox2.Controls.Add((Control) this.lbltxtSector);
      this.GroupBox2.Controls.Add((Control) this.Label11);
      this.GroupBox2.Controls.Add((Control) this.Label10);
      this.GroupBox2.Controls.Add((Control) this.Label5);
      GroupBox groupBox2_1 = this.GroupBox2;
      point1 = new Point(12, 7);
      Point point5 = point1;
      groupBox2_1.Location = point5;
      this.GroupBox2.Name = "GroupBox2";
      GroupBox groupBox2_2 = this.GroupBox2;
      size1 = new Size(333, 82);
      Size size5 = size1;
      groupBox2_2.Size = size5;
      this.GroupBox2.TabIndex = 11;
      this.GroupBox2.TabStop = false;
      this.GroupBox2.Text = "Authentication Infomation";
      this.lbltxtKeyMode.AutoSize = true;
      this.lbltxtKeyMode.BackColor = SystemColors.ControlLightLight;
      this.lbltxtKeyMode.ForeColor = SystemColors.HotTrack;
      Label lbltxtKeyMode1 = this.lbltxtKeyMode;
      point1 = new Point(222, 24);
      Point point6 = point1;
      lbltxtKeyMode1.Location = point6;
      this.lbltxtKeyMode.Name = "lbltxtKeyMode";
      Label lbltxtKeyMode2 = this.lbltxtKeyMode;
      size1 = new Size(0, 12);
      Size size6 = size1;
      lbltxtKeyMode2.Size = size6;
      this.lbltxtKeyMode.TabIndex = 21;
      this.lbltxtKey.AutoSize = true;
      this.lbltxtKey.BackColor = SystemColors.ControlLightLight;
      this.lbltxtKey.ForeColor = SystemColors.HotTrack;
      Label lbltxtKey1 = this.lbltxtKey;
      point1 = new Point(71, 55);
      Point point7 = point1;
      lbltxtKey1.Location = point7;
      this.lbltxtKey.Name = "lbltxtKey";
      Label lbltxtKey2 = this.lbltxtKey;
      size1 = new Size(0, 12);
      Size size7 = size1;
      lbltxtKey2.Size = size7;
      this.lbltxtKey.TabIndex = 20;
      this.lbltxtSector.AutoSize = true;
      this.lbltxtSector.BackColor = SystemColors.ControlLightLight;
      this.lbltxtSector.ForeColor = SystemColors.HotTrack;
      Label lbltxtSector1 = this.lbltxtSector;
      point1 = new Point(71, 24);
      Point point8 = point1;
      lbltxtSector1.Location = point8;
      this.lbltxtSector.Name = "lbltxtSector";
      Label lbltxtSector2 = this.lbltxtSector;
      size1 = new Size(0, 12);
      Size size8 = size1;
      lbltxtSector2.Size = size8;
      this.lbltxtSector.TabIndex = 18;
      this.Label11.AutoSize = true;
      this.Label11.BackColor = Color.Orange;
      Label label11_1 = this.Label11;
      point1 = new Point(20, 55);
      Point point9 = point1;
      label11_1.Location = point9;
      this.Label11.Name = "Label11";
      Label label11_2 = this.Label11;
      size1 = new Size(24, 12);
      Size size9 = size1;
      label11_2.Size = size9;
      this.Label11.TabIndex = 19;
      this.Label11.Text = "Key";
      this.Label10.AutoSize = true;
      this.Label10.BackColor = Color.Orange;
      Label label10_1 = this.Label10;
      point1 = new Point(146, 24);
      Point point10 = point1;
      label10_1.Location = point10;
      this.Label10.Name = "Label10";
      Label label10_2 = this.Label10;
      size1 = new Size(61, 12);
      Size size10 = size1;
      label10_2.Size = size10;
      this.Label10.TabIndex = 16;
      this.Label10.Text = "Auth. Mode";
      this.lblNewKey.AutoSize = true;
      this.lblNewKey.BackColor = Color.Orange;
      Label lblNewKey1 = this.lblNewKey;
      point1 = new Point(46, 53);
      Point point11 = point1;
      lblNewKey1.Location = point11;
      this.lblNewKey.Name = "lblNewKey";
      Label lblNewKey2 = this.lblNewKey;
      size1 = new Size(35, 12);
      Size size11 = size1;
      lblNewKey2.Size = size11;
      this.lblNewKey.TabIndex = 13;
      this.lblNewKey.Text = "Key B";
      TextBox txtKeyB1 = this.txtKeyB;
      point1 = new Point(87, 46);
      Point point12 = point1;
      txtKeyB1.Location = point12;
      this.txtKeyB.MaxLength = 12;
      this.txtKeyB.Name = "txtKeyB";
      TextBox txtKeyB2 = this.txtKeyB;
      size1 = new Size(223, 22);
      Size size12 = size1;
      txtKeyB2.Size = size12;
      this.txtKeyB.TabIndex = 11;
      Button btnOk1 = this.BtnOK;
      point1 = new Point(461, 638);
      Point point13 = point1;
      btnOk1.Location = point13;
      this.BtnOK.Name = "BtnOK";
      Button btnOk2 = this.BtnOK;
      size1 = new Size(121, 26);
      Size size13 = size1;
      btnOk2.Size = size13;
      this.BtnOK.TabIndex = 14;
      this.BtnOK.Text = "Confirm && Setting";
      this.BtnOK.UseVisualStyleBackColor = true;
      Button btnClose1 = this.BtnClose;
      point1 = new Point(591, 638);
      Point point14 = point1;
      btnClose1.Location = point14;
      this.BtnClose.Name = "BtnClose";
      Button btnClose2 = this.BtnClose;
      size1 = new Size(75, 26);
      Size size14 = size1;
      btnClose2.Size = size14;
      this.BtnClose.TabIndex = 15;
      this.BtnClose.Text = "Cancel";
      this.BtnClose.UseVisualStyleBackColor = true;
      this.GroupBox4.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.GroupBox4.Controls.Add((Control) this.txtKeyA);
      this.GroupBox4.Controls.Add((Control) this.txtKeyB);
      this.GroupBox4.Controls.Add((Control) this.lblKey);
      this.GroupBox4.Controls.Add((Control) this.lblNewKey);
      GroupBox groupBox4_1 = this.GroupBox4;
      point1 = new Point(353, 7);
      Point point15 = point1;
      groupBox4_1.Location = point15;
      this.GroupBox4.Name = "GroupBox4";
      GroupBox groupBox4_2 = this.GroupBox4;
      size1 = new Size(333, 82);
      Size size15 = size1;
      groupBox4_2.Size = size15;
      this.GroupBox4.TabIndex = 16;
      this.GroupBox4.TabStop = false;
      this.GroupBox4.Text = "Change to ....";
      Button btnAdvanced1 = this.BtnAdvanced;
      point1 = new Point(363, 638);
      Point point16 = point1;
      btnAdvanced1.Location = point16;
      this.BtnAdvanced.Name = "BtnAdvanced";
      Button btnAdvanced2 = this.BtnAdvanced;
      size1 = new Size(92, 26);
      Size size16 = size1;
      btnAdvanced2.Size = size16;
      this.BtnAdvanced.TabIndex = 17;
      this.BtnAdvanced.Text = "Simple";
      this.BtnAdvanced.UseVisualStyleBackColor = true;
      this.GroupBox1.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.GroupBox1.Controls.Add((Control) this.GroupBox5);
      this.GroupBox1.Controls.Add((Control) this.DGData);
      this.GroupBox1.Controls.Add((Control) this.Button1);
      GroupBox groupBox1_1 = this.GroupBox1;
      point1 = new Point(12, 95);
      Point point17 = point1;
      groupBox1_1.Location = point17;
      this.GroupBox1.Name = "GroupBox1";
      GroupBox groupBox1_2 = this.GroupBox1;
      size1 = new Size(674, 251);
      Size size17 = size1;
      groupBox1_2.Size = size17;
      this.GroupBox1.TabIndex = 18;
      this.GroupBox1.TabStop = false;
      this.GroupBox1.Text = "Access Conditinos for Data Areas";
      this.GroupBox5.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.GroupBox5.Controls.Add((Control) this.CmbBlock0);
      this.GroupBox5.Controls.Add((Control) this.Label13);
      this.GroupBox5.Controls.Add((Control) this.Label14);
      this.GroupBox5.Controls.Add((Control) this.CmbBlock2);
      this.GroupBox5.Controls.Add((Control) this.CmbBlock1);
      this.GroupBox5.Controls.Add((Control) this.Label12);
      this.GroupBox5.ForeColor = Color.Black;
      GroupBox groupBox5_1 = this.GroupBox5;
      point1 = new Point(6, 36);
      Point point18 = point1;
      groupBox5_1.Location = point18;
      this.GroupBox5.Name = "GroupBox5";
      GroupBox groupBox5_2 = this.GroupBox5;
      size1 = new Size(147, 191);
      Size size18 = size1;
      groupBox5_2.Size = size18;
      this.GroupBox5.TabIndex = 26;
      this.GroupBox5.TabStop = false;
      this.GroupBox5.Text = "Select No.";
      this.CmbBlock0.DropDownStyle = ComboBoxStyle.DropDownList;
      this.CmbBlock0.FormattingEnabled = true;
      ComboBox cmbBlock0_1 = this.CmbBlock0;
      point1 = new Point(67, 21);
      Point point19 = point1;
      cmbBlock0_1.Location = point19;
      this.CmbBlock0.Name = "CmbBlock0";
      ComboBox cmbBlock0_2 = this.CmbBlock0;
      size1 = new Size(66, 20);
      Size size19 = size1;
      cmbBlock0_2.Size = size19;
      this.CmbBlock0.TabIndex = 18;
      this.Label13.AutoSize = true;
      this.Label13.BackColor = Color.Orange;
      Label label13_1 = this.Label13;
      point1 = new Point(14, 96);
      Point point20 = point1;
      label13_1.Location = point20;
      this.Label13.Name = "Label13";
      Label label13_2 = this.Label13;
      size1 = new Size(42, 12);
      Size size20 = size1;
      label13_2.Size = size20;
      this.Label13.TabIndex = 25;
      this.Label13.Text = "Block 2";
      this.Label14.AutoSize = true;
      this.Label14.BackColor = Color.Orange;
      Label label14_1 = this.Label14;
      point1 = new Point(14, 24);
      Point point21 = point1;
      label14_1.Location = point21;
      this.Label14.Name = "Label14";
      Label label14_2 = this.Label14;
      size1 = new Size(42, 12);
      Size size21 = size1;
      label14_2.Size = size21;
      this.Label14.TabIndex = 19;
      this.Label14.Text = "Block 0";
      this.CmbBlock2.DropDownStyle = ComboBoxStyle.DropDownList;
      this.CmbBlock2.FormattingEnabled = true;
      ComboBox cmbBlock2_1 = this.CmbBlock2;
      point1 = new Point(67, 88);
      Point point22 = point1;
      cmbBlock2_1.Location = point22;
      this.CmbBlock2.Name = "CmbBlock2";
      ComboBox cmbBlock2_2 = this.CmbBlock2;
      size1 = new Size(66, 20);
      Size size22 = size1;
      cmbBlock2_2.Size = size22;
      this.CmbBlock2.TabIndex = 24;
      this.CmbBlock1.DropDownStyle = ComboBoxStyle.DropDownList;
      this.CmbBlock1.FormattingEnabled = true;
      ComboBox cmbBlock1_1 = this.CmbBlock1;
      point1 = new Point(67, 55);
      Point point23 = point1;
      cmbBlock1_1.Location = point23;
      this.CmbBlock1.Name = "CmbBlock1";
      ComboBox cmbBlock1_2 = this.CmbBlock1;
      size1 = new Size(66, 20);
      Size size23 = size1;
      cmbBlock1_2.Size = size23;
      this.CmbBlock1.TabIndex = 22;
      this.Label12.AutoSize = true;
      this.Label12.BackColor = Color.Orange;
      Label label12_1 = this.Label12;
      point1 = new Point(14, 58);
      Point point24 = point1;
      label12_1.Location = point24;
      this.Label12.Name = "Label12";
      Label label12_2 = this.Label12;
      size1 = new Size(42, 12);
      Size size24 = size1;
      label12_2.Size = size24;
      this.Label12.TabIndex = 23;
      this.Label12.Text = "Block 1";
      this.DGData.AllowUserToAddRows = false;
      this.DGData.AllowUserToDeleteRows = false;
      this.DGData.AllowUserToResizeColumns = false;
      this.DGData.AllowUserToResizeRows = false;
      this.DGData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.DGData.Columns.AddRange((DataGridViewColumn) this.Number, (DataGridViewColumn) this.Read, (DataGridViewColumn) this.Write, (DataGridViewColumn) this.Increment, (DataGridViewColumn) this.Decr);
      DataGridView dgData1 = this.DGData;
      point1 = new Point(159, 21);
      Point point25 = point1;
      dgData1.Location = point25;
      this.DGData.Name = "DGData";
      gridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
      gridViewCellStyle1.BackColor = SystemColors.Control;
      gridViewCellStyle1.Font = new Font("Times New Roman", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      gridViewCellStyle1.ForeColor = SystemColors.WindowText;
      gridViewCellStyle1.SelectionBackColor = SystemColors.HighlightText;
      gridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
      gridViewCellStyle1.WrapMode = DataGridViewTriState.True;
      this.DGData.RowHeadersDefaultCellStyle = gridViewCellStyle1;
      this.DGData.RowTemplate.Height = 24;
      DataGridView dgData2 = this.DGData;
      size1 = new Size(495, 220);
      Size size25 = size1;
      dgData2.Size = size25;
      this.DGData.TabIndex = 21;
      this.Number.HeaderText = "No.";
      this.Number.Name = "Number";
      this.Number.ReadOnly = true;
      this.Number.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.Number.Width = 50;
      this.Read.HeaderText = "Read";
      this.Read.Name = "Read";
      this.Read.ReadOnly = true;
      this.Read.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.Read.Width = 50;
      this.Write.HeaderText = "Write";
      this.Write.Name = "Write";
      this.Write.ReadOnly = true;
      this.Write.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.Write.Width = 50;
      this.Increment.HeaderText = "Increment";
      this.Increment.Name = "Increment";
      this.Increment.ReadOnly = true;
      this.Increment.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.Decr.HeaderText = "Decrement, transfer, restore";
      this.Decr.Name = "Decr";
      this.Decr.ReadOnly = true;
      this.Decr.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.Decr.Width = 200;
      Button button1_1 = this.Button1;
      point1 = new Point(22, 218);
      Point point26 = point1;
      button1_1.Location = point26;
      this.Button1.Name = "Button1";
      Button button1_2 = this.Button1;
      size1 = new Size(123, 23);
      Size size26 = size1;
      button1_2.Size = size26;
      this.Button1.TabIndex = 20;
      this.Button1.Text = "Add to Setting";
      this.Button1.UseVisualStyleBackColor = true;
      this.Button1.Visible = false;
      this.GroupBox3.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      this.GroupBox3.Controls.Add((Control) this.DGSectorTrailer);
      this.GroupBox3.Controls.Add((Control) this.Label18);
      this.GroupBox3.Controls.Add((Control) this.CmbST);
      GroupBox groupBox3_1 = this.GroupBox3;
      point1 = new Point(12, 352);
      Point point27 = point1;
      groupBox3_1.Location = point27;
      this.GroupBox3.Name = "GroupBox3";
      GroupBox groupBox3_2 = this.GroupBox3;
      size1 = new Size(674, 275);
      Size size27 = size1;
      groupBox3_2.Size = size27;
      this.GroupBox3.TabIndex = 19;
      this.GroupBox3.TabStop = false;
      this.GroupBox3.Text = "Access Conditinos for Sector Trailer";
      this.DGSectorTrailer.AllowUserToAddRows = false;
      this.DGSectorTrailer.AllowUserToDeleteRows = false;
      this.DGSectorTrailer.AllowUserToResizeColumns = false;
      this.DGSectorTrailer.AllowUserToResizeRows = false;
      this.DGSectorTrailer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.DGSectorTrailer.Columns.AddRange((DataGridViewColumn) this.STNo, (DataGridViewColumn) this.KeyAR, (DataGridViewColumn) this.KeyW, (DataGridViewColumn) this.ReadAC, (DataGridViewColumn) this.ACWrite, (DataGridViewColumn) this.KeyBR, (DataGridViewColumn) this.KeyBW);
      DataGridView dgSectorTrailer1 = this.DGSectorTrailer;
      point1 = new Point(6, 47);
      Point point28 = point1;
      dgSectorTrailer1.Location = point28;
      this.DGSectorTrailer.Name = "DGSectorTrailer";
      gridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
      gridViewCellStyle2.BackColor = SystemColors.Control;
      gridViewCellStyle2.Font = new Font("Times New Roman", 6.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      gridViewCellStyle2.ForeColor = SystemColors.WindowText;
      gridViewCellStyle2.SelectionBackColor = SystemColors.HighlightText;
      gridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
      gridViewCellStyle2.WrapMode = DataGridViewTriState.True;
      this.DGSectorTrailer.RowHeadersDefaultCellStyle = gridViewCellStyle2;
      this.DGSectorTrailer.RowTemplate.Height = 24;
      DataGridView dgSectorTrailer2 = this.DGSectorTrailer;
      size1 = new Size(654, 220);
      Size size28 = size1;
      dgSectorTrailer2.Size = size28;
      this.DGSectorTrailer.TabIndex = 21;
      this.STNo.HeaderText = "No.";
      this.STNo.Name = "STNo";
      this.STNo.Width = 50;
      this.KeyAR.HeaderText = "Read(KeyA)";
      this.KeyAR.Name = "KeyAR";
      this.KeyAR.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.KeyAR.Width = 80;
      this.KeyW.HeaderText = "Write(KeyA)";
      this.KeyW.Name = "KeyW";
      this.KeyW.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.KeyW.Width = 80;
      this.ReadAC.HeaderText = "Read(Access Cond.)";
      this.ReadAC.Name = "ReadAC";
      this.ReadAC.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.ReadAC.Width = 120;
      this.ACWrite.HeaderText = "Write(Access Cond.)";
      this.ACWrite.Name = "ACWrite";
      this.ACWrite.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.ACWrite.Width = 120;
      this.KeyBR.HeaderText = "Read(KeyB)";
      this.KeyBR.Name = "KeyBR";
      this.KeyBR.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.KeyBR.Width = 80;
      this.KeyBW.HeaderText = "Write(KeyB)";
      this.KeyBW.Name = "KeyBW";
      this.KeyBW.SortMode = DataGridViewColumnSortMode.NotSortable;
      this.KeyBW.Width = 80;
      this.Label18.AutoSize = true;
      this.Label18.BackColor = Color.Orange;
      Label label18_1 = this.Label18;
      point1 = new Point(10, 24);
      Point point29 = point1;
      label18_1.Location = point29;
      this.Label18.Name = "Label18";
      Label label18_2 = this.Label18;
      size1 = new Size(52, 12);
      Size size29 = size1;
      label18_2.Size = size29;
      this.Label18.TabIndex = 19;
      this.Label18.Text = "Select No.";
      this.CmbST.DropDownStyle = ComboBoxStyle.DropDownList;
      this.CmbST.FormattingEnabled = true;
      ComboBox cmbSt1 = this.CmbST;
      point1 = new Point(73, 21);
      Point point30 = point1;
      cmbSt1.Location = point30;
      this.CmbST.Name = "CmbST";
      ComboBox cmbSt2 = this.CmbST;
      size1 = new Size(66, 20);
      Size size30 = size1;
      cmbSt2.Size = size30;
      this.CmbST.TabIndex = 18;
      this.AutoScaleDimensions = new SizeF(6f, 12f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.BackgroundImage = (Image) DemoMifare.My.Resources.Resources.background;
      size1 = new Size(701, 676);
      this.ClientSize = size1;
      this.Controls.Add((Control) this.GroupBox3);
      this.Controls.Add((Control) this.GroupBox1);
      this.Controls.Add((Control) this.BtnOK);
      this.Controls.Add((Control) this.GroupBox4);
      this.Controls.Add((Control) this.BtnClose);
      this.Controls.Add((Control) this.BtnAdvanced);
      this.Controls.Add((Control) this.GroupBox2);
      this.MaximizeBox = false;
      this.Name = nameof (frmKey);
      this.Text = "Change Access Conditions";
      this.GroupBox2.ResumeLayout(false);
      this.GroupBox2.PerformLayout();
      this.GroupBox4.ResumeLayout(false);
      this.GroupBox4.PerformLayout();
      this.GroupBox1.ResumeLayout(false);
      this.GroupBox5.ResumeLayout(false);
      this.GroupBox5.PerformLayout();
      ((ISupportInitialize) this.DGData).EndInit();
      this.GroupBox3.ResumeLayout(false);
      this.GroupBox3.PerformLayout();
      ((ISupportInitialize) this.DGSectorTrailer).EndInit();
      this.ResumeLayout(false);
    }

    internal virtual Label Label5
    {
      [DebuggerNonUserCode] get => this._Label5;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Label5 = value;
    }

    internal virtual Label lblKey
    {
      [DebuggerNonUserCode] get => this._lblKey;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._lblKey = value;
    }

    internal virtual TextBox txtKeyA
    {
      [DebuggerNonUserCode] get => this._txtKeyA;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._txtKeyA = value;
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

    internal virtual TextBox txtKeyB
    {
      [DebuggerNonUserCode] get => this._txtKeyB;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._txtKeyB = value;
      }
    }

    internal virtual Button BtnOK
    {
      [DebuggerNonUserCode] get => this._BtnOK;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnOK != null)
          this._BtnOK.Click -= new EventHandler(this.BtnOK_Click);
        this._BtnOK = value;
        if (this._BtnOK == null)
          return;
        this._BtnOK.Click += new EventHandler(this.BtnOK_Click);
      }
    }

    internal virtual Button BtnClose
    {
      [DebuggerNonUserCode] get => this._BtnClose;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnClose != null)
          this._BtnClose.Click -= new EventHandler(this.BtnClose_Click);
        this._BtnClose = value;
        if (this._BtnClose == null)
          return;
        this._BtnClose.Click += new EventHandler(this.BtnClose_Click);
      }
    }

    internal virtual Label Label10
    {
      [DebuggerNonUserCode] get => this._Label10;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._Label10 = value;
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

    internal virtual Label Label11
    {
      [DebuggerNonUserCode] get => this._Label11;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._Label11 = value;
      }
    }

    internal virtual Button BtnAdvanced
    {
      [DebuggerNonUserCode] get => this._BtnAdvanced;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._BtnAdvanced != null)
          this._BtnAdvanced.Click -= new EventHandler(this.BtnAdvanced_Click);
        this._BtnAdvanced = value;
        if (this._BtnAdvanced == null)
          return;
        this._BtnAdvanced.Click += new EventHandler(this.BtnAdvanced_Click);
      }
    }

    internal virtual Label lbltxtSector
    {
      [DebuggerNonUserCode] get => this._lbltxtSector;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._lbltxtSector = value;
      }
    }

    internal virtual Label lbltxtKeyMode
    {
      [DebuggerNonUserCode] get => this._lbltxtKeyMode;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._lbltxtKeyMode = value;
      }
    }

    internal virtual Label lbltxtKey
    {
      [DebuggerNonUserCode] get => this._lbltxtKey;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._lbltxtKey = value;
      }
    }

    internal virtual GroupBox GroupBox1
    {
      [DebuggerNonUserCode] get => this._GroupBox1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._GroupBox1 = value;
      }
    }

    internal virtual Button Button1
    {
      [DebuggerNonUserCode] get => this._Button1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._Button1 = value;
      }
    }

    internal virtual Label Label14
    {
      [DebuggerNonUserCode] get => this._Label14;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._Label14 = value;
      }
    }

    internal virtual ComboBox CmbBlock0
    {
      [DebuggerNonUserCode] get => this._CmbBlock0;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._CmbBlock0 != null)
          this._CmbBlock0.SelectedIndexChanged -= new EventHandler(this.ChangeBlock);
        this._CmbBlock0 = value;
        if (this._CmbBlock0 == null)
          return;
        this._CmbBlock0.SelectedIndexChanged += new EventHandler(this.ChangeBlock);
      }
    }

    internal virtual DataGridView DGData
    {
      [DebuggerNonUserCode] get => this._DGData;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._DGData = value;
    }

    internal virtual Label Label13
    {
      [DebuggerNonUserCode] get => this._Label13;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._Label13 = value;
      }
    }

    internal virtual ComboBox CmbBlock2
    {
      [DebuggerNonUserCode] get => this._CmbBlock2;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._CmbBlock2 != null)
          this._CmbBlock2.SelectedIndexChanged -= new EventHandler(this.ChangeBlock);
        this._CmbBlock2 = value;
        if (this._CmbBlock2 == null)
          return;
        this._CmbBlock2.SelectedIndexChanged += new EventHandler(this.ChangeBlock);
      }
    }

    internal virtual Label Label12
    {
      [DebuggerNonUserCode] get => this._Label12;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._Label12 = value;
      }
    }

    internal virtual ComboBox CmbBlock1
    {
      [DebuggerNonUserCode] get => this._CmbBlock1;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        if (this._CmbBlock1 != null)
          this._CmbBlock1.SelectedIndexChanged -= new EventHandler(this.ChangeBlock);
        this._CmbBlock1 = value;
        if (this._CmbBlock1 == null)
          return;
        this._CmbBlock1.SelectedIndexChanged += new EventHandler(this.ChangeBlock);
      }
    }

    internal virtual DataGridViewTextBoxColumn Number
    {
      [DebuggerNonUserCode] get => this._Number;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Number = value;
    }

    internal virtual DataGridViewTextBoxColumn Read
    {
      [DebuggerNonUserCode] get => this._Read;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Read = value;
    }

    internal virtual DataGridViewTextBoxColumn Write
    {
      [DebuggerNonUserCode] get => this._Write;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Write = value;
    }

    internal virtual DataGridViewTextBoxColumn Increment
    {
      [DebuggerNonUserCode] get => this._Increment;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._Increment = value;
      }
    }

    internal virtual DataGridViewTextBoxColumn Decr
    {
      [DebuggerNonUserCode] get => this._Decr;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._Decr = value;
    }

    internal virtual GroupBox GroupBox3
    {
      [DebuggerNonUserCode] get => this._GroupBox3;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._GroupBox3 = value;
      }
    }

    internal virtual DataGridView DGSectorTrailer
    {
      [DebuggerNonUserCode] get => this._DGSectorTrailer;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._DGSectorTrailer = value;
      }
    }

    internal virtual Label Label18
    {
      [DebuggerNonUserCode] get => this._Label18;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._Label18 = value;
      }
    }

    internal virtual ComboBox CmbST
    {
      [DebuggerNonUserCode] get => this._CmbST;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._CmbST = value;
    }

    internal virtual DataGridViewTextBoxColumn STNo
    {
      [DebuggerNonUserCode] get => this._STNo;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._STNo = value;
    }

    internal virtual DataGridViewTextBoxColumn KeyAR
    {
      [DebuggerNonUserCode] get => this._KeyAR;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._KeyAR = value;
    }

    internal virtual DataGridViewTextBoxColumn KeyW
    {
      [DebuggerNonUserCode] get => this._KeyW;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._KeyW = value;
    }

    internal virtual DataGridViewTextBoxColumn ReadAC
    {
      [DebuggerNonUserCode] get => this._ReadAC;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._ReadAC = value;
    }

    internal virtual DataGridViewTextBoxColumn ACWrite
    {
      [DebuggerNonUserCode] get => this._ACWrite;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._ACWrite = value;
      }
    }

    internal virtual DataGridViewTextBoxColumn KeyBR
    {
      [DebuggerNonUserCode] get => this._KeyBR;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._KeyBR = value;
    }

    internal virtual DataGridViewTextBoxColumn KeyBW
    {
      [DebuggerNonUserCode] get => this._KeyBW;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set => this._KeyBW = value;
    }

    internal virtual GroupBox GroupBox5
    {
      [DebuggerNonUserCode] get => this._GroupBox5;
      [DebuggerNonUserCode, MethodImpl(MethodImplOptions.Synchronized)] set
      {
        this._GroupBox5 = value;
      }
    }

    private void frmKey_Load(object sender, EventArgs e)
    {
      try
      {
        this.CmbBlock0.Items.AddRange(new object[8]
        {
          (object) "1",
          (object) "2",
          (object) "3",
          (object) "4",
          (object) "5",
          (object) "6",
          (object) "7",
          (object) "8"
        });
        this.CmbBlock1.Items.AddRange(new object[8]
        {
          (object) "1",
          (object) "2",
          (object) "3",
          (object) "4",
          (object) "5",
          (object) "6",
          (object) "7",
          (object) "8"
        });
        this.CmbBlock2.Items.AddRange(new object[8]
        {
          (object) "1",
          (object) "2",
          (object) "3",
          (object) "4",
          (object) "5",
          (object) "6",
          (object) "7",
          (object) "8"
        });
        this.CmbST.Items.AddRange(new object[8]
        {
          (object) "1",
          (object) "2",
          (object) "3",
          (object) "4",
          (object) "5",
          (object) "6",
          (object) "7",
          (object) "8"
        });
        this.LoadDGDataArea();
        this.LoadDGSectorTrailer();
        this.ChangeLocation("Simple");
        if (Operators.CompareString(this.CtrCode, "", false) == 0)
          return;
        this.SetComboIndex(this.CtrCode);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void LoadDGDataArea()
    {
      try
      {
        string[] strArray1 = new string[5]
        {
          "1",
          "KeyA|B",
          "KeyA|B",
          "KeyA|B",
          "KeyA|B"
        };
        string[] strArray2 = new string[5]
        {
          "2",
          "KeyA|B",
          "Never",
          "Never",
          "Never"
        };
        string[] strArray3 = new string[5]
        {
          "3",
          "KeyA|B",
          "KeyB",
          "Never",
          "Never"
        };
        string[] strArray4 = new string[5]
        {
          "4",
          "KeyA|B",
          "KeyB",
          "KeyB",
          "KeyA|B"
        };
        string[] strArray5 = new string[5]
        {
          "5",
          "KeyA|B",
          "Never",
          "Never",
          "KeyA|B"
        };
        string[] strArray6 = new string[5]
        {
          "6",
          "KeyB",
          "KeyB",
          "Never",
          "Never"
        };
        string[] strArray7 = new string[5]
        {
          "7",
          "KeyB",
          "Never",
          "Never",
          "Never"
        };
        string[] strArray8 = new string[5]
        {
          "8",
          "Never",
          "Never",
          "Never",
          "Never"
        };
        DataGridViewRowCollection rows = this.DGData.Rows;
        rows.Add((object[]) strArray1);
        rows.Add((object[]) strArray2);
        rows.Add((object[]) strArray3);
        rows.Add((object[]) strArray4);
        rows.Add((object[]) strArray5);
        rows.Add((object[]) strArray6);
        rows.Add((object[]) strArray7);
        rows.Add((object[]) strArray8);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void LoadDGSectorTrailer()
    {
      try
      {
        string[] strArray1 = new string[7]
        {
          "1",
          "Never",
          "KeyA",
          "KeyA",
          "Never",
          "KeyA",
          "KeyA"
        };
        string[] strArray2 = new string[7]
        {
          "2",
          "Never",
          "Never",
          "KeyA",
          "Never",
          "KeyA",
          "Never"
        };
        string[] strArray3 = new string[7]
        {
          "3",
          "Never",
          "KeyB",
          "KeyA|B",
          "Never",
          "Never",
          "KeyB"
        };
        string[] strArray4 = new string[7]
        {
          "4",
          "Never",
          "Never",
          "KeyA|B",
          "Never",
          "Never",
          "Never"
        };
        string[] strArray5 = new string[7]
        {
          "5",
          "Never",
          "KeyA",
          "KeyA",
          "KeyA",
          "KeyA",
          "KeyA"
        };
        string[] strArray6 = new string[7]
        {
          "6",
          "Never",
          "KeyB",
          "KeyA|B",
          "KeyB",
          "Never",
          "KeyB"
        };
        string[] strArray7 = new string[7]
        {
          "7",
          "Never",
          "Never",
          "KeyA|B",
          "KeyB",
          "Never",
          "Never"
        };
        string[] strArray8 = new string[7]
        {
          "8",
          "Never",
          "Never",
          "KeyA|B",
          "Never",
          "Never",
          "Never"
        };
        DataGridViewRowCollection rows = this.DGSectorTrailer.Rows;
        rows.Add((object[]) strArray1);
        rows.Add((object[]) strArray2);
        rows.Add((object[]) strArray3);
        rows.Add((object[]) strArray4);
        rows.Add((object[]) strArray5);
        rows.Add((object[]) strArray6);
        rows.Add((object[]) strArray7);
        rows.Add((object[]) strArray8);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void DA_Selected(object sender, EventArgs e)
    {
    }

    private void KeyAB_Selected(object sender, EventArgs e)
    {
    }

    private void BtnOK_Click(object sender, EventArgs e)
    {
      try
      {
        this.AddtoDataArea((object) this.CmbBlock0, 0);
        this.AddtoDataArea((object) this.CmbBlock1, 1);
        this.AddtoDataArea((object) this.CmbBlock2, 2);
        string text1 = this.CmbST.Text;
        if (Operators.CompareString(text1, "1", false) == 0)
        {
          this.C1[3] = "0";
          this.C2[3] = "0";
          this.C3[3] = "0";
          this.D1[3] = "1";
          this.D2[3] = "1";
          this.D3[3] = "1";
        }
        else if (Operators.CompareString(text1, "2", false) == 0)
        {
          this.C1[3] = "0";
          this.C2[3] = "1";
          this.C3[3] = "0";
          this.D1[3] = "1";
          this.D2[3] = "0";
          this.D3[3] = "1";
        }
        else if (Operators.CompareString(text1, "3", false) == 0)
        {
          this.C1[3] = "1";
          this.C2[3] = "0";
          this.C3[3] = "0";
          this.D1[3] = "0";
          this.D2[3] = "1";
          this.D3[3] = "1";
        }
        else if (Operators.CompareString(text1, "4", false) == 0)
        {
          this.C1[3] = "1";
          this.C2[3] = "1";
          this.C3[3] = "0";
          this.D1[3] = "0";
          this.D2[3] = "0";
          this.D3[3] = "1";
        }
        else if (Operators.CompareString(text1, "5", false) == 0)
        {
          this.C1[3] = "0";
          this.C2[3] = "0";
          this.C3[3] = "1";
          this.D1[3] = "1";
          this.D2[3] = "1";
          this.D3[3] = "0";
        }
        else if (Operators.CompareString(text1, "6", false) == 0)
        {
          this.C1[3] = "0";
          this.C2[3] = "1";
          this.C3[3] = "1";
          this.D1[3] = "1";
          this.D2[3] = "0";
          this.D3[3] = "0";
        }
        else if (Operators.CompareString(text1, "7", false) == 0)
        {
          this.C1[3] = "1";
          this.C2[3] = "0";
          this.C3[3] = "1";
          this.D1[3] = "0";
          this.D2[3] = "1";
          this.D3[3] = "0";
        }
        else if (Operators.CompareString(text1, "8", false) == 0)
        {
          this.C1[3] = "1";
          this.C2[3] = "1";
          this.C3[3] = "1";
          this.D1[3] = "0";
          this.D2[3] = "0";
          this.D3[3] = "0";
        }
        string str1 = Strings.Trim(this.txtKeyA.Text);
        if (str1.Length < 12)
          return;
        string str2 = Strings.Trim(this.txtKeyB.Text);
        if (str2.Length < 12)
          return;
        string str3;
        if (Operators.CompareString(this.BtnAdvanced.Text, "Advanced", false) == 0)
        {
          str3 = this.CtrCode + "69";
        }
        else
        {
          string str4 = this.D2[3] + this.D2[2] + this.D2[1] + this.D2[0] + this.D1[3] + this.D1[2] + this.D1[1] + this.D1[0];
          string str5 = this.C1[3] + this.C1[2] + this.C1[1] + this.C1[0] + this.D3[3] + this.D3[2] + this.D3[1] + this.D3[0];
          string str6 = this.C3[3] + this.C3[2] + this.C3[1] + this.C3[0] + this.C2[3] + this.C2[2] + this.C2[1] + this.C2[0];
          if (str4.Length < 8 | str5.Length < 8 | str6.Length < 8)
          {
            int num = (int) MessageBox.Show("The Access Conditions are not setting complete, please check the Data of Data Areas and Sector Trailer.");
            return;
          }
          str3 = Module1.BintoHex(Strings.Mid(str4, 1, 4)) + Module1.BintoHex(Strings.Mid(str4, 5, 4)) + Module1.BintoHex(Strings.Mid(str5, 1, 4)) + Module1.BintoHex(Strings.Mid(str5, 5, 4)) + Module1.BintoHex(Strings.Mid(str6, 1, 4)) + Module1.BintoHex(Strings.Mid(str6, 5, 4)) + "69";
        }
        string Sector = Module1.Fstr(Strings.Trim(this.lbltxtSector.Text), 2);
        string KeyType = Strings.Trim(this.lbltxtKeyMode.Text);
        string text2 = this.lbltxtKey.Text;
        Module1.RW310.Device_Address = Strings.Trim(MyProject.Forms.frmMain.CmbAddress.Text);
        if (Module1.RW310.write(str1 + str3 + str2, Sector, "03", KeyType, text2))
          Module1.AddLB("Sector:" + Sector + "Block:03Write Data Succeed");
        else
          Module1.AddLB("Write Data Failed" + Module1.RW310.ErrorMessage);
        this.Hide();
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void BtnAddtoBlock_Click(object sender, EventArgs e)
    {
    }

    private void ChangeLocation(string Bn)
    {
      try
      {
        if (Operators.CompareString(Bn, "Advanced", false) == 0)
        {
          this.GroupBox1.Visible = true;
          this.GroupBox3.Visible = true;
          this.BtnAdvanced.Text = "Simple";
          GroupBox groupBox2 = this.GroupBox2;
          Point point1 = new Point(12, 7);
          Point point2 = point1;
          groupBox2.Location = point2;
          GroupBox groupBox4 = this.GroupBox4;
          point1 = new Point(352, 7);
          Point point3 = point1;
          groupBox4.Location = point3;
          Button btnOk = this.BtnOK;
          point1 = new Point(461, 638);
          Point point4 = point1;
          btnOk.Location = point4;
          Button btnClose = this.BtnClose;
          point1 = new Point(591, 638);
          Point point5 = point1;
          btnClose.Location = point5;
          Button btnAdvanced = this.BtnAdvanced;
          point1 = new Point(363, 638);
          Point point6 = point1;
          btnAdvanced.Location = point6;
          this.Size = new Size(709, 710);
        }
        else
        {
          this.GroupBox1.Visible = false;
          this.GroupBox3.Visible = false;
          this.BtnAdvanced.Text = "Advanced";
          this.GroupBox2.Location = new Point(12, 7);
          GroupBox groupBox4 = this.GroupBox4;
          Point point7 = new Point(this.GroupBox1.Location.X, this.GroupBox1.Location.Y);
          Point point8 = point7;
          groupBox4.Location = point8;
          Button btnOk = this.BtnOK;
          point7 = new Point(125, 180);
          Point point9 = point7;
          btnOk.Location = point9;
          Button btnClose = this.BtnClose;
          point7 = new Point(252, 180);
          Point point10 = point7;
          btnClose.Location = point10;
          Button btnAdvanced = this.BtnAdvanced;
          point7 = new Point(25, 180);
          Point point11 = point7;
          btnAdvanced.Location = point11;
          this.Size = new Size(360, 260);
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void BtnAdvanced_Click(object sender, EventArgs e)
    {
      this.ChangeLocation(this.BtnAdvanced.Text);
    }

    private void BtnClose_Click(object sender, EventArgs e) => this.Hide();

    private void SetComboIndex(string fCode)
    {
      try
      {
        if (fCode.Length < 6)
          return;
        string str1 = Module1.HextoBin(Strings.Mid(fCode, 1, 1)) + Module1.HextoBin(Strings.Mid(fCode, 2, 1));
        string str2 = Module1.HextoBin(Strings.Mid(fCode, 3, 1)) + Module1.HextoBin(Strings.Mid(fCode, 4, 1));
        string str3 = Module1.HextoBin(Strings.Mid(fCode, 5, 1)) + Module1.HextoBin(Strings.Mid(fCode, 6, 1));
        int index = 0;
        do
        {
          this.C1[index] = Strings.Mid(str2, checked (4 - index), 1);
          this.C2[index] = Strings.Mid(str3, checked (8 - index), 1);
          this.C3[index] = Strings.Mid(str3, checked (4 - index), 1);
          checked { ++index; }
        }
        while (index <= 3);
        this.SetSectorTrailer(this.C1[3] + this.C2[3] + this.C3[3]);
        this.CmbBlock0.SelectedIndex = this.SetDataArea(this.C1[0] + this.C2[0] + this.C3[0]);
        this.CmbBlock1.SelectedIndex = this.SetDataArea(this.C1[1] + this.C2[1] + this.C3[1]);
        this.CmbBlock2.SelectedIndex = this.SetDataArea(this.C1[2] + this.C2[2] + this.C3[2]);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void SetSectorTrailer(string CC)
    {
      try
      {
        string Left = CC;
        if (Operators.CompareString(Left, "000", false) == 0)
          this.CmbST.SelectedIndex = 0;
        else if (Operators.CompareString(Left, "010", false) == 0)
          this.CmbST.SelectedIndex = 1;
        else if (Operators.CompareString(Left, "100", false) == 0)
          this.CmbST.SelectedIndex = 2;
        else if (Operators.CompareString(Left, "110", false) == 0)
          this.CmbST.SelectedIndex = 3;
        else if (Operators.CompareString(Left, "001", false) == 0)
          this.CmbST.SelectedIndex = 4;
        else if (Operators.CompareString(Left, "011", false) == 0)
          this.CmbST.SelectedIndex = 5;
        else if (Operators.CompareString(Left, "101", false) == 0)
          this.CmbST.SelectedIndex = 6;
        else if (Operators.CompareString(Left, "111", false) == 0)
          this.CmbST.SelectedIndex = 7;
        else
          this.CmbST.SelectedIndex = 0;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private int SetDataArea(string CC)
    {
      int num1;
      try
      {
        string Left = CC;
        num1 = Operators.CompareString(Left, "000", false) != 0 ? (Operators.CompareString(Left, "010", false) != 0 ? (Operators.CompareString(Left, "100", false) != 0 ? (Operators.CompareString(Left, "110", false) != 0 ? (Operators.CompareString(Left, "001", false) != 0 ? (Operators.CompareString(Left, "011", false) != 0 ? (Operators.CompareString(Left, "101", false) != 0 ? (Operators.CompareString(Left, "111", false) != 0 ? 4 : 7) : 6) : 5) : 4) : 3) : 2) : 1) : 0;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num2 = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
      return num1;
    }

    private void AddtoDataArea(object sender, int n)
    {
      try
      {
        string text = ((ComboBox) sender).Text;
        if (Operators.CompareString(text, "1", false) == 0)
        {
          this.C1[n] = "0";
          this.C2[n] = "0";
          this.C3[n] = "0";
          this.D1[n] = "1";
          this.D2[n] = "1";
          this.D3[n] = "1";
        }
        else if (Operators.CompareString(text, "2", false) == 0)
        {
          this.C1[n] = "0";
          this.C2[n] = "1";
          this.C3[n] = "0";
          this.D1[n] = "1";
          this.D2[n] = "0";
          this.D3[n] = "1";
        }
        else if (Operators.CompareString(text, "3", false) == 0)
        {
          this.C1[n] = "1";
          this.C2[n] = "0";
          this.C3[n] = "0";
          this.D1[n] = "0";
          this.D2[n] = "1";
          this.D3[n] = "1";
        }
        else if (Operators.CompareString(text, "4", false) == 0)
        {
          this.C1[n] = "1";
          this.C2[n] = "1";
          this.C3[n] = "0";
          this.D1[n] = "0";
          this.D2[n] = "0";
          this.D3[n] = "1";
        }
        else if (Operators.CompareString(text, "5", false) == 0)
        {
          this.C1[n] = "0";
          this.C2[n] = "0";
          this.C3[n] = "1";
          this.D1[n] = "1";
          this.D2[n] = "1";
          this.D3[n] = "0";
        }
        else if (Operators.CompareString(text, "6", false) == 0)
        {
          this.C1[n] = "0";
          this.C2[n] = "1";
          this.C3[n] = "1";
          this.D1[n] = "1";
          this.D2[n] = "0";
          this.D3[n] = "0";
        }
        else if (Operators.CompareString(text, "7", false) == 0)
        {
          this.C1[n] = "1";
          this.C2[n] = "0";
          this.C3[n] = "1";
          this.D1[n] = "0";
          this.D2[n] = "1";
          this.D3[n] = "0";
        }
        else
        {
          if (Operators.CompareString(text, "8", false) != 0)
            return;
          this.C1[n] = "1";
          this.C2[n] = "1";
          this.C3[n] = "1";
          this.D1[n] = "0";
          this.D2[n] = "0";
          this.D3[n] = "0";
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void ChangeBlock(object sender, EventArgs e)
    {
      try
      {
        ComboBox sender1 = (ComboBox) sender;
        string name = sender1.Name;
        if (Operators.CompareString(name, "CmbBlock0", false) == 0)
          this.AddtoDataArea((object) sender1, 0);
        else if (Operators.CompareString(name, "CmbBlock1", false) == 0)
        {
          this.AddtoDataArea((object) sender1, 1);
        }
        else
        {
          if (Operators.CompareString(name, "CmbBlock2", false) != 0)
            return;
          this.AddtoDataArea((object) sender1, 2);
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) MessageBox.Show(ex.Message);
        ProjectData.ClearProjectError();
      }
    }
  }
}
