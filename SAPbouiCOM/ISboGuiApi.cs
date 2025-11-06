// Decompiled with JetBrains decompiler
// Type: SAPbouiCOM.ISboGuiApi
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace SAPbouiCOM
{
  [CompilerGenerated]
  [Guid("DC263C9F-9666-495A-AD08-93528E590982")]
  [TypeIdentifier]
  [ComImport]
  public interface ISboGuiApi
  {
    [DispId(1)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void Connect([MarshalAs(UnmanagedType.BStr), In] string ConnectionStr);

    [DispId(2)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    [return: MarshalAs(UnmanagedType.Interface)]
    Application GetApplication([In] int AppId = -1);
  }
}
