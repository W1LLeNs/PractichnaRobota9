using System;

namespace PracticalWork9
{
    /* ==========================================
     1 ПАТЕРН SINGLETON (ОДИНАК)
     Зберігає налаштування програми і гарантує 
     що екземпляр налаштувань існує лише один
     ==========================================*/
    public sealed class SettingsManager
    {
        private static SettingsManager _instance;

        // Параметри налаштувань
        public string Language { get; set; }
        public string Resolution { get; set; }
        public double MasterVolume { get; set; }

        // Приватний конструктор (щоб ніхто не міг створити об'єкт через new)
        private SettingsManager()
        {
            // Значення за замовчуванням
            Language = "Українська";
            Resolution = "1920x1080";
            MasterVolume = 100.0;
        }

        public static SettingsManager GetInstance()
        {
            if (_instance == null)
            {
                _instance = new SettingsManager();
            }
            return _instance;
        }

        public void ShowSettings()
        {
            Console.WriteLine($"[Налаштування] Мова: {Language} | Екран: {Resolution} | Гучність: {MasterVolume}%");
        }
    }


    /* ==========================================
     2 ПАТЕРН BUILDER (БУДІВНИК)
     Розділяє конструювання складного ігрового 
     персонажа на окремі етапи
     ==========================================*/
    public class GameCharacter
    {
        public string ClassName { get; set; }
        public int Strength { get; set; }
        public int Agility { get; set; }
        public int Intelligence { get; set; }
        public string Weapon { get; set; }

        public void ShowStats()
        {
            Console.WriteLine($"[{ClassName}] Сила: {Strength}, Спритність: {Agility}, Інтелект: {Intelligence}. Зброя: {Weapon}");
        }
    }

    public interface ICharacterBuilder
    {
        void SetClassName();
        void SetStats();
        void SetWeapon();
        GameCharacter GetCharacter();
    }

    // Будівник для класу снайпер
    public class SniperBuilder : ICharacterBuilder
    {
        private GameCharacter _character = new GameCharacter();

        public void SetClassName() => _character.ClassName = "Снайпер";
        public void SetStats()
        {
            _character.Strength = 4;
            _character.Agility = 9;
            _character.Intelligence = 8;
        }
        public void SetWeapon() => _character.Weapon = "Снайперська гвинтівка з оптикою";
        public GameCharacter GetCharacter() => _character;
    }

    // Будівник для класу штурмовик
    public class AssaultBuilder : ICharacterBuilder
    {
        private GameCharacter _character = new GameCharacter();

        public void SetClassName() => _character.ClassName = "Штурмовик";
        public void SetStats()
        {
            _character.Strength = 9;
            _character.Agility = 6;
            _character.Intelligence = 4;
        }
        public void SetWeapon() => _character.Weapon = "Штурмова гвинтівка з підствольним гранатометом";
        public GameCharacter GetCharacter() => _character;
    }

    // Директор який керує процесом збірки
    public class CharacterDirector
    {
        private ICharacterBuilder _builder;

        public CharacterDirector(ICharacterBuilder builder)
        {
            _builder = builder;
        }

        public void SetBuilder(ICharacterBuilder builder)
        {
            _builder = builder;
        }

        public GameCharacter BuildFullCharacter()
        {
            _builder.SetClassName();
            _builder.SetStats();
            _builder.SetWeapon();
            return _builder.GetCharacter();
        }
    }


    /* ==========================================
     3 ПАТЕРН BRIDGE (МІСТ)
     Відокремлює абстракцію (формат повідомлення) 
     від реалізації (спосіб доставки)
     ==========================================*/

    // Реалізація
    public interface IMessageSender
    {
        void SendMessage(string formattedContent);
    }

    public class EmailSender : IMessageSender
    {
        public void SendMessage(string formattedContent)
        {
            Console.WriteLine($"[EMAIL ВІДПРАВЛЕНО]:\n{formattedContent}\n");
        }
    }

    public class SmsSender : IMessageSender
    {
        public void SendMessage(string formattedContent)
        {
            Console.WriteLine($"[SMS ВІДПРАВЛЕНО]: {formattedContent}\n");
        }
    }

    // Абстракція
    public abstract class Message
    {
        protected IMessageSender _sender;

        public Message(IMessageSender sender)
        {
            _sender = sender;
        }

        public abstract void Send(string text);
    }

    public class TextMessage : Message
    {
        public TextMessage(IMessageSender sender) : base(sender) { }

        public override void Send(string text)
        {
            string formatted = $"--- Звичайний текст ---\n{text}";
            _sender.SendMessage(formatted);
        }
    }

    public class HtmlMessage : Message
    {
        public HtmlMessage(IMessageSender sender) : base(sender) { }

        public override void Send(string text)
        {
            string formatted = $"<html>\n  <body>\n    <p>{text}</p>\n  </body>\n</html>";
            _sender.SendMessage(formatted);
        }
    }


    /* ==========================================
     гОЛОВНА ПРОГРАМА ДЛЯ ТЕСТУВАННЯ
    ==========================================*/
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            //  ТЕСТ 1 SINGLETON 
            Console.WriteLine("=== ТЕСТ 1: SINGLETON (Налаштування) ===");
            SettingsManager settings = SettingsManager.GetInstance();
            settings.ShowSettings();

            // Змінюємо налаштування і перевіряємо через  інший екземпляр
            settings.Resolution = "2560x1440";
            SettingsManager newSettingsRef = SettingsManager.GetInstance();
            Console.Write("Після зміни: ");
            newSettingsRef.ShowSettings();
            Console.WriteLine();


            // ТЕСТ 2 BUILDER
            Console.WriteLine("=== ТЕСТ 2: BUILDER (Генерація персонажів) ===");

            // Створюємо снайпера
            ICharacterBuilder sniperBuilder = new SniperBuilder();
            CharacterDirector director = new CharacterDirector(sniperBuilder);
            GameCharacter sniper = director.BuildFullCharacter();
            sniper.ShowStats();

            // Змінюємо розробника на штурмовика
            ICharacterBuilder assaultBuilder = new AssaultBuilder();
            director.SetBuilder(assaultBuilder);
            GameCharacter assault = director.BuildFullCharacter();
            assault.ShowStats();
            Console.WriteLine();


            // ТЕСТ 3 BRIDGE
            Console.WriteLine("=== ТЕСТ 3: BRIDGE (Система повідомлень) ===");

            IMessageSender emailSender = new EmailSender();
            IMessageSender smsSender = new SmsSender();

            // Відправка звичайного тексту через SMS
            Message smsTextMsg = new TextMessage(smsSender);
            smsTextMsg.Send("Привіт! Твоє замовлення готове.");

            // Відправка HTML тексту через Email
            Message emailHtmlMsg = new HtmlMessage(emailSender);
            emailHtmlMsg.Send("Дякуємо за реєстрацію на нашому сайті.");

            Console.ReadLine();
        }
    }
}