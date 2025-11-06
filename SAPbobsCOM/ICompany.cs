// Decompiled with JetBrains decompiler
// Type: SAPbobsCOM.ICompany
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace SAPbobsCOM
{
  [CompilerGenerated]
  [Guid("3BA8DAED-5B33-4CE4-A4B8-B4308D86E524")]
  [TypeIdentifier]
  [ComImport]
  public interface ICompany
  {
    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap1_16();

    [DispId(14)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    [return: MarshalAs(UnmanagedType.IDispatch)]
    object GetBusinessObject(BoObjectTypes Object);

    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap2_1();

    [DispId(17)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    void Disconnect();

    [SpecialName]
    [MethodImpl(MethodCodeType = MethodCodeType.Runtime)]
    sealed extern void _VtblGap3_30();

    [DispId(39)]
    [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    [return: MarshalAs(UnmanagedType.BStr)]
    string GetLastErrorDescription();
  }
}
