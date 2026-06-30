namespace ApiCrud.Jogadores
{
    public class Jogador
    {
        public Guid Id { get; init; }
        public string Nome { get; private set; }
        public bool Lesionado { get; private set; }

        //Constructor
        public Jogador(string nome)
        {
            Nome = nome;
            Id = Guid.NewGuid();
            Lesionado = false;
        }
    }
}
