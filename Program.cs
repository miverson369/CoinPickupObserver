// Design pattern: Observer Pattern
// This design pattern fits under the structural category
// Examples of use cases for the Observer Pattern include:
// 1. Event handling systems
// 2. Real-time data feeds
// 3. User interface frameworks
// 4. Notification systems
// For this example, I will implement a simple game scenario
// where a player collects coins,
// and multiple systems (score manager, sound manager, UI updater, achievement system)
// need to be notified when a coin is collected.
// The player acts as the subject,
// and the various systems act as observers.
// When the player collects a coin,
// all registered observers are notified to update their state accordingly.
// UML Diagram: https://www.plantuml.com/plantuml/png/fP9HJuCm4CVV-odwoABi0n2pREx9HDqYm_Ukt5XZQPVUGKBKx-uf6qmqqJ0IIEZzxj___zevaWfKbLRS-gsCPt9XZGQPo3rOwuKGnX64dUArkzKM8TGGvAkG_5ojtACdisiYgC7HfZb08f62SSMrh9Mj-9Ux9-9T26qLebnRrNJjiJ_AOIBl3T9DfpzhwnjFoYwzSVYbq-xv10Mp4A9JTzBxchH8viBVqB-Sj-ZQw9Viy6aaqlnv_YrPgds01-LKqUT3Ncl1aUDAVUNoJdIaI7RviItqtZ1RCfqsI52U4b9tGajlBMY2V5pUuyM8-VxrTXDPAWRuHV5jljFfsnadpiSqhFNfXvKVeOR075nUbVO3
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;

// Subject interface
public interface IObserver
{
    void OnNotify(string eventType, int value);
}
public interface ISubject
{
    void Register(IObserver observer);
    void Unregister(IObserver observer);
    void Notify(string eventType, int value);
}

// Subject player
    public class Player : ISubject
    {
        private List<IObserver> observers = new List<IObserver>();
        public int TotalCoins { get; private set; }

        public void Register(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Unregister(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify(string eventType, int value)
        {
            foreach (var observer in observers)
            {
                observer.OnNotify(eventType, value);
            }
        }
    // Player picks up a coin
    public void PickUpCoin(int coinValue)
    {
        Console.WriteLine($"\n[Player] Picked up a coin worth {coinValue} points!");
        TotalCoins += coinValue;
        Notify("CoinCollected", coinValue);
    }
    // Observers
    public class ScoreManager : IObserver
    {
        private int score = 0;
        public void OnNotify(string eventType, int value)
        {
            if (eventType == "CoinCollected")
            {
                score += value * 10; // Each coin is worth 10 points
                Console.WriteLine($"[ScoreManager] Score updated! New Score: {score}");
            }
        }
        public class SoundManager : IObserver
        {
            public void OnNotify(string eventType, int value)
            {
                if (eventType == "CoinCollected")
                {
                    Console.WriteLine("[SoundManager] Playing coin collection sound!");
                }
            }
        }
        public class UIObserver : IObserver
        {
            public void OnNotify(string eventType, int value)
            {
                if (eventType == "CoinCollected")
                {
                    Console.WriteLine($"[UIObserver] Updating UI: " +
                        $"Collected a coin worth {value} points!");
                }
            }
        }
        public class AchievementSystem : IObserver
        {
            private int coinsCollected = 0;
            public void OnNotify(string eventType, int value)
            {
                if (eventType == "CoinCollected")
                {
                    coinsCollected++;
                    if (coinsCollected == 5)
                    {
                        Console.WriteLine("[AchievementSystem] Achievement Unlocked: " +
                            "Collector - Collected 5 coins!");
                    }
                }
            }
        }
        // Main program
        class Program
        {
            static void Main(string[] args)
            {
                // Create the player
                Player player = new Player();

                // Create observers
                ScoreManager scoreManager = new ScoreManager();
                SoundManager soundManager = new SoundManager();
                UIObserver uiObserver = new UIObserver();
                AchievementSystem achievementsTracker = new AchievementSystem();

                // Register observers
                player.Register(scoreManager);
                player.Register(soundManager);
                player.Register(uiObserver);
                player.Register(achievementsTracker);

                Console.WriteLine("Game Simulation: Player collects coins!\n");

                // Simulate picking up coins
                player.PickUpCoin(1);
                player.PickUpCoin(3);
                player.PickUpCoin(2);
                player.PickUpCoin(4); // Achievement should unlock here

                Console.WriteLine("\nSimulation complete!");
                Console.ReadLine();
            }
        }
    }
}