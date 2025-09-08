using System.Runtime.InteropServices;

String Begin;
    Console.WriteLine("Hi, are you ready to dive into this story? If you are, insert your name down below.");
    Begin = Console.ReadLine();
{
    Console.WriteLine($"Hi {Begin}, you're next to your house and ready to go to school. What do you do?");
        Console.WriteLine("Option A: Go to school");
        Console.WriteLine("Option B: Stay beside your house for no goddamn reason");
        Console.WriteLine("Option C: Look around");
        Console.WriteLine("Option D: Use the strange console that's on your forearm");
        Console.WriteLine("Option E: Just dont go to school and play games");
}
    String Answer;
    Answer = Console.ReadLine();

if (Answer == "A")
{
    Console.WriteLine("While heading to school, you get the option to choose between the bus or the train.");
        String AnswerSchool;
        AnswerSchool = Console.ReadLine();
        Console.WriteLine("Option A: Bus");
        Console.WriteLine("Option B: Train");
            if (AnswerSchool == "A")
            {
                Console.WriteLine("You got to school just in time. Something tells you that you would've been late if you'd taken the bus.");
            }

            else if (AnswerSchool == "B")
            {
                Console.WriteLine("Of course, you got there late because the bus is always late. Those who take the bus daily know the feeling.");
            }

            else
            {
                Console.WriteLine("You decided not to choose either and instead walked to school. It took a few hours, and of course, you were late.");
            }
}

else if (Answer == "B")
{
    Console.WriteLine("You decided to be special and stay but you remember actions has consequences and oh consequences did you get"); //instal lose: Bad ending
}



else if (Answer == "C")
{
    Console.WriteLine("You see a cat named Cirry. What do you do?");
    String AnswerCat;
    AnswerCat = Console.ReadLine();
    Console.WriteLine("Option A: You pet CAT");
    Console.WriteLine("Option B: You pet CAT");
    if (AnswerCat == "A")
    {
        Console.WriteLine("You pet the cat and received a blessing from the Cat God. You can now talk to cats!");
    }

    else if (AnswerCat == "B")
    {
        Console.WriteLine("You pet the cat and received a blessing from the Cat God. You can now talk to cats!");
    }

    else
    {
        Console.WriteLine("You ignored the cat named cirry, cat was cute but you desided to man up and still pet the cat named cirry");
    }
}

else if (Answer == "D")
{
    Console.WriteLine("The console on your forearm has arrows pointing in every direction. What order do you press them in?");
            String AnswerHell;
            AnswerHell = Console.ReadLine();
            Console.WriteLine("Option A: UP, Right, Down, Down, Down");
            Console.WriteLine("Option B: UP, Down, Right, Left, UP");
            Console.WriteLine("Option C: You just decided to press randomly");
            if (AnswerHell == "A")
            {
                Console.WriteLine("The panel says you've activated a 500kg bomb at your destination. You're done for.");
            }
            if (AnswerHell == "B")
            {
                Console.WriteLine("You just called for reinforcement apperently and a pod came down from the sky, after a few seconds a man walks out on you with a bunch of weapons and gear");
            }
            if (AnswerHell == "C")
            {
                Console.WriteLine("You pressed the arrows randomly and console said that a hellbomb is being sent to you're location, you dont know what it is untill it started counting down");
            }
            else
            {
                Console.WriteLine("You did nothing and threw the console away. Afterward, you stood there wondering how it even appeared on your forearm.");
            }
}

else if (Answer == "E")
{
    Console.WriteLine("Your at home and want to play games, you turn on your pc and chose one of these games");
        string AnswerGame;
        AnswerGame = Console.ReadLine();
        Console.WriteLine("Option A:You play Helldivers");
        Console.WriteLine("Option B:You play a any competitive game");
        Console.WriteLine("Option C:You play any indie game");
            if (AnswerGame == "A")
            {
                Console.WriteLine("You played Helldivers while you were sipping on some Liber-tea and spread democracy");
            }

            else if (AnswerGame == "B")
            {
                Console.WriteLine("You played any competitive game and enjoyed it until you made a singel mistake and one of your teamates screamed slurs at you for being a human and made a mistake");
            }

            else if (AnswerGame == "C")
            {
                Console.WriteLine("You played a singel player indie game and the story was absoluty fenomenal so you slept well because of the game");
            }

            else
            {
                Console.WriteLine("You played NOTHING and sat there for the whole day");
            }
}

else
{
    Console.WriteLine("You decided to be different and chose none of the options. You lose.");
}
