// Decompiled with JetBrains decompiler
// Type: SincroForneAdiant.Entidade.PurchaseInvoices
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
  internal class PurchaseInvoices
  {
    private static readonly string EndPoint = "/PurchaseInvoices";

    public static bool InsertPurchaseInvoices(
      ref ParLogin.Login login,
      PurchaseDownPayments.Value doc)
    {
      Console.WriteLine("Criando a NF");
      ParamServico.Root paramServico = ParamServico.GetParamServico(ref login);
      ParamServico.Value obj = ParamServico.GetValue(doc.BPL_IDAssignedToInvoice.ToString(), paramServico.value);
      PurchaseInvoices.Root root1 = new PurchaseInvoices.Root();
      root1.CardCode = doc.CardCode;
      try
      {
        root1.SequenceCode = obj.U_SeqCode;
      }
      catch (Exception ex)
      {
        Console.WriteLine("Sem sequencia de NF para centro de custo");
        return false;
      }
      root1.Comments = doc.CardCode + " NF - ?";
      root1.JournalMemo = doc.CardCode + " NF - ?";
      root1.Indicator = "N";
      root1.DocumentStatus = "bost_Close";
      root1.DocTotal = 0.0;
      root1.DiscountPercent = 0.0;
      root1.TotalDiscount = 0.0;
      root1.BPL_IDAssignedToInvoice = doc.BPL_IDAssignedToInvoice;
      root1.OpeningRemarks = "CREDITO DE ICMS RECEBIDO DE PRODUTOR RURAL EM TRANSFERÊNCIA ART. 75 XXXIII DO RICMS SEM MOVIMENTACAO FISICA CAMPO UNIDADE E QUANTIDADE COM VALORES SIMBOLICOS PARA VALIDACAO NFe REFERETNE NF. " + doc.U_cd_nf_cafe.ToString() + " ICMS PRODUTOR ART 75 INC XXXIII";
      root1.ClosingRemarks = doc.U_cd_referencia + " - " + doc.CardName;
      root1.U_OP_NF = "2";
      root1.U_ic_icms_presumido = "SIM";
      root1.U_ic_enviar_nfe = "SIM";
      root1.NumAtCard = doc.NumAtCard;
      root1.DocDate = doc.U_dt_pgtopresumido;
      root1.TaxExtension = new PurchaseInvoices.TaxExtension()
      {
        Incoterms = "9",
        PackDescription = "NENHUMA"
      };
      root1.DocumentInstallments.Add(new PurchaseInvoices.DocumentInstallment()
      {
        DueDate = DateTime.Today.ToString("yyyy-MM-dd"),
        Percentage = 100.0,
        Total = 0.0,
        PaymentOrdered = "tNO",
        U_IV_Juros = 0.0
      });
      PurchaseInvoices.DocumentLine documentLine = new PurchaseInvoices.DocumentLine();
      documentLine.LineNum = 0;
      documentLine.ItemCode = doc.DocumentLines[0].ItemCode;
      documentLine.Quantity = doc.DocumentLines[0].Quantity;
      documentLine.Price = 0.0;
      try
      {
        documentLine.CostingCode = obj.U_CostingCode;
      }
      catch (Exception ex)
      {
        Console.WriteLine("Sem centro de custos");
        return false;
      }
      try
      {
        documentLine.TaxCode = obj.U_TaxCode;
      }
      catch (Exception ex)
      {
        Console.WriteLine("Sem Codigo de Imposto");
        return false;
      }
      documentLine.WTLiable = "tNO";
      documentLine.TaxOnly = "tNO";
      documentLine.LineTotal = 0.0;
      documentLine.TotalInclTax = 0.0;
      documentLine.Usage = 68;
      documentLine.UnitPrice = 0.0;
      documentLine.Weight1 = doc.DocTotal;
      root1.DocumentLines.Add(documentLine);
      string body = JsonSerializer.Serialize<PurchaseInvoices.Root>(root1);
      Requester requester = new Requester();
      try
      {
        Requester.RetornoExecutarMethod retornoExecutarMethod = requester.ExecutarMethod(ref login, PurchaseInvoices.EndPoint, body, Method.POST);
        bool flag = retornoExecutarMethod.statuscode == HttpStatusCode.Created && retornoExecutarMethod.retorno != string.Empty;
        if (flag)
        {
          PurchaseInvoices.Root root2 = JsonSerializer.Deserialize<PurchaseInvoices.Root>(retornoExecutarMethod.retorno);
          Console.WriteLine("Nota fiscal criada! " + root2.DocEntry.ToString());
          PurchaseInvoices.PathPurchaseInvoicesObs(ref login, root2);
        }
        else
          Console.WriteLine(retornoExecutarMethod.retorno);
        return flag;
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.Message);
        return false;
      }
    }

    public static bool PathPurchaseInvoicesObs(ref ParLogin.Login login, PurchaseInvoices.Root root)
    {
      Console.WriteLine("Alterando a NF");
      string url = PurchaseInvoices.EndPoint + string.Format("({0})", (object) root.DocEntry);
      string str = root.CardCode + " - NF - " + root.SequenceSerial.ToString();
      string body = "{\"Comments\": \"" + str + "\", \"JournalMemo\": \"" + str + "\", \"TaxExtension\": { \"NetWeight\": 0}   }";
      Requester requester = new Requester();
      try
      {
        Requester.RetornoExecutarMethod retornoExecutarMethod = requester.ExecutarMethod(ref login, url, body, Method.PATCH);
        bool flag = retornoExecutarMethod.statuscode == HttpStatusCode.NoContent;
        if (!flag)
          Console.WriteLine(retornoExecutarMethod.retorno);
        return flag;
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.Message);
        return false;
      }
    }

    public class DocumentInstallment
    {
      public string DueDate { get; set; }

      public double Percentage { get; set; }

      public double Total { get; set; }

      public string PaymentOrdered { get; set; }

      public double U_IV_Juros { get; set; }
    }

    public class DocumentLine
    {
      public int LineNum { get; set; }

      public string ItemCode { get; set; }

      public double Quantity { get; set; }

      public double Price { get; set; }

      public string CostingCode { get; set; }

      public string TaxCode { get; set; }

      public string WTLiable { get; set; }

      public double LineTotal { get; set; }

      public double TotalInclTax { get; set; }

      public int Usage { get; set; }

      public double UnitPrice { get; set; }

      public string TaxOnly { get; set; }

      public double Weight1 { get; set; }
    }

    public class Root
    {
      public int? DocEntry { get; set; }

      public string CardCode { get; set; }

      public string Comments { get; set; }

      public string JournalMemo { get; set; }

      public string Indicator { get; set; }

      public string DocumentStatus { get; set; }

      public double DocTotal { get; set; }

      public double DiscountPercent { get; set; }

      public double TotalDiscount { get; set; }

      public int BPL_IDAssignedToInvoice { get; set; }

      public string OpeningRemarks { get; set; }

      public string ClosingRemarks { get; set; }

      public string U_OP_NF { get; set; }

      public string U_ic_icms_presumido { get; set; }

      public int? SequenceCode { get; set; }

      public int? SequenceSerial { get; set; }

      public string NumAtCard { get; set; }

      public string U_ic_enviar_nfe { get; set; }

      public string DocDate { get; set; }

      public List<PurchaseInvoices.DocumentLine> DocumentLines { get; set; }

      public List<PurchaseInvoices.DocumentInstallment> DocumentInstallments { get; set; }

      public PurchaseInvoices.TaxExtension TaxExtension { get; set; }

      public Root()
      {
        this.DocumentLines = new List<PurchaseInvoices.DocumentLine>();
        this.DocumentInstallments = new List<PurchaseInvoices.DocumentInstallment>();
      }
    }

    public class TaxExtension
    {
      public string Incoterms { get; set; }

      public string PackDescription { get; set; }
    }
  }
}
