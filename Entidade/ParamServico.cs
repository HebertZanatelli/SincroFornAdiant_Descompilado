// Decompiled with JetBrains decompiler
// Type: SincroForneAdiant.Entidade.ParamServico
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using RestSharp;
using SincroForneAdiant.Utilities;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;

#nullable disable
namespace SincroForneAdiant.Entidade
{
  internal class ParamServico
  {
    private static readonly string EndPoint = "/U_PRESPARAM";

    public static ParamServico.Root GetParamServico(ref ParLogin.Login login)
    {
      Requester requester = new Requester();
      try
      {
        Requester.RetornoExecutarMethod retornoExecutarMethod = requester.ExecutarMethod(ref login, ParamServico.EndPoint, string.Empty, Method.GET);
        return retornoExecutarMethod.statuscode == HttpStatusCode.OK ? JsonSerializer.Deserialize<ParamServico.Root>(retornoExecutarMethod.retorno) : (ParamServico.Root) null;
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.Message);
        return (ParamServico.Root) null;
      }
    }

    public static ParamServico.Value GetValue(string pCode, List<ParamServico.Value> value)
    {
      ParamServico.Value obj1 = (ParamServico.Value) null;
      foreach (ParamServico.Value obj2 in value)
      {
        if (obj2.Code == pCode)
        {
          obj1 = obj2;
          break;
        }
      }
      return obj1;
    }

    public class Root
    {
      public string OdataMetadata { get; set; }

      public List<ParamServico.Value> value { get; set; }
    }

    public class Value
    {
      public string Code { get; set; }

      public string Name { get; set; }

      public string U_CostingCode { get; set; }

      public string U_TaxCode { get; set; }

      public int? U_SeqCode { get; set; }

      public override string ToString()
      {
        return "Code: " + this.Code + "\n Name: " + this.Name + "\n U_CostingCode: " + this.U_CostingCode + "\n U_TaxCode: " + this.U_TaxCode + "\n U_SeqCode: " + this.U_SeqCode.ToString() + "\n";
      }
    }
  }
}
