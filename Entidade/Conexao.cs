// Decompiled with JetBrains decompiler
// Type: SincroForneAdiant.Entidade.Conexao
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using RestSharp;
using SincroForneAdiant.Utilities;
using System;
using System.Net;
using System.Text.Json;

#nullable disable
namespace SincroForneAdiant.Entidade
{
  internal class Conexao
  {
    public static void ExecutarLogin(ref ParLogin.Login login)
    {
      if (login.SessionValid())
        return;
      Console.WriteLine("Iniciando a class Login!");
      Requester requester = new Requester();
      try
      {
        string body = "{\"CompanyDB\": \"SBO_NKG_PRD\",\"UserName\": \"manager\",\"Password\": \"IntraG!19\"} ";
        Requester.RetornoExecutarMethod retornoExecutarMethod = requester.ExecutarMethod(ref login, "/Login", body, Method.POST);
        if (retornoExecutarMethod.statuscode == HttpStatusCode.OK)
        {
          login = JsonSerializer.Deserialize<ParLogin.Login>(retornoExecutarMethod.retorno);
          login.LoginOK = true;
          login.UltimaSession = DateTime.Now.AddSeconds(-30.0);
        }
        else
          login.Limpar();
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.Message);
        login.Limpar();
      }
    }

    public static void ExecutarLogout(ref ParLogin.Login login)
    {
      login.Limpar();
      if (!login.SessionValid())
        return;
      Console.WriteLine("Iniciando a class Logout!");
      Requester requester = new Requester();
      try
      {
        requester.ExecutarMethod(ref login, "/Logout", string.Empty, Method.POST);
      }
      catch (Exception ex)
      {
      }
    }
  }
}
