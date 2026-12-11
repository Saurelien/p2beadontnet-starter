using Spectre.Console;
namespace p2beadontnet_starter;
using p2beadontnet_starter.Utils;

public sealed class BudgetApplication
{
    private readonly CsvExpenseRepository repository;

    public BudgetApplication(CsvExpenseRepository repository)
    {
        this.repository = repository;
    }

    public void Run()
    {
        var expenses = repository.Load();
        Console.WriteLine("=== Emma Budget ===");
        Console.WriteLine($"{expenses.Count} dépense(s) chargée(s).\n");

        var running = true;
        while (running)
        {
            DisplayMenu();
            switch (Input.ReadMenuChoice())
            {
                case 1:
                    DisplayHistory(expenses);
                    break;
                case 2:
                    AddExpense(expenses);
                    break;
                case 3:
                    DisplayBasicStatistics(expenses);
                    break;
                case 4:
                    DisplayFullStatistics(expenses);
                    break;
                case 5:
                    //TODO
                    // Fonctionnalité qui prend en compte les dépenses total d'un mois et si concorde avec les 2 autres mois en faire une moyenne par rapport au salaire si la posibilitée d'un emprunt pour achat voiture
                    Console.WriteLine("Simulation voiture : à implémenter par l'étudiant.");
                    DisplayCarBuySimulation(expenses);
                    break;
                case 6:
                    Console.WriteLine("Simulation prêt immobilier : à implémenter par l'étudiant.");
                    //DisplayRealEstateLoan(expenses);
                    break;
                case 0:
                    running = false;
                    break;
                default:
                    Console.WriteLine("Choix inconnu.");
                    break;
            }

            Console.WriteLine();
        }

        Console.WriteLine("À bientôt.");
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("1. Afficher l'historique");
        Console.WriteLine("2. Ajouter une dépense");
        Console.WriteLine("3. Statistiques de base");
        Console.WriteLine("4. Statistiques complètes avec resumé");
        Console.WriteLine("5. Simulation achat d'une voiture (à implémenter)");
        Console.WriteLine("6. Simulation prêt immobilier (à implémenter)");
        Console.WriteLine("0. Quitter");
    }

    private static void DisplayHistory(IReadOnlyCollection<Expense> expenses)
    {
        if (expenses.Count == 0)
        {
            Console.WriteLine("Aucune dépense enregistrée.");
            return;
        }

        foreach (var expense in expenses.OrderByDescending(expense => expense.Date))
        {
            Console.WriteLine($"{expense.Date:dd/MM/yyyy} | {expense.Category,-12} | {expense.Description,-30} | {expense.Amount,10:0.00} €");
        }
    }

    private void AddExpense(List<Expense> expenses)
    {
        var expense = new Expense
        {
            Date = ReadDate(),
            Category = Input.ReadRequired("Catégorie : "),
            Description = Input.ReadRequired("Description : "),
            Amount = Input.ReadDecimal("Montant : ")
        };

        repository.Add(expense);
        expenses.Add(expense);
        Console.WriteLine("Dépense enregistrée.");
    }

    private static DateOnly ReadDate()
    {
        while (true)
        {
            Console.Write("Date (dd/MM/yyyy) : ");
            if (DateOnly.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", out var date))
            {
                return date;
            }

            Console.WriteLine("Saisissez une date valide au format dd/MM/yyyy.");
        }
    }

    private static void DisplayBasicStatistics(IReadOnlyCollection<Expense> expenses)
    {
        if (expenses.Count == 0)
        {
            Console.WriteLine("Aucune statistique disponible.");
            return;
        }

        Console.WriteLine($"Nombre de dépenses : {expenses.Count}");
        Console.WriteLine($"Période : {expenses.Min(expense => expense.Date):dd/MM/yyyy} - {expenses.Max(expense => expense.Date):dd/MM/yyyy}");
        Console.WriteLine("Les statistiques détaillées sont à implémenter dans le cadre de l'exercice.");
    }
    private static void DisplayFullStatistics(IReadOnlyCollection<Expense> expenses)
    {
        if (expenses.Count == 0)
        {
            AnsiConsole.MarkupLine("[bold yellow]Aucune statistique disponible : aucune dépense.[/]");
            return;
        }

        // appel class utils contenant le total des dépenses 
        // appel class utils contenant les mois
        decimal total = Statistiques.CalculerTotal(expenses);
        int nombreMois = Statistiques.CompterMois(expenses);
        Dictionary<string, decimal> totauxParCategorie = Statistiques.CalculerTotalParCategorie(expenses);
        
        Table tableau = CreerTableauStatistiques();

        foreach (var categorie in totauxParCategorie.Keys)
        {
            decimal totalCategorie = totauxParCategorie[categorie];
            decimal moyenne = Statistiques.CalculerMoyenneMensuelle(totalCategorie, nombreMois);

            tableau.AddRow(
                $"[bold cyan]{Markup.Escape(categorie)}[/]",
                $"[bold green]{totalCategorie:0.00} €[/]",
                $"[bold teal]{moyenne:0.00} €[/]");
        }
        
        decimal moyenneGlobale = Statistiques.CalculerMoyenneMensuelle(total, nombreMois);

        tableau.AddRow(
            "[bold cyan]Total[/]",
            $"[bold green]{total:0.00} €[/]",
            $"[bold teal]{moyenneGlobale:0.00} €[/]");
        
        AnsiConsole.Write(new Panel(CreerTableauResume(total, nombreMois, moyenneGlobale))
            .Header("[bold yellow] Résumé [/]", Justify.Center)
            .Border(BoxBorder.Double));

        AnsiConsole.Write(new Panel(tableau)
            .Header("[bold yellow] Statistiques par catégorie [/]", Justify.Center)
            .Border(BoxBorder.Double));
    }
    
    private static Table CreerTableauStatistiques()
    {
        var tableau = new Table()
            .Border(TableBorder.Rounded);

        tableau.AddColumn("[bold blue]Catégorie[/]");
        tableau.AddColumn("[bold blue]Total dépensé[/]");
        tableau.AddColumn("[bold blue]Moyenne dépensée / mois[/]");

        return tableau;
    }
    private static Table CreerTableauResume(decimal total, int nombreMois, decimal moyenneGlobale)
    {
        var tableau = new Table()
            .Border(TableBorder.Rounded);

        tableau.AddColumn("[bold blue]Indicateur[/]");
        tableau.AddColumn("[bold blue]Valeur[/]");
        
        tableau.AddRow("[bold cyan]Nombre de mois couverts[/]", $"[bold green]{nombreMois}[/]");
        tableau.AddRow("[bold cyan]Total des dépenses[/]", $"[bold green]{total:0.00} €[/]");
        tableau.AddRow("[bold cyan]Moyenne mensuelle globale[/]", $"[bold green]{moyenneGlobale:0.00} €[/]");

        return tableau;
    }
    private static void DisplayCarBuySimulation(IReadOnlyCollection<Expense> expenses)
    {
        if (expenses.Count == 0)
        {
            AnsiConsole.MarkupLine("[bold yellow]Simulation impossible : aucune dépense dans l'historique.[/]");
            return;
        }
        
        decimal revenu = Input.ReadDecimal("Revenu net mensuel : ");
        while (revenu <= 0)
        {
            AnsiConsole.MarkupLine("[red]Le revenu doit être supérieur à 0.[/]");
            revenu = Input.ReadDecimal("Revenu net mensuel : ");
        }

        decimal prixVoiture = Input.ReadDecimal("Prix de la voiture : ");
        while (prixVoiture <= 0)
        {
            AnsiConsole.MarkupLine("[red]Le prix doit être supérieur à 0.[/]");
            prixVoiture = Input.ReadDecimal("Prix de la voiture : ");
        }
        
        decimal total = Statistiques.CalculerTotal(expenses);
        int nombreMois = Statistiques.CompterMois(expenses);
        decimal moyenneGlobale = Statistiques.CalculerMoyenneMensuelle(total, nombreMois);
        decimal epargneMensuelle = Simulation.CalculerEpargneMensuelle(revenu, moyenneGlobale);
        
        if (epargneMensuelle <= 0)
        {
            AnsiConsole.MarkupLine($"[bold red]Projet non finançable : vos dépenses moyennes ({moyenneGlobale:0.00} €) sont supérieures ou égales à votre revenu ({revenu:0.00} €).[/]");
            return;
        }

        int moisNecessaires = Simulation.CalculerMoisNecessaires(prixVoiture, epargneMensuelle);
        
        var tableau = new Table()
            .Border(TableBorder.Rounded);

        tableau.AddColumn("[bold blue]Indicateur[/]");
        tableau.AddColumn("[bold blue]Valeur[/]");

        tableau.AddRow("[bold cyan]Revenu net mensuel[/]", $"[bold green]{revenu:0.00} €[/]");
        tableau.AddRow("[bold cyan]Dépenses moyennes / mois[/]", $"[bold green]{moyenneGlobale:0.00} €[/]");
        tableau.AddRow("[bold cyan]Épargne mensuelle disponible[/]", $"[bold green]{epargneMensuelle:0.00} €[/]");
        tableau.AddRow("[bold cyan]Prix de la voiture[/]", $"[bold green]{prixVoiture:0.00} €[/]");
        tableau.AddRow("[bold cyan]Mois nécessaires[/]", $"[bold underline magenta]{moisNecessaires} mois[/]");

        AnsiConsole.Write(new Panel(tableau)
            .Header("[bold yellow] Simulation achat d'une voiture [/]", Justify.Center)
            .Border(BoxBorder.Double));
    }
}



