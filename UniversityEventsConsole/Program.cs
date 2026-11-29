using UniversityEventsConsole;

var logger = new EventLogger("events-log.txt");
var eventService = new EventService(logger);

while (true)
{
    Console.WriteLine("\n=== UNIVERSITET TEDBIRLERI ===");
    Console.WriteLine("1. Yeni tedbir elave et");
    Console.WriteLine("2. Butun tedbirleri goster");
    Console.WriteLine("3. ID-ye gore tedbiri tap");
    Console.WriteLine("0. Cixis");
    Console.Write("Seciminiz: ");

    string? choice = Console.ReadLine();

    if (choice == "0")
    {
        break;
    }

    string currentOperation = "Unknown Operation";

    try
    {
        switch (choice)
        {
            case "1":
                currentOperation = "Add Event";
                Console.Write("Tedbirin adi: ");
                string name = Console.ReadLine() ?? string.Empty;

                Console.Write("Tarix (yyyy-MM-dd): ");
                string dateInput = Console.ReadLine() ?? string.Empty;
                if (!DateTime.TryParse(dateInput, out DateTime eventDate))
                {
                    throw new InvalidEventException("Tarix formati duzgun deyil.");
                }

                Console.Write("Maksimum istirakci sayi: ");
                string maxInput = Console.ReadLine() ?? string.Empty;
                if (!int.TryParse(maxInput, out int maxParticipants))
                {
                    throw new InvalidEventException("Istirakci sayi tam eded olmalidir.");
                }

                var created = eventService.AddEvent(name, eventDate, maxParticipants);
                Console.WriteLine($"Tedbir elave olundu. ID: {created.Id}, Ad: {created.Name}");
                logger.Log(currentOperation, "Success");
                break;

            case "2":
                currentOperation = "List Events";
                var allEvents = eventService.GetAllEvents();
                if (allEvents.Count == 0)
                {
                    Console.WriteLine("Hec bir tedbir yoxdur.");
                }
                else
                {
                    foreach (var ev in allEvents)
                    {
                        Console.WriteLine($"ID: {ev.Id} | Ad: {ev.Name} | Tarix: {ev.EventDate:yyyy-MM-dd} | Limit: {ev.MaxParticipants}");
                    }
                }
                logger.Log(currentOperation, "Success");
                break;

            case "3":
                currentOperation = "Find Event";
                Console.Write("Axtarilan ID: ");
                string idInput = Console.ReadLine() ?? string.Empty;

                if (!int.TryParse(idInput, out int id))
                {
                    throw new FormatException("ID evezine reqem daxil edilmeyib.");
                }

                var found = eventService.GetEventById(id);
                Console.WriteLine($"Tapildi -> ID: {found.Id} | Ad: {found.Name} | Tarix: {found.EventDate:yyyy-MM-dd} | Limit: {found.MaxParticipants}");
                logger.Log(currentOperation, "Success");
                break;

            default:
                currentOperation = "Menu Selection";
                Console.WriteLine("Yanlis secim.");
                logger.Log(currentOperation, "Error", "Invalid menu option");
                break;
        }
    }
    catch (InvalidEventException ex)
    {
        Console.WriteLine($"Xeta: {ex.Message}");
        logger.Log(currentOperation, "Error", ex.Message);
    }
    catch (KeyNotFoundException ex)
    {
        Console.WriteLine($"Xeta: {ex.Message}");
        logger.Log(currentOperation, "Error", ex.Message);
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Daxiletme xetasi: {ex.Message}");
        logger.Log(currentOperation, "Error", ex.Message);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Gozlenilmeyen xeta: {ex.Message}");
        logger.Log(currentOperation, "Error", ex.Message);
    }
    finally
    {
        Console.WriteLine("[Emeliyyat yekunlasdi]");
    }
}