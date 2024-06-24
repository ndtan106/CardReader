// Decompiled with JetBrains decompiler
// Type: DemoMifare.My.Resources.Resources
// Assembly: DemoMifare, Version=1.0.3.6, Culture=neutral, PublicKeyToken=null
// MVID: 8E87D56E-DE5B-43E0-AD21-D215723C40C8
// Assembly location: D:\Code\CardReader\doc\DemoMifare-V3.6.exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

#nullable disable
namespace DemoMifare.My.Resources
{
  [CompilerGenerated]
  [HideModuleName]
  [StandardModule]
  [DebuggerNonUserCode]
  [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
  internal sealed class Resources
  {
    private static ResourceManager resourceMan;
    private static CultureInfo resourceCulture;

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static ResourceManager ResourceManager
    {
      get
      {
        if (object.ReferenceEquals((object) DemoMifare.My.Resources.Resources.resourceMan, (object) null))
          DemoMifare.My.Resources.Resources.resourceMan = new ResourceManager("DemoMifare.Resources", typeof (DemoMifare.My.Resources.Resources).Assembly);
        return DemoMifare.My.Resources.Resources.resourceMan;
      }
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static CultureInfo Culture
    {
      get => DemoMifare.My.Resources.Resources.resourceCulture;
      set => DemoMifare.My.Resources.Resources.resourceCulture = value;
    }

    internal static Bitmap background
    {
      get
      {
        return (Bitmap) RuntimeHelpers.GetObjectValue(DemoMifare.My.Resources.Resources.ResourceManager.GetObject(nameof (background), DemoMifare.My.Resources.Resources.resourceCulture));
      }
    }
  }
}
