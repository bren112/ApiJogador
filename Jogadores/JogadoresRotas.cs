using ApiCrud.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiCrud.Jogadores
{
    public static class JogadoresRotas
    {
        public static void AddRotasJOgadores(this WebApplication app)
        {
            var rotasJogadores = app.MapGroup("jogadores");

            //Criar Jogadores
            rotasJogadores.MapPost("", async (AddJogadorRequest request, AppDbContext context) =>
            {

                var jaExiste = await context.Jogadores.AnyAsync(jogador => jogador.Nome == request.Nome);
                if (jaExiste) return Results.Conflict("Ja existe");

                // ORM > Esse bloco representa um INSERT... 
                var novoJogador = new Jogador(request.Nome);
                await context.Jogadores.AddAsync(novoJogador); // Adiciona o novo jogador ao contexto
                await context.SaveChangesAsync(); // Salva as alterações no banco de dados

                return Results.Ok(novoJogador);
            });

        }

       
    }
}
