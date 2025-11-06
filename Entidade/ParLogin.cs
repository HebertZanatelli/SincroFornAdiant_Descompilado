// Decompiled with JetBrains decompiler
// Type: SincroForneAdiant.Entidade.ParLogin
// Assembly: SincroForneAdiant, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 4973AC30-3E84-42DC-9A1D-F0FE3A8571DA
// Assembly location: C:\Users\heber\OneDrive\Área de Trabalho\Serv_Presumido\Serv_Presumido\SincroForneAdiant.exe

using System;

#nullable disable
namespace SincroForneAdiant.Entidade
{
  internal class ParLogin
  {
    public class Login
    {
      public string odatametadata { get; set; }

      public string SessionId { get; set; }

      public string Version { get; set; }

      public int SessionTimeout { get; set; }

      public DateTime UltimaSession { get; set; }

      public bool LoginOK { get; set; }

      public Login() => this.Limpar();

      public override string ToString()
      {
        return "odatametadata: " + this.odatametadata + "\n SessionId: " + this.SessionId + "\n Version: " + this.Version + "\n SessionTimeout: " + this.SessionTimeout.ToString() + "\n UltimaSession: " + this.UltimaSession.ToString() + "\n LoginOK: " + this.LoginOK.ToString();
      }

      public void Limpar()
      {
        this.odatametadata = string.Empty;
        this.SessionId = string.Empty;
        this.Version = string.Empty;
        this.SessionTimeout = 0;
        this.UltimaSession = DateTime.Now;
        this.LoginOK = false;
      }

      public bool SessionValid()
      {
        return this.LoginOK && this.UltimaSession.AddMinutes((double) this.SessionTimeout) > DateTime.Now;
      }
    }
  }
}
