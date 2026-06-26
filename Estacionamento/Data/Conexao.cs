using System;

namespace Estacionamento.Data
{
    public static class Conexao
    {
        // Altere para a sua instância local se necessário (ex: (localdb)\MSSQLLocalDB)
        public static string StringConexao => @"Server=(localdb)\MSSQLLocalDB;Database=EstacionamentoDB;Trusted_Connection=True;TrustServerCertificate=True;";
    }
}