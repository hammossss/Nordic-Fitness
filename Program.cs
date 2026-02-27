using Nordic_Fitness.Docs;
using System;
using System.Collections.Generic;

namespace NordicFitness
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Nordic Fitness - Skapa medlemskap");
            Console.WriteLine("---------------------------------");

            // Planer (pris utelämnas för att undvika PricePerMonth-felet)
            var plans = new List<Plan>
            {
                new Plan { PlanId = "BASIC", PlanName = "Basic" },
                new Plan { PlanId = "PLUS",  PlanName = "Plus" },
                new Plan { PlanId = "PREM",  PlanName = "Premium" }
            };

            Console.WriteLine("\nVälj en plan:");
            for (int i = 0; i < plans.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {plans[i].PlanName}");
            }

            Console.Write("\nDitt val (1-3): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > plans.Count)
            {
                Console.WriteLine("Fel: Ogiltigt val.");
                return;
            }
            var selectedPlan = plans[choice - 1];

            Console.Write("\nFullständigt namn: ");
            string fullName = (Console.ReadLine() ?? "").Trim();

            Console.Write("E-post: ");
            string email = (Console.ReadLine() ?? "").Trim();

            Console.Write("Accepterar du villkoren? (j/n): ");
            string accept = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            bool acceptedTerms = accept == "j" || accept == "ja";

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                !email.Contains("@") ||
                !acceptedTerms)
            {
                Console.WriteLine("Fel: Kontrollera namn, e-post och att villkoren är accepterade.");
                return;
            }

            var member = new Member
            {
                Memberid = "M-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
                Name = fullName,
                Email = email
            };

            var membership = new Membership
            {
                MembershipId = "MS-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),

                // Din klass verkar ha string här -> konvertera DateTime till string
                StartDate = DateTime.Today.ToString("yyyy-MM-dd"),

                // Din klass verkar ha string här -> konvertera enum till string
                Membershipstatus = MembershipStatus.Active.ToString()
            };

            Console.WriteLine("\nKlart! Medlemskap skapat.");
            Console.WriteLine($"Medlems-ID: {member.Memberid}");
            Console.WriteLine($"Namn: {member.Name}");
            Console.WriteLine($"E-post: {member.Email}");
            Console.WriteLine($"Plan: {selectedPlan.PlanName} ({selectedPlan.PlanId})");
            Console.WriteLine($"Startdatum: {membership.StartDate}");
            Console.WriteLine($"Status: {membership.Membershipstatus}");
        }
    }
}
