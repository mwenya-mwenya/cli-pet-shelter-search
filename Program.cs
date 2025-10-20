// the ourAnimals array will store the following: 
using System.Runtime.CompilerServices;

string animalSpecies = "";
string animalID = "";
string animalAge = "";
string animalPhysicalDescription = "";
string animalPersonalityDescription = "";
string animalNickname = "";

// variables that support data entry
int maxPets = 8;
string? readResult;
string menuSelection = "";

// array used to store runtime data, there is no persisted data
string[,] ourAnimals = new string[maxPets, 6];

// TODO: Convert the if-elseif-else construct to a switch statement

// create some initial ourAnimals array entries
for (int i = 0; i < maxPets; i++)
{
    switch (i)
    {
        case 0:
            animalSpecies = "dog";
            animalID = "d1";
            animalAge = "2";
            animalPhysicalDescription = "medium sized cream colored female golden retriever weighing about 65 pounds. housebroken.";
            animalPersonalityDescription = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
            animalNickname = "lola";
            break;

        case 1:
            animalSpecies = "dog";
            animalID = "d2";
            animalAge = "9";
            animalPhysicalDescription = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.";
            animalPersonalityDescription = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
            animalNickname = "loki";
            break;

        case 2:
            animalSpecies = "cat";
            animalID = "c3";
            animalAge = "1";
            animalPhysicalDescription = "small white female weighing about 8 pounds. litter box trained.";
            animalPersonalityDescription = "friendly";
            animalNickname = "Puss";
            break;

        case 3:
            animalSpecies = "cat";
            animalID = "c4";
            animalAge = "?";
            animalPhysicalDescription = "";
            animalPersonalityDescription = "";
            animalNickname = "";
            break;
        case 4:
            animalSpecies = "";
            animalID = "123";
            animalAge = "";
            animalPhysicalDescription = "";
            animalPersonalityDescription = "";
            animalNickname = "";
            break;

        default:
            animalSpecies = "";
            animalID = "";
            animalAge = "";
            animalPhysicalDescription = "";
            animalPersonalityDescription = "";
            animalNickname = "";
            break;
    }

    ourAnimals[i, 0] = string.IsNullOrWhiteSpace(animalID) ? "" : "ID #: " + animalID;
    ourAnimals[i, 1] = string.IsNullOrWhiteSpace(animalSpecies) ? "" : "Species : " + animalSpecies;
    ourAnimals[i, 2] = string.IsNullOrWhiteSpace(animalAge) ? "" : "Age : " + animalAge;
    ourAnimals[i, 3] = string.IsNullOrWhiteSpace(animalNickname) ? "" : "Nickname : " + animalNickname;
    ourAnimals[i, 4] = string.IsNullOrWhiteSpace(animalPhysicalDescription) ? "" : "Physical description : " + animalPhysicalDescription;
    ourAnimals[i, 5] = string.IsNullOrWhiteSpace(animalPersonalityDescription) ? "" : "Personality : " + animalPersonalityDescription;

}

// display the top-level menu options

Console.Clear();

do
{
    Console.WriteLine("Welcome to the Contoso PetFriends app. Your main menu options are:");
    Console.WriteLine(" 1. List all of our current pet information");
    Console.WriteLine(" 2. Add a new animal friend to the ourAnimals array");
    Console.WriteLine(" 3. Ensure animal ages and physical descriptions are complete");
    Console.WriteLine(" 4. Ensure animal nicknames and personality descriptions are complete");
    Console.WriteLine(" 5. Edit an animal’s age");
    Console.WriteLine(" 6. Edit an animal’s personality description");
    Console.WriteLine(" 7. Display all cats with a specified characteristic");
    Console.WriteLine(" 8. Display all dogs with a specified characteristic");
    Console.WriteLine();
    Console.WriteLine("Enter your selection number (or type Exit to exit the program)");

    readResult = Console.ReadLine();

    if (!string.IsNullOrEmpty(readResult))
    {
        readResult = readResult.ToLower();
        readResult = readResult.Trim();
    }
} while (readResult == null);

menuSelection = readResult;

Console.WriteLine($"You selected menu option {menuSelection}.");
Console.WriteLine("Press the Enter key to continue");
// pause code execution
readResult = Console.ReadLine();

switch (menuSelection)
{
    case "1":
        for (int i = 0; i < 3; i++)
        {
            for (int x = 0; x < 6; x++)
            {
                Console.WriteLine(ourAnimals[i, x]);
            }
        }
        ;
        break;
    case "2":
        Console.WriteLine("Please end animal species");
        animalSpecies = Console.ReadLine();

        int numberID;
        do
        {
            Console.WriteLine("Please enter a valid number");
            Console.WriteLine("Please end animal ID");
            animalID = Console.ReadLine();
        } while (!int.TryParse(animalID, out numberID));

        int numberAge;
        do
        {
            Console.WriteLine("Please enter a valid number");
            Console.WriteLine("Please end animal age");
            animalAge = Console.ReadLine();

        } while (!int.TryParse(animalAge, out numberAge));


        Console.WriteLine("Please end animal physical description");
        animalPhysicalDescription = Console.ReadLine();

        Console.WriteLine("Please end animal personality description");
        animalPersonalityDescription = Console.ReadLine();

        Console.WriteLine("Please end animal nickname");
        animalNickname = Console.ReadLine();

        for (int i = 0; i < ourAnimals.GetLength(0); i++)
        {
            int emptyCounter = 0;
            bool emptyFound = false;
            for (int j = 0; j < ourAnimals.GetLength(1); j++)
            {

                if (string.IsNullOrWhiteSpace(ourAnimals[i, j]))
                {
                    emptyCounter++;
                }

                if (emptyCounter > 5)
                {
                    ourAnimals[i, 0] = "ID #: " + animalID;
                    ourAnimals[i, 1] = "Species: " + animalSpecies;
                    ourAnimals[i, 2] = "Age: " + animalAge;
                    ourAnimals[i, 3] = "Nickname: " + animalNickname;
                    ourAnimals[i, 4] = "Physical description: " + animalPhysicalDescription;
                    ourAnimals[i, 5] = "Personality: " + animalPersonalityDescription;
                    emptyFound = true;
                    break;
                }
            }

            if (emptyFound == true)
            {
                Console.WriteLine($"********New Entry Added at Row: {i}********");
                Console.WriteLine(ourAnimals[i, 0]);
                Console.WriteLine(ourAnimals[i, 1]);
                Console.WriteLine(ourAnimals[i, 2]);
                Console.WriteLine(ourAnimals[i, 3]);
                Console.WriteLine(ourAnimals[i, 4]);
                Console.WriteLine(ourAnimals[i, 5]);
                break;
            }
        }
        break;

    case "3":
        bool incompleteAgeNameFound = false;
        for (int i = 0; i < ourAnimals.GetLength(0); i++)
        {
            if (string.IsNullOrEmpty(ourAnimals[i, 2]))
            {
                Console.WriteLine($"{(string.IsNullOrEmpty(ourAnimals[i, 0]) ? $"Row {i} ID and" : ourAnimals[i, 0]) + " Age is incomplete"}");
                incompleteAgeNameFound = true;
            }
            if (string.IsNullOrEmpty(ourAnimals[i, 4]))
            {
                Console.WriteLine($"{(string.IsNullOrEmpty(ourAnimals[i, 0]) ? $"Row {i} ID and" : ourAnimals[i, 0]) + " Physical Description is incomplete"}");
                incompleteAgeNameFound = true;
                Console.WriteLine("---------------------------------------------------------");
            }

        }
        ;
        if (incompleteAgeNameFound == false)
        {
            Console.WriteLine("All Age and Physical Description entries complete");
        }
        ;
        break;
    case "4":
        bool incompleteNickNamePersonalityFound = false;
        for (int i = 0; i < ourAnimals.GetLength(0); i++)
        {
            if (string.IsNullOrEmpty(ourAnimals[i, 3]))
            {
                Console.WriteLine($"{(string.IsNullOrEmpty(ourAnimals[i, 0]) ? $"Row {i} ID and" : ourAnimals[i, 0]) + " Nickname is incomplete"}");
                incompleteNickNamePersonalityFound = true;
            }
            if (string.IsNullOrEmpty(ourAnimals[i, 5]))
            {
                Console.WriteLine($"{(string.IsNullOrEmpty(ourAnimals[i, 0]) ? $"Row {i} ID and" : ourAnimals[i, 0]) + " Personality Description is incomplete"}");
                incompleteNickNamePersonalityFound = true;
                Console.WriteLine("---------------------------------------------------------");
            }

        }
        ;
        if (incompleteNickNamePersonalityFound == false)
        {
            Console.WriteLine("All Age and Physical Description entries complete");
        }
        ;
        break;

    case "5":
        Console.WriteLine("Select the Dog Id you want to change the age");

        for (int i = 0; i < ourAnimals.GetLength(1); i++)
        {
            Console.WriteLine($"{(string.IsNullOrEmpty(ourAnimals[i, 3]) ? "No nickname" : ourAnimals[i, 3])}, {(string.IsNullOrEmpty(ourAnimals[i, 0]) ? $"No ID use Row {i}" : ourAnimals[i, 0])}");
        }
        ;
        string changeID;
        int changeRow = 0;

        Console.WriteLine("Enter either ID or Row number");
        string userInput = Console.ReadLine();

        Console.WriteLine("Did you enter an ID - Y for yes and N for no");
        string userResponseID = Console.ReadLine();

        if (userResponseID.ToLower().Trim() == "y")
        {
            changeID = userInput;
            changeID.Trim().ToLower();
            changeID = "id #: " + changeID;

            for (int i = 0; i < ourAnimals.GetLength(0); i++)
            {
                if (ourAnimals[i, 0].Trim().ToLower() == changeID)
                {
                    changeRow = i;
                    Console.WriteLine($"You have selected {changeID} - Row: {changeRow}");
                    break;
                }
            }

        }


        string userResponseRow;
        if (userResponseID.ToLower().Trim() != "y")
        {
            Console.WriteLine("Did you enter a Row - Y for yes and N for no");
            userResponseRow = Console.ReadLine();


            if (userResponseRow.ToLower().Trim() == "y")
            {
                bool checkRowInput = int.TryParse(userInput, out changeRow);

                while (!checkRowInput)
                {
                    Console.WriteLine("Please enter valid row number");
                    userInput = Console.ReadLine();
                    checkRowInput = int.TryParse(userInput, out changeRow);
                }
            }
        }

        Console.WriteLine($"Please enter new age for row: {changeRow}");
        string previousAge = ourAnimals[changeRow, 3];
        string newAnimalAgeInput = Console.ReadLine();
        int newAnimalAge;
        while (!int.TryParse(newAnimalAgeInput, out newAnimalAge))
        {
            Console.WriteLine("Please enter a valid age");
            newAnimalAgeInput = Console.ReadLine();
        }

        ourAnimals[changeRow, 2] = newAnimalAgeInput;
        Console.WriteLine($"***Age Updated - Previous age was {previousAge}***");

        string updatedRow = "";

        for (int b = 0; b < ourAnimals.GetLength(1); b++)
        {
            string cell = string.IsNullOrWhiteSpace(ourAnimals[changeRow, b])
                ? "Not Populated"
                : ourAnimals[changeRow, b];

            updatedRow += $"{cell}\t";
        }

        Console.WriteLine("ID\t\tSpecies\t\tAge\tNickname\tDescription\tPersonality");
        Console.WriteLine(updatedRow);
        break;

    case "6":
        Console.WriteLine("Select the Dog Id you want to change the personality");

        for (int i = 0; i < ourAnimals.GetLength(1); i++)
        {
            Console.WriteLine($"{(string.IsNullOrEmpty(ourAnimals[i, 3]) ? "No nickname" : ourAnimals[i, 3])}, {(string.IsNullOrEmpty(ourAnimals[i, 0]) ? $"No ID use Row {i}" : ourAnimals[i, 0])}");
        }
        ;
        string changePersonalityID;
        int changePersonalityRow = 0;

        Console.WriteLine("Enter either ID or Row number");
        string PersonalityUserInput = Console.ReadLine();

        Console.WriteLine("Did you enter an ID - Y for yes and N for no");
        string userPersonalityResponseID = Console.ReadLine();

        if (userPersonalityResponseID.ToLower().Trim() == "y")
        {
            changePersonalityID = PersonalityUserInput;
            changePersonalityID.Trim().ToLower();
            changePersonalityID = "id #: " + changePersonalityID;

            for (int i = 0; i < ourAnimals.GetLength(0); i++)
            {
                if (ourAnimals[i, 0].Trim().ToLower() == changePersonalityID)
                {
                    changePersonalityRow = i;
                    Console.WriteLine($"You have selected {changePersonalityID} - Row: {changePersonalityRow}");
                    break;
                }
            }

        }

        string userPersonalityResponseRow;
        if (userPersonalityResponseID.ToLower().Trim() != "y")
        {
            Console.WriteLine("Did you enter a Row - Y for yes and N for no");
            userPersonalityResponseRow = Console.ReadLine();


            if (userPersonalityResponseRow.ToLower().Trim() == "y")
            {
                bool checkRowInput = int.TryParse(PersonalityUserInput, out changePersonalityRow);

                while (!checkRowInput)
                {
                    Console.WriteLine("Please enter valid row number");
                    PersonalityUserInput = Console.ReadLine();
                    checkRowInput = int.TryParse(PersonalityUserInput, out changePersonalityRow);
                }
            }
        }

        Console.WriteLine($"Please enter new Personality for row: {changePersonalityRow}");
        string previousPersonality = ourAnimals[changePersonalityRow, 5];
        string newAnimalPersonalityInput = Console.ReadLine();

        ourAnimals[changePersonalityRow, 5] = newAnimalPersonalityInput;
        Console.WriteLine($"***Personilty Updated - Previous personality was {previousPersonality}***");

        string updatedPersonalityRow = "";

        for (int b = 0; b < ourAnimals.GetLength(1); b++)
        {
            string cell = string.IsNullOrWhiteSpace(ourAnimals[changePersonalityRow, b])
                ? "Not Populated"
                : ourAnimals[changePersonalityRow, b];

            updatedPersonalityRow += $"{cell}\t";
        }

        Console.WriteLine("ID\t\tSpecies\t\tAge\tNickname\tDescription\tPersonality");
        Console.WriteLine(updatedPersonalityRow);
        break;

    case "7":
    case "8":
        Console.WriteLine("Please select the species you want seaech D for dog and C for cat");
        string userSearchInput = Console.ReadLine().Trim().ToLower();

        while (userSearchInput != "d" && userSearchInput != "c")
        {
            userSearchInput = Console.ReadLine().Trim().ToLower();
        }

        string searchString = "";
        if (userSearchInput == "d")
        {
            searchString = "dog";
        }
        else if (userSearchInput == "c")
        {
            searchString = "cat";
        }

        Console.WriteLine("Please enter keywords separated by commas you want to search for e.g brown,friendly,pitbull ");
        string searchFilters = Console.ReadLine();
        string[] searchFilterArray = searchFilters
                .Split(",")
                .Select(s => s.Trim())
                .ToArray();
        bool matchesFound = false;
        for (int i = 0; i < ourAnimals.GetLength(0); i++)
        {
            if (ourAnimals[i, 1] == $"Species : {searchString}")
            {
                for (int j = 0; j < ourAnimals.GetLength(1); j++)
                {
                    foreach (var searchKey in searchFilterArray)
                    {
                        if (ourAnimals[i, j].Contains(searchKey.ToLower()))
                        {
                            matchesFound = true;
                            for (int x = 0; x < ourAnimals.GetLength(1); x++)
                            {
                                Console.WriteLine($"{ourAnimals[i, x]}");
                            }
                            Console.WriteLine("---------------------------------------------");
                        }
                    }
                }
            }
        }
        if (!matchesFound)
        {
            Console.WriteLine("No matches found");
        }

        break;
    default:
        Console.WriteLine("Please enter a valid entry");
        break;

}

