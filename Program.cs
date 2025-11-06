// Decompiled with JetBrains decompiler
// Type: SincroForneAdiant.Program
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using SincroForneAdiant.Entidade;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

#nullable disable
namespace SincroForneAdiant
{
  internal class Program
  {
    private static void Main(string[] args)
    {
      if (((IEnumerable<Process>) Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Assembly.GetEntryAssembly().Location))).Count<Process>() > 1)
      {
        Console.WriteLine("Somente um aplicativo pode estar sendo executado no momento.");
        Environment.Exit(0);
      }
      Console.WriteLine("Inicio do programa");
      ParLogin.Login login = new ParLogin.Login();
      Conexao.ExecutarLogin(ref login);
      PurchaseDownPayments.Root paymentsPendente = PurchaseDownPayments.GetPurchaseDownPaymentsPendente(ref login);
      if (paymentsPendente != null)
      {
        foreach (PurchaseDownPayments.Value doc in paymentsPendente.value)
        {
          Console.WriteLine(string.Format("doc.DocEntry: {0} ", (object) doc.DocEntry));
          if (PurchaseInvoices.InsertPurchaseInvoices(ref login, doc) && PurchaseDownPayments.PutPurchaseDownPayments(ref login, doc))
            Console.WriteLine("Documento alterado!");
        }
      }
      Conexao.ExecutarLogout(ref login);
      Console.Write("Fim do programa");
    }
  }
}
