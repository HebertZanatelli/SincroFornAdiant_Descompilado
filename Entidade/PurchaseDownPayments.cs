// Decompiled with JetBrains decompiler
// Type: SincroForneAdiant.Entidade.PurchaseDownPayments
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using RestSharp;
using SincroForneAdiant.Utilities;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

#nullable disable
namespace SincroForneAdiant.Entidade
{
  internal class PurchaseDownPayments
  {
    private static readonly string EndPoint = "/PurchaseDownPayments";

    public static PurchaseDownPayments.Root GetPurchaseDownPaymentsPendente(ref ParLogin.Login login)
    {
      Console.WriteLine("GetPurchaseDownPaymentsPendente...........");
      string str = "?$filter=U_tp_nfgerada eq '1'&$inlinecount=allpages";
      Requester requester = new Requester();
      try
      {
        PurchaseDownPayments.Root paymentsPendente = new PurchaseDownPayments.Root();
        int num1 = 0;
        int num2 = 0;
        do
        {
          string url;
          if (num1 == 0)
          {
            url = PurchaseDownPayments.EndPoint + str;
            Console.WriteLine("Obtendo registro principal " + DateTime.Now.ToString());
          }
          else
          {
            url = PurchaseDownPayments.EndPoint + str + "&$skip=" + num1.ToString();
            Console.WriteLine(string.Format("Obtendo registro {0} de {1} ", (object) num1, (object) num2));
          }
          Requester.RetornoExecutarMethod retornoExecutarMethod = requester.ExecutarMethod(ref login, url, string.Empty, Method.GET);
          if (retornoExecutarMethod.statuscode == HttpStatusCode.OK)
          {
            PurchaseDownPayments.Root root = JsonSerializer.Deserialize<PurchaseDownPayments.Root>(retornoExecutarMethod.retorno);
            num2 = Convert.ToInt32(root.Odatacount);
            paymentsPendente.value.AddRange((IEnumerable<PurchaseDownPayments.Value>) root.value);
            num1 += 20;
          }
          else
            break;
        }
        while (num1 < num2);
        return paymentsPendente;
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.Message);
        return (PurchaseDownPayments.Root) null;
      }
    }

    public static bool PutPurchaseDownPayments(
      ref ParLogin.Login login,
      PurchaseDownPayments.Value value)
    {
      string url = PurchaseDownPayments.EndPoint + string.Format("({0})", (object) value.DocEntry);
      string body = "{ \"U_tp_nfgerada\": \"2\" }";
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

    public class DocumentLine
    {
      public int LineNum { get; set; }

      public string ItemCode { get; set; }

      public string ItemDescription { get; set; }

      public double Quantity { get; set; }

      public double Price { get; set; }

      public double PriceAfterVAT { get; set; }

      public string Currency { get; set; }

      public string WarehouseCode { get; set; }

      public double Factor1 { get; set; }

      public double Factor2 { get; set; }

      public double Factor3 { get; set; }

      public double Factor4 { get; set; }

      public int VolumeUnit { get; set; }

      public string MeasureUnit { get; set; }

      public double UnitsOfMeasurment { get; set; }

      public double LineTotal { get; set; }

      public double UnitPrice { get; set; }

      public string LineStatus { get; set; }

      public double PackageQuantity { get; set; }

      public string Text { get; set; }

      public double GrossBuyPrice { get; set; }

      public double GrossProfitTotalBasePrice { get; set; }

      public int UoMEntry { get; set; }

      public double InventoryQuantity { get; set; }

      public double GrossTotal { get; set; }

      public double U_B1SYS_IVAST { get; set; }

      public double U_B1SYS_QtyPerTaxUoM { get; set; }

      public object CostingCode { get; set; }

      public object WTLiable { get; set; }

      public double TotalInclTax { get; set; }
    }

    public class Root
    {
      [JsonPropertyName("odata.count")]
      public string Odatacount { get; set; }

      public string OdataMetadata { get; set; }

      [JsonPropertyName("odata.nextLink")]
      public string OdatanextLink { get; set; }

      public List<PurchaseDownPayments.Value> value { get; set; }

      public Root() => this.value = new List<PurchaseDownPayments.Value>();
    }

    public class Value
    {
      public int DocEntry { get; set; }

      public int DocNum { get; set; }

      public string DocType { get; set; }

      public string HandWritten { get; set; }

      public string Printed { get; set; }

      public string DocDate { get; set; }

      public string DocDueDate { get; set; }

      public string CardCode { get; set; }

      public string CardName { get; set; }

      public string Address { get; set; }

      public double DocTotal { get; set; }

      public int PaymentGroupCode { get; set; }

      public int Series { get; set; }

      public string PaymentMethod { get; set; }

      public string PayToCode { get; set; }

      public int BPL_IDAssignedToInvoice { get; set; }

      public double DownPaymentAmount { get; set; }

      public double DownPaymentPercentage { get; set; }

      public string DownPaymentType { get; set; }

      public string ControlAccount { get; set; }

      public int ExtraMonth { get; set; }

      public int ExtraDays { get; set; }

      public string StartFrom { get; set; }

      public string ApplyCurrentVATRatesForDownPaymentsToDraw { get; set; }

      public string ClosingOption { get; set; }

      public object SpecifiedClosingDate { get; set; }

      public string DocumentDelivery { get; set; }

      public string BPLName { get; set; }

      public object DiscountPercent { get; set; }

      public double TotalDiscount { get; set; }

      public string U_tp_nfgerada { get; set; }

      public string U_cd_referencia { get; set; }

      public int U_cd_nf_cafe { get; set; }

      public string NumAtCard { get; set; }

      public string U_dt_pgtopresumido { get; set; }

      public List<PurchaseDownPayments.DocumentLine> DocumentLines { get; set; }

      public Value() => this.DocumentLines = new List<PurchaseDownPayments.DocumentLine>();
    }
  }
}
