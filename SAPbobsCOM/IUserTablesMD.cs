// Decompiled with JetBrains decompiler
// Type: SAPbobsCOM.IUserTablesMD
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace SAPbobsCOM
{
  [CompilerGenerated]
  [Guid("FC571383-8375-4B7D-BDEF-4EF2B91B7751")]
  [TypeIdentifier]
  [ComImport]
  public interface IUserTablesMD
  {
    [DispId(1)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    int Add();

    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap1_4();

    [DispId(6)]
    string TableName { [DispId(6), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

    [DispId(7)]
    string TableDescription { [DispId(7), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(7), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

    [DispId(8)]
    BoUTBTableType TableType { [DispId(8), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(8), MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
  }
}
