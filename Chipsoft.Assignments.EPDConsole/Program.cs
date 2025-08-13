using Chipsoft.Assignments.EDPConsole.Application.Business;
using Chipsoft.Assignments.EPDConsole.Consoles;
using Chipsoft.Assignments.EPDConsole.Infrastructure.DataAccess;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Chipsoft.Assignments.EPDConsole
{
    public class Program
    {
        private static IServiceProvider _serviceProvider;

        //Don't create EF migrations, use the reset db option
        //This deletes and recreates the db, this makes sure all tables exist

        private static async Task AddPatient()
        {
            await _serviceProvider.GetRequiredService<PatientConsole>().AddPatient();

            //return to show menu again.
        }

        private static async Task ShowAppointment()
        {
            await _serviceProvider.GetRequiredService<AppointmentConsole>().ShowAppointment();
        }

        private static async Task AddAppointment()
        {
            await _serviceProvider.GetRequiredService<AppointmentConsole>().AddAppointment();
        }

        private static async Task DeletePhysician()
        {
            await _serviceProvider.GetRequiredService<DoctorConsole>().DeletePhysician();
        }

        private static async Task AddPhysician()
        {
            await _serviceProvider.GetRequiredService<DoctorConsole>().AddPhysician();
        }

        private static async Task DeletePatient()
        {
            await _serviceProvider.GetRequiredService<PatientConsole>().DeletePatient();
        }

        private static void ResetDatabase()
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<EPDDbContext>();
            dbContext.Database.EnsureDeleted();
            dbContext.Database.EnsureCreated();
            Console.WriteLine("Database was reset.");
        }

        #region FreeCodeForAssignment

        static void Main(string[] args)
        {
            var services = new ServiceCollection();
            services.RegisterConsoleApplication();
            services.RegisterApplicationServices();
            services.RegisterDataAccess();

            _serviceProvider = services.BuildServiceProvider();

            while (ShowMenu())
            {
                //Continue
            }
        }

        public static bool ShowMenu()
        {
            Console.Clear();
            foreach (var line in File.ReadAllLines("logo.txt"))
            {
                Console.WriteLine(line);
            }

            Console.WriteLine("");
            Console.WriteLine("1 - Patient toevoegen");
            Console.WriteLine("2 - Patienten verwijderen");
            Console.WriteLine("3 - Arts toevoegen");
            Console.WriteLine("4 - Arts verwijderen");
            Console.WriteLine("5 - Afspraak toevoegen");
            Console.WriteLine("6 - Afspraken inzien");
            Console.WriteLine("7 - Sluiten");
            Console.WriteLine("8 - Reset db");

            if (int.TryParse(Console.ReadLine(), out int option))
            {
                switch (option)
                {
                    case 1:
                        AddPatient();
                        return true;
                    case 2:
                        DeletePatient();
                        return true;
                    case 3:
                        AddPhysician();
                        return true;
                    case 4:
                        DeletePhysician();
                        return true;
                    case 5:
                        AddAppointment();
                        return true;
                    case 6:
                        ShowAppointment();
                        return true;
                    case 7:
                        return false;
                    case 8:
                        ResetDatabase();
                        return true;
                    default:
                        return true;
                }
            }

            return true;
        }

        #endregion
    }
}