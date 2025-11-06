// Decompiled with JetBrains decompiler
// Type: SincroForneAdiant.Utilities.ComandosDDL
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using Microsoft.CSharp.RuntimeBinder;
using SAPbobsCOM;
using SAPbouiCOM;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace SincroForneAdiant.Utilities
{
  internal class ComandosDDL
  {
    public static Application oApplication;
    public static SAPbobsCOM.Company oCompany;

    public static void AlterarEstrutura()
    {
      Console.WriteLine("Iniciando a alteração da estrutura!");
      ComandosDDL.Iniciarlizar();
      ComandosDDL.CreateField("ODPO", "tp_nfgerada", "Tp. NF Gerada", BoFieldTypes.db_Alpha, 1, new string[3, 2]
      {
        {
          "0",
          "Não Gerar"
        },
        {
          "1",
          "Pendente"
        },
        {
          "2",
          "Gerada"
        }
      });
      ComandosDDL.CreateField("ODPO", "dt_pgtopresumido", "Dt. Pgto Presumido", BoFieldTypes.db_Date, 8);
      ComandosDDL.Finalizar();
      Console.WriteLine("Finaliznado a alteração da estrutura!");
    }

    public static void Iniciarlizar()
    {
      // ISSUE: variable of a compiler-generated type
      SboGuiApi instance = (SboGuiApi) Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("6CF0D1E0-470B-4684-B9B5-70F9A5ACBB06")));
      string ConnectionStr = "0030002C0030002C00530041005000420044005F00440061007400650076002C0050004C006F006D0056004900490056";
      // ISSUE: reference to a compiler-generated method
      instance.Connect(ConnectionStr);
      // ISSUE: reference to a compiler-generated method
      ComandosDDL.oApplication = instance.GetApplication();
      // ISSUE: reference to a compiler-generated field
      if (ComandosDDL.\u003C\u003Eo__3.\u003C\u003Ep__0 == null)
      {
        // ISSUE: reference to a compiler-generated field
        ComandosDDL.\u003C\u003Eo__3.\u003C\u003Ep__0 = CallSite<Func<CallSite, object, SAPbobsCOM.Company>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof (SAPbobsCOM.Company), typeof (ComandosDDL)));
      }
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated method
      ComandosDDL.oCompany = ComandosDDL.\u003C\u003Eo__3.\u003C\u003Ep__0.Target((CallSite) ComandosDDL.\u003C\u003Eo__3.\u003C\u003Ep__0, ComandosDDL.oApplication.Company.GetDICompany());
    }

    public static void Finalizar() => ComandosDDL.oCompany.Disconnect();

    public static void CreateTable(string table, string name, BoUTBTableType type)
    {
      // ISSUE: reference to a compiler-generated field
      if (ComandosDDL.\u003C\u003Eo__5.\u003C\u003Ep__0 == null)
      {
        // ISSUE: reference to a compiler-generated field
        ComandosDDL.\u003C\u003Eo__5.\u003C\u003Ep__0 = CallSite<Func<CallSite, object, UserTablesMD>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof (UserTablesMD), typeof (ComandosDDL)));
      }
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated method
      // ISSUE: variable of a compiler-generated type
      UserTablesMD o = ComandosDDL.\u003C\u003Eo__5.\u003C\u003Ep__0.Target((CallSite) ComandosDDL.\u003C\u003Eo__5.\u003C\u003Ep__0, ComandosDDL.oCompany.GetBusinessObject(BoObjectTypes.oUserTables));
      o.TableName = table;
      o.TableName = table;
      o.TableDescription = name;
      o.TableType = type;
      // ISSUE: reference to a compiler-generated method
      o.Add();
      Marshal.ReleaseComObject((object) o);
    }

    public static void CreateField(
      string table,
      string name,
      string desc,
      BoFieldTypes Type,
      int editsize)
    {
      // ISSUE: reference to a compiler-generated field
      if (ComandosDDL.\u003C\u003Eo__6.\u003C\u003Ep__0 == null)
      {
        // ISSUE: reference to a compiler-generated field
        ComandosDDL.\u003C\u003Eo__6.\u003C\u003Ep__0 = CallSite<Func<CallSite, object, UserFieldsMD>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof (UserFieldsMD), typeof (ComandosDDL)));
      }
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated method
      // ISSUE: variable of a compiler-generated type
      UserFieldsMD o = ComandosDDL.\u003C\u003Eo__6.\u003C\u003Ep__0.Target((CallSite) ComandosDDL.\u003C\u003Eo__6.\u003C\u003Ep__0, ComandosDDL.oCompany.GetBusinessObject(BoObjectTypes.oUserFields));
      o.TableName = table;
      o.Name = name;
      o.Description = desc;
      o.Type = Type;
      if (Type == BoFieldTypes.db_Alpha)
        o.EditSize = editsize;
      if (Type == BoFieldTypes.db_Float)
        o.SubType = BoFldSubTypes.st_Quantity;
      // ISSUE: reference to a compiler-generated method
      o.Add();
      Marshal.ReleaseComObject((object) o);
    }

    public static void CreateField(
      string table,
      string name,
      string desc,
      BoFieldTypes Type,
      int editsize,
      string[,] validvalues)
    {
      // ISSUE: reference to a compiler-generated field
      if (ComandosDDL.\u003C\u003Eo__7.\u003C\u003Ep__0 == null)
      {
        // ISSUE: reference to a compiler-generated field
        ComandosDDL.\u003C\u003Eo__7.\u003C\u003Ep__0 = CallSite<Func<CallSite, object, UserFieldsMD>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof (UserFieldsMD), typeof (ComandosDDL)));
      }
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated field
      // ISSUE: reference to a compiler-generated method
      // ISSUE: variable of a compiler-generated type
      UserFieldsMD o = ComandosDDL.\u003C\u003Eo__7.\u003C\u003Ep__0.Target((CallSite) ComandosDDL.\u003C\u003Eo__7.\u003C\u003Ep__0, ComandosDDL.oCompany.GetBusinessObject(BoObjectTypes.oUserFields));
      o.TableName = table;
      o.Name = name;
      o.Description = desc;
      o.Type = Type;
      if (Type == BoFieldTypes.db_Alpha)
        o.Size = editsize;
      if (Type == BoFieldTypes.db_Float)
        o.SubType = BoFldSubTypes.st_Quantity;
      for (int index = 0; index < validvalues.GetLength(0); ++index)
      {
        o.ValidValues.Value = validvalues[index, 0];
        o.ValidValues.Description = validvalues[index, 1];
        // ISSUE: reference to a compiler-generated method
        o.ValidValues.Add();
      }
      o.DefaultValue = validvalues[0, 0];
      // ISSUE: reference to a compiler-generated method
      o.Add();
      // ISSUE: reference to a compiler-generated method
      ComandosDDL.oCompany.GetLastErrorDescription();
      Marshal.ReleaseComObject((object) o);
    }
  }
}
