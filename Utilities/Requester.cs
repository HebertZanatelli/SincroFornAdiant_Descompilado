// Decompiled with JetBrains decompiler
// Type: SincroForneAdiant.Utilities.Requester
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using RestSharp;
using SincroForneAdiant.Entidade;
using System;
using System.Net;
using System.Net.Security;

#nullable disable
namespace SincroForneAdiant.Utilities
{
  internal class Requester
  {
    private const string BaseUrl = "https://172.16.80.4:50000/b1s/v1";

    public Requester.RetornoExecutarMethod ExecutarMethod(
      ref ParLogin.Login login,
      string url,
      string body,
      Method method)
    {
      if (url != "/Login" && url != "/Logout")
      {
        Conexao.ExecutarLogin(ref login);
        if (!login.LoginOK)
          return (Requester.RetornoExecutarMethod) null;
      }
      try
      {
        RestClient restClient = new RestClient("https://172.16.80.4:50000/b1s/v1" + url);
        restClient.Timeout = -1;
        RestRequest request = new RestRequest(method);
        request.AddHeader("Content-Type", "application/json");
        if (url != "/Login" && url != "/Logout")
          request.AddCookie("B1SESSION", login.SessionId);
        if ((method == Method.POST || method == Method.PUT || method == Method.PATCH) && body != string.Empty)
          request.AddParameter("application/json", (object) body, ParameterType.RequestBody);
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback) ((sender, certificate, chain, sslPolicyErrors) => true);
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
        IRestResponse restResponse = restClient.Execute((IRestRequest) request);
        return new Requester.RetornoExecutarMethod()
        {
          statuscode = restResponse.StatusCode,
          retorno = restResponse.Content
        };
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.Message);
        return (Requester.RetornoExecutarMethod) null;
      }
    }

    public class RetornoExecutarMethod
    {
      public HttpStatusCode statuscode { get; set; }

      public string retorno { get; set; }
    }
  }
}
