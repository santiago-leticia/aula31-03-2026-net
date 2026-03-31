using CollectionsAndExceptions.Entities;
using CollectionsAndExceptions.Exception;
using System.Collections;
using System.Security.Cryptography.X509Certificates;

namespace CollectionsAndExceptions
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hellor World");
            /*
            string nome = "Mauricio";
            List<string> list = new List<string>();
            list.Add(nome);

            List<int> list2 = new List<int>();
            list2.Add(1);
            list2.Remove(1);

            ArrayList nomeArry = new ArrayList();
            //esse aqui nao precisa confimar o tipo dela pode mandar tanto string ou int
            nomeArry.Add(nome);
            nomeArry.Add(20);

            //Dictionary
            //Como o java vai pedir duas informacoes como chave e valor
            Dictionary<string, int> dict = new Dictionary<string, int>();
            //exemplo a string é a chave e int é valor
            dict.Add("Leticia", 1512151512);
            */

            //coida acontecer no seu sistema que pode acontecer caso de erros ou ter que mudar
            //como podemos ver isso nao dar certo vai dar erro por isso precisamos utilizar o try e cath
            /*
            try
            {

            }
            catch (Exception ex)
            {
                throw;
                //esse vai retornar os erros
            }
            finally //se der certo ou errado vai dar esse resultado dentro do banco de dados
            {

            }
            */

            //Avaliacao 
            //Exception

           var frota = new Services.FrotaService();

            frota.CadastrarCarro(new Carro("ABC-1234", "T"));

            Console.WriteLine("--- Sistema de alguel de carro");

            try
            {
                Console.WriteLine("Tentando alugar o Corolla");
                frota.AlugarCarro("ABC-1234");
                Console.WriteLine("Aluguel confimado com sucesso");


                Console.WriteLine("Tentando alugar um carro que nao exite na frota");
                frota.AlugarCarro("AAASDA");
            }
            catch (AluguelException ex)
            {
                Console.WriteLine($"Aviso: {ex.Message}");
            }
            catch (VeiculoNaoEncontradoException ex)
            {
                Console.WriteLine($"Erro de Busca: {ex.Message}");
            }
            catch (System.Exception ex) 
            {
                Console.WriteLine(ex);
            }

            Console.WriteLine("Fim do sistema");

        }
    }
    //quando querer colocar um carro, mas caso se um carro for validado vai passar por isso

}