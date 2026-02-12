/*
 * Castle Game 2026
 * Jair Silva Bastida, 1/29/2026
 * Description: A text-based Game
 */


//using directives
//there are a few reasons these are helpful
//one is that they allow us to skip using a fully qualified name
//i.e., instead of namespace.class.property or namespace.class.method
//we can just type class.property or class.method

//with the static using directive we can just type property or method
using static System.Console;

namespace CastleGame2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //World world = new World();
            //world.SetUpWorld();
            GameEngine gameEngine = new GameEngine();
            gameEngine.Castles.Add(new Castle()); //take out after adding multiple worlds
            gameEngine.SetUpWorld();
        }
    }
}
