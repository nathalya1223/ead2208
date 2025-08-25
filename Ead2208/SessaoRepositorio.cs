namespace Ead2208
{
    public class SessaoRepositorio
    {
         private readonly string connectionString = "Server=localhost;Database=CinemaDB;Trusted_Connection=True;";

        public void CadastrarSessao(Sessao sessao)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("INSERT INTO Sessoes (IdFilme, Data, Hora) VALUES (@IdFilme, @Data, @Hora)", con);
            cmd.Parameters.AddWithValue("@IdFilme", sessao.IdFilme);
            cmd.Parameters.AddWithValue("@Data", sessao.Data);
            cmd.Parameters.AddWithValue("@Hora", sessao.Hora);
            cmd.ExecuteNonQuery();
        }

        public List<Sessao> ListarSessoesPorFilme(int idFilme)
        {
            var sessoes = new List<Sessao>();
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("SELECT * FROM Sessoes WHERE IdFilme=@IdFilme", con);
            cmd.Parameters.AddWithValue("@IdFilme", idFilme);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                sessoes.Add(new Sessao
                {
                    IdSessao = (int)reader["IdSessao"],
                    IdFilme = (int)reader["IdFilme"],
                    Data = (DateTime)reader["Data"],
                    Hora = (TimeSpan)reader["Hora"]
                });
            }
            return sessoes;
        }

        public void AtualizarSessao(Sessao sessao)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("UPDATE Sessoes SET Data=@Data, Hora=@Hora WHERE IdSessao=@IdSessao", con);
            cmd.Parameters.AddWithValue("@Data", sessao.Data);
            cmd.Parameters.AddWithValue("@Hora", sessao.Hora);
            cmd.Parameters.AddWithValue("@IdSessao", sessao.IdSessao);
            cmd.ExecuteNonQuery();
        }

        public void ExcluirSessao(int idSessao)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("DELETE FROM Sessoes WHERE IdSessao=@IdSessao", con);
            cmd.Parameters.AddWithValue("@IdSessao", idSessao);
            cmd.ExecuteNonQuery();
        }
    }
}