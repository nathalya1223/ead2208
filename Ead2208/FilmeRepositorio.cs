namespace Ead2208
{
    public class FilmeRepositorio
    {
        private readonly string connectionString = "Server=localhost;Database=CinemaDB;Trusted_Connection=True;";

        public void CadastrarFilme(Filme filme)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("INSERT INTO Filmes (Titulo, Genero, Ano) VALUES (@Titulo, @Genero, @Ano)", con);
            cmd.Parameters.AddWithValue("@Titulo", filme.Titulo);
            cmd.Parameters.AddWithValue("@Genero", filme.Genero);
            cmd.Parameters.AddWithValue("@Ano", filme.Ano);
            cmd.ExecuteNonQuery();
        }

        public List<Filme> ListarFilmes()
        {
            var filmes = new List<Filme>();
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("SELECT * FROM Filmes", con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                filmes.Add(new Filme
                {
                    IdFilme = (int)reader["IdFilme"],
                    Titulo = reader["Titulo"].ToString(),
                    Genero = reader["Genero"].ToString(),
                    Ano = (int)reader["Ano"]
                });
            }
            return filmes;
        }

        public void AtualizarFilme(Filme filme)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("UPDATE Filmes SET Titulo=@Titulo, Genero=@Genero, Ano=@Ano WHERE IdFilme=@IdFilme", con);
            cmd.Parameters.AddWithValue("@Titulo", filme.Titulo);
            cmd.Parameters.AddWithValue("@Genero", filme.Genero);
            cmd.Parameters.AddWithValue("@Ano", filme.Ano);
            cmd.Parameters.AddWithValue("@IdFilme", filme.IdFilme);
            cmd.ExecuteNonQuery();
        }

        public void ExcluirFilme(int idFilme)
        {
            using var con = new SqlConnection(connectionString);
            con.Open();
            var cmd = new SqlCommand("DELETE FROM Filmes WHERE IdFilme=@IdFilme", con);
            cmd.Parameters.AddWithValue("@IdFilme", idFilme);
            cmd.ExecuteNonQuery();
        }
    }
}